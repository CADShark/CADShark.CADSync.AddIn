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
    public Action DisposeCallback { get; set; }

    public int RegisterCount { get; private set; }
    public int DisposeCount { get; private set; }

    public void Register()
    {
        RegisterCount++;
        RegisterCallback?.Invoke();
    }

    public void Dispose()
    {
        DisposeCount++;
        DisposeCallback?.Invoke();
    }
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

internal sealed class FakeEventLifecycle : ISolidWorksEventLifecycle
{
    public Action OnAttach { get; set; }
    public Action OnDispose { get; set; }

    public int AttachCount { get; private set; }
    public int DisposeCount { get; private set; }

    public void Attach()
    {
        AttachCount++;
        OnAttach?.Invoke();
    }

    public void Dispose()
    {
        DisposeCount++;
        OnDispose?.Invoke();
    }
}

internal sealed class FakeApplicationEventSubscriber : IApplicationEventSubscriber
{
    public Func<object> ActiveDocumentProvider { get; set; }
    public Func<string, object> OpenDocumentProvider { get; set; }
    public Action OnSubscribe { get; set; }
    public Action OnUnsubscribe { get; set; }

    public int SubscribeCount { get; private set; }
    public int UnsubscribeCount { get; private set; }

    public void Subscribe(IApplicationEventSink sink)
    {
        SubscribeCount++;
        OnSubscribe?.Invoke();
    }

    public void Unsubscribe()
    {
        UnsubscribeCount++;
        OnUnsubscribe?.Invoke();
    }

    public object GetActiveDocument()
    {
        return ActiveDocumentProvider?.Invoke();
    }

    public object GetOpenDocument(string fileName)
    {
        return OpenDocumentProvider?.Invoke(fileName);
    }
}

internal sealed class FakeDocumentSubscription : IDocumentSubscription
{
    private readonly Action _onAttach;
    private readonly Action _onDispose;

    public FakeDocumentSubscription(object document, Action onAttach = null, Action onDispose = null)
    {
        Document = document;
        _onAttach = onAttach;
        _onDispose = onDispose;
    }

    public int AttachCount { get; private set; }
    public int DisposeCount { get; private set; }

    public object Document { get; }

    public void Attach()
    {
        AttachCount++;
        _onAttach?.Invoke();
    }

    public void Dispose()
    {
        DisposeCount++;
        _onDispose?.Invoke();
    }
}

internal sealed class FakeDocumentSubscriptionProvider : IDocumentSubscriptionProvider
{
    public Func<object, IDocumentSubscription> Factory { get; set; }

    public List<object> CreatedDocuments { get; } = new List<object>();

    public IDocumentSubscription TryCreate(object document, IDocumentEventSink sink)
    {
        CreatedDocuments.Add(document);
        if (Factory != null)
            return Factory(document);

        return new FakeDocumentSubscription(document);
    }
}

internal sealed class RecordingEventSink : ISolidWorksDocumentEventSink
{
    public List<SolidWorksDocumentEvent> Events { get; } = new List<SolidWorksDocumentEvent>();

    public void Handle(SolidWorksDocumentEvent documentEvent)
    {
        Events.Add(documentEvent);
    }
}

internal sealed class FakeApplicationDocumentAccess : IApplicationDocumentAccess
{
    public Func<object> ActiveDocumentProvider { get; set; }
    public Func<string, object> OpenDocumentProvider { get; set; }

    public object GetActiveDocument()
    {
        return ActiveDocumentProvider?.Invoke();
    }

    public object GetOpenDocument(string fileName)
    {
        return OpenDocumentProvider?.Invoke(fileName);
    }
}

/// <summary>
/// Fake over the narrow application event binding seam. It records every
/// attach/detach operation and can be programmed to throw per event so the
/// production subscriber algorithm is tested against individual bindings.
/// </summary>
internal sealed class FakeApplicationEventBindings : IApplicationEventBindings
{
    public Func<string, bool> ShouldThrowOnAttach { get; set; }
    public Func<string, bool> ShouldThrowOnDetach { get; set; }

