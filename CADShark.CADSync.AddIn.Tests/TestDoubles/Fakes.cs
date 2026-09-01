using System;
using System.Collections.Generic;
using CADShark.CADSync.Runtime;

namespace CADShark.CADSync.Tests.TestDoubles;

internal sealed class RecordingCommandDispatcher : IAddInCommandDispatcher
{
    public List<string> Calls { get; } = new List<string>();

    public void ShowStructureTree() => Calls.Add(nameof(ShowStructureTree));
    public void ShowDocProp() => Calls.Add(nameof(ShowDocProp));
    public void ShowSheetParam() => Calls.Add(nameof(ShowSheetParam));
    public void ShowRoughness() => Calls.Add(nameof(ShowRoughness));
    public void ShowUnspecifiedRoughness() => Calls.Add(nameof(ShowUnspecifiedRoughness));
}

internal sealed class FakeCommandLifecycle : ICommandLifecycle
{
    public Action RegisterCallback { get; set; }

    public int RegisterCount { get; private set; }
    public int DisposeCount { get; private set; }

    public void Register()
    {
        RegisterCount++;
        RegisterCallback?.Invoke();
    }

    public void Dispose() => DisposeCount++;
}

internal sealed class FakeCommandGroupRemover : ICommandGroupRemover
{
    private readonly Func<int, bool> _shouldThrow;

    public FakeCommandGroupRemover(Func<int, bool> shouldThrow = null)
    {
        _shouldThrow = shouldThrow;
    }

    public List<int> Removed { get; } = new List<int>();

    public void Remove(int commandGroupId)
    {
        if (_shouldThrow?.Invoke(commandGroupId) == true)
            throw new InvalidOperationException("remove failed: " + commandGroupId);

        Removed.Add(commandGroupId);
    }
}

internal sealed class FakeCommandRegistrar : ICommandRegistrar
{
    public Action RegisterCallback { get; set; }

    public int RegisterCount { get; private set; }

    public void Register()
    {
        RegisterCount++;
        RegisterCallback?.Invoke();
    }
}

internal sealed class TrackingDisposable : IDisposable
{
    public int DisposeCount { get; private set; }

    public void Dispose() => DisposeCount++;
}

internal sealed class ThrowingRuntime : IAddInRuntime
{
    private readonly Action _onDispose;

    public ThrowingRuntime(Action onDispose = null)
    {
        _onDispose = onDispose;
    }

    public int DisposeCount { get; private set; }
    public int ExecuteCount { get; private set; }

    public void Start()
    {
        throw new InvalidOperationException("start failed");
    }

    public void Execute(AddInCommand command)
    {
        ExecuteCount++;
        throw new InvalidOperationException("failed execution");
    }

    public void Dispose()
    {
        DisposeCount++;
        if (_onDispose != null)
        {
            _onDispose();
            return;
        }

        throw new InvalidOperationException("dispose failed");
    }
}

internal sealed class ThrowingRuntimeFactory : IAddInRuntimeFactory
{
    private readonly IAddInRuntime _runtime;

    public ThrowingRuntimeFactory(IAddInRuntime runtime)
    {
        _runtime = runtime;
    }

    public IAddInRuntime Create(SolidWorks.Interop.sldworks.SldWorks app, int cookie)
    {
        return _runtime;
    }
}

internal sealed class FakeHostFactory : IAddInHostFactory
{
    private readonly SolidWorks.Interop.sldworks.SldWorks _app;

    public FakeHostFactory(SolidWorks.Interop.sldworks.SldWorks app = null)
    {
        _app = app;
    }

    public SolidWorks.Interop.sldworks.SldWorks Create(
        object thisSw,
        SolidWorks.Interop.swpublished.ISwAddin addin,
        int cookie)
    {
        return _app;
    }
}
