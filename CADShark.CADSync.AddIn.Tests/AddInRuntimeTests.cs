using System;
using CADShark.CADSync.Runtime;
using CADShark.CADSync.Tests.TestDoubles;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CADShark.CADSync.Tests;

[TestClass]
public class AddInRuntimeTests
{
    private static ServiceProvider BuildProvider(TrackingDisposable tracked)
    {
        var services = new ServiceCollection();
        services.AddSingleton(_ => tracked);
        var provider = services.BuildServiceProvider();
        provider.GetRequiredService<TrackingDisposable>();
        return provider;
    }

    [TestMethod]
    // TEST-A2-001
    public void Successful_Start_Transitions_Runtime_To_Active()
    {
        var provider = BuildProvider(new TrackingDisposable());
        var lifecycle = new FakeCommandLifecycle();
        var dispatcher = new RecordingCommandDispatcher();

        using (var runtime = new AddInRuntime(provider, lifecycle, new FakeEventLifecycle(), dispatcher))
        {
            runtime.Start();

            Assert.AreEqual(1, lifecycle.RegisterCount);

            runtime.Execute(AddInCommand.StructureTree);
            runtime.Execute(AddInCommand.DocumentCard);
        }

        CollectionAssert.AreEquivalent(
            new[] { nameof(dispatcher.ShowStructureTree), nameof(dispatcher.ShowDocProp) },
            dispatcher.Calls);
    }

    [TestMethod]
    // TEST-A2-002 + TEST-A2-012
    public void Start_Failure_Disposes_Already_Created_Resources_And_Stays_Inactive()
    {
        var tracked = new TrackingDisposable();
        var provider = BuildProvider(tracked);
        var lifecycle = new FakeCommandLifecycle
        {
            RegisterCallback = () => throw new InvalidOperationException("registration failed")
        };

        var runtime = new AddInRuntime(provider, lifecycle, new FakeEventLifecycle(), new RecordingCommandDispatcher());

        Assert.ThrowsException<InvalidOperationException>(() => runtime.Start());
        Assert.ThrowsException<InvalidOperationException>(() => runtime.Execute(AddInCommand.Format));

        runtime.Dispose();

        Assert.AreEqual(1, tracked.DisposeCount);
    }

    [TestMethod]
    // TEST-A2-003
    public void Command_Registration_Failure_Triggers_Cleanup()
    {
        var tracked = new TrackingDisposable();
        var provider = BuildProvider(tracked);
        var lifecycle = new FakeCommandLifecycle
        {
            RegisterCallback = () => throw new InvalidOperationException("registration failed")
        };

        var runtime = new AddInRuntime(provider, lifecycle, new FakeEventLifecycle(), new RecordingCommandDispatcher());

        Assert.ThrowsException<InvalidOperationException>(() => runtime.Start());
        runtime.Dispose();

        Assert.AreEqual(1, lifecycle.DisposeCount);
        Assert.AreEqual(1, tracked.DisposeCount);
    }

    [TestMethod]
    // TEST-A2-006
    public void Provider_Is_Disposed_Exactly_Once()
    {
        var tracked = new TrackingDisposable();
        var provider = BuildProvider(tracked);

        var runtime = new AddInRuntime(provider, new FakeCommandLifecycle(), new FakeEventLifecycle(), new RecordingCommandDispatcher());
        runtime.Start();
        runtime.Dispose();

        Assert.AreEqual(1, tracked.DisposeCount);
    }

    [TestMethod]
    // TEST-A2-007
    public void Dispose_Is_Idempotent()
    {
        var tracked = new TrackingDisposable();
        var provider = BuildProvider(tracked);
        var lifecycle = new FakeCommandLifecycle();

        var runtime = new AddInRuntime(provider, lifecycle, new FakeEventLifecycle(), new RecordingCommandDispatcher());
        runtime.Start();
        runtime.Dispose();
        runtime.Dispose();

        Assert.AreEqual(1, tracked.DisposeCount);
        Assert.AreEqual(1, lifecycle.DisposeCount);
    }

    [TestMethod]
    // TEST-A2-008
    public void Runtime_Command_Dispatch_Maps_All_Existing_Commands()
    {
        var lifecycle = new FakeCommandLifecycle();
        var dispatcher = new RecordingCommandDispatcher();

        var runtime = new AddInRuntime(
            BuildProvider(new TrackingDisposable()),
            lifecycle,
            new FakeEventLifecycle(),
            dispatcher);

        runtime.Start();

        runtime.Execute(AddInCommand.StructureTree);
        runtime.Execute(AddInCommand.DocumentCard);
        runtime.Execute(AddInCommand.Format);
        runtime.Execute(AddInCommand.Roughness);
        runtime.Execute(AddInCommand.UnspecifiedRoughness);

        CollectionAssert.AreEqual(
            new[]
            {
                nameof(dispatcher.ShowStructureTree),
                nameof(dispatcher.ShowDocProp),
                nameof(dispatcher.ShowSheetParam),
                nameof(dispatcher.ShowRoughness),
                nameof(dispatcher.ShowUnspecifiedRoughness)
            },
            dispatcher.Calls);
    }

    [TestMethod]
    // TEST-A2-009
    public void Command_After_Dispose_Is_Rejected_Deterministically()
    {
        var runtime = new AddInRuntime(
            BuildProvider(new TrackingDisposable()),
            new FakeCommandLifecycle(),
            new FakeEventLifecycle(),
            new RecordingCommandDispatcher());

        runtime.Start();
        runtime.Dispose();

        Assert.ThrowsException<ObjectDisposedException>(
            () => runtime.Execute(AddInCommand.Roughness));
    }
}