    public FakeApplicationEventBindings(
        Func<string, bool> shouldThrowOnAttach = null,
        Func<string, bool> shouldThrowOnDetach = null)
    {
        ShouldThrowOnAttach = shouldThrowOnAttach;
        ShouldThrowOnDetach = shouldThrowOnDetach;
    }

    public List<string> Log { get; } = new List<string>();
    public List<string> Attached { get; } = new List<string>();
    public List<string> Detached { get; } = new List<string>();
    public HashSet<string> CurrentlyAttached { get; } = new HashSet<string>();

    public int ActiveDocAttachCount { get; private set; }
    public int ActiveDocDetachCount { get; private set; }
    public int FileNewAttachCount { get; private set; }
    public int FileNewDetachCount { get; private set; }
    public int DocumentLoadAttachCount { get; private set; }
    public int DocumentLoadDetachCount { get; private set; }
    public int FileCloseAttachCount { get; private set; }
    public int FileCloseDetachCount { get; private set; }

    private void Record(string operation, string name, Action core)
    {
        Log.Add(name + ":" + operation);
        if (operation == "attach" && ShouldThrowOnAttach?.Invoke(name) == true)
            throw new InvalidOperationException(name + " attach failed");
        if (operation == "detach" && ShouldThrowOnDetach?.Invoke(name) == true)
            throw new InvalidOperationException(name + " detach failed");

        core();
        if (operation == "attach")
            CurrentlyAttached.Add(name);
        else
            CurrentlyAttached.Remove(name);
    }

    public void AttachActiveDocChange(SolidWorks.Interop.sldworks.DSldWorksEvents_ActiveDocChangeNotifyEventHandler handler)
    {
        ActiveDocAttachCount++;
        Record("attach", "ActiveDocChange", () => Attached.Add("ActiveDocChange"));
    }

    public void DetachActiveDocChange(SolidWorks.Interop.sldworks.DSldWorksEvents_ActiveDocChangeNotifyEventHandler handler)
    {
        ActiveDocDetachCount++;
        Record("detach", "ActiveDocChange", () => Detached.Add("ActiveDocChange"));
    }

    public void AttachFileNew(SolidWorks.Interop.sldworks.DSldWorksEvents_FileNewNotify2EventHandler handler)
    {
        FileNewAttachCount++;
        Record("attach", "FileNew", () => Attached.Add("FileNew"));
    }

    public void DetachFileNew(SolidWorks.Interop.sldworks.DSldWorksEvents_FileNewNotify2EventHandler handler)
    {
        FileNewDetachCount++;
        Record("detach", "FileNew", () => Detached.Add("FileNew"));
    }

    public void AttachDocumentLoad(SolidWorks.Interop.sldworks.DSldWorksEvents_DocumentLoadNotify2EventHandler handler)
    {
        DocumentLoadAttachCount++;
        Record("attach", "DocumentLoad", () => Attached.Add("DocumentLoad"));
    }

    public void DetachDocumentLoad(SolidWorks.Interop.sldworks.DSldWorksEvents_DocumentLoadNotify2EventHandler handler)
    {
        DocumentLoadDetachCount++;
        Record("detach", "DocumentLoad", () => Detached.Add("DocumentLoad"));
    }

    public void AttachFileClose(SolidWorks.Interop.sldworks.DSldWorksEvents_FileCloseNotifyEventHandler handler)
    {
        FileCloseAttachCount++;
        Record("attach", "FileClose", () => Attached.Add("FileClose"));
    }

    public void DetachFileClose(SolidWorks.Interop.sldworks.DSldWorksEvents_FileCloseNotifyEventHandler handler)
    {
        FileCloseDetachCount++;
        Record("detach", "FileClose", () => Detached.Add("FileClose"));
    }
}
