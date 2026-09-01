using System;
using System.Collections.Generic;
using CADShark.CADSync.Runtime;
using CADShark.CADSync.Tests.TestDoubles;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CADShark.CADSync.Tests;

[TestClass]
public class AddInRuntimeEventLifecycleTests
{
    private static ServiceProvider BuildProvider(TrackingDisposable tracked)
    {
        var services = new ServiceCollection();
        services.AddSingleton(_ => tracked);
        var provider = services.BuildServiceProvider();
        provider.GetRequiredService<TrackingDisposable>();
        return provider;
    }

    private static ServiceProvider BuildProvider(List<string> disposeLog)
    {
        var services = new ServiceCollection();
        services.AddSingleton(_ => new DisposalRecorder(disposeLog));
        var provider = services.BuildServiceProvider();
        provider.GetRequiredService<DisposalRecorder>();
        return provider;
    }

    private sealed class DisposalRecorder : IDisposable
    {
        private readonly List<string> _log;

        public DisposalRecorder(List<string> log)
        {
            _log = log;
        }

        public void Dispose() => _log.Add("provider");
    }

    [TestMethod]
    // TEST-A3-014
    public void Runtime_Start_Registers_Commands_Before_Attaching_Events()
    {
        var log = new List<string>();
        var commandLifecycle = new FakeCommandLifecycle { RegisterCallback = () => log.Add("commands") };
        var eventLifecycle = new FakeEventLifecycle { OnAttach = () => log.Add("events") };

        using (var runtime = new AddInRuntime(
            BuildProvider(new TrackingDisposable()),
            commandLifecycle,
            eventLifecycle,
            new RecordingCommandDispatcher()))
        {
            runtime.Start();
        }

        CollectionAssert.AreEqual(new[] { "commands", "events" }, log);
    }

    [TestMethod]
    // TEST-A3-015
    public void Runtime_Dispose_Disposes_Events_Before_Commands_Before_Provider()
    {
        var log = new List<string>();
        var commandLifecycle = new FakeCommandLifecycle { DisposeCallback = () => log.Add("commands") };
        var eventLifecycle = new FakeEventLifecycle { OnDispose = () => log.Add("events") };

        using (var runtime = new AddInRuntime(
            BuildProvider(log),
            commandLifecycle,
            eventLifecycle,
            new RecordingCommandDispatcher()))
        {
            runtime.Start();
        }

        CollectionAssert.AreEqual(new[] { "events", "commands", "provider" }, log, "actual: " + string.Join(", ", log));
    }

    [TestMethod]
    // TEST-A3-016
    public void Runtime_Dispose_Isolates_All_Resources_And_Rethrows_First_Failure()
    {
        var tracked = new TrackingDisposable();
        var eventLifecycle = new FakeEventLifecycle
        {
            OnDispose = () => throw new InvalidOperationException("events failed")
        };
        var commandLifecycle = new FakeCommandLifecycle
        {
            DisposeCallback = () => throw new InvalidOperationException("commands failed")
        };

        var runtime = new AddInRuntime(
            BuildProvider(tracked),
            commandLifecycle,
            eventLifecycle,
            new RecordingCommandDispatcher());

        runtime.Start();

        var ex = Assert.ThrowsException<InvalidOperationException>(() => runtime.Dispose());
        Assert.AreEqual("events failed", ex.Message);

        Assert.AreEqual(1, eventLifecycle.DisposeCount);
        Assert.AreEqual(1, commandLifecycle.DisposeCount);
        Assert.AreEqual(1, tracked.DisposeCount);

        runtime.Dispose();
    }

    [TestMethod]
    // TEST-A3-017
    public void Runtime_Start_Failure_In_Events_Propagates_After_Commands_Register()
    {
        var tracked = new TrackingDisposable();
        var eventLifecycle = new FakeEventLifecycle
        {
            OnAttach = () => throw new InvalidOperationException("events attach failed")
        };
        var commandLifecycle = new FakeCommandLifecycle();

        var runtime = new AddInRuntime(
            BuildProvider(tracked),
            commandLifecycle,
            eventLifecycle,
            new RecordingCommandDispatcher());

        Assert.ThrowsException<InvalidOperationException>(() => runtime.Start());

        Assert.AreEqual(1, commandLifecycle.RegisterCount);

        runtime.Dispose();

        Assert.AreEqual(1, eventLifecycle.DisposeCount);
        Assert.AreEqual(1, commandLifecycle.DisposeCount);
        Assert.AreEqual(1, tracked.DisposeCount);
    }
}