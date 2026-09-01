using SolidWorks.Interop.sldworks;

namespace CADShark.CADSync.Runtime;

/// <summary>
/// Production <see cref="IApplicationEventBindings"/> over the real
/// SOLIDWORKS application event interface.
/// </summary>
internal sealed class SolidWorksApplicationEventBindings : IApplicationEventBindings
{
    private readonly DSldWorksEvents_Event _events;

    internal SolidWorksApplicationEventBindings(SldWorks application)
    {
        if (application == null)
            throw new System.ArgumentNullException(nameof(application));

        _events = (DSldWorksEvents_Event)application;
    }

    public void AttachActiveDocChange(DSldWorksEvents_ActiveDocChangeNotifyEventHandler handler)
        => _events.ActiveDocChangeNotify += handler;

    public void DetachActiveDocChange(DSldWorksEvents_ActiveDocChangeNotifyEventHandler handler)
        => _events.ActiveDocChangeNotify -= handler;

    public void AttachFileNew(DSldWorksEvents_FileNewNotify2EventHandler handler)
        => _events.FileNewNotify2 += handler;

    public void DetachFileNew(DSldWorksEvents_FileNewNotify2EventHandler handler)
        => _events.FileNewNotify2 -= handler;

    public void AttachDocumentLoad(DSldWorksEvents_DocumentLoadNotify2EventHandler handler)
        => _events.DocumentLoadNotify2 += handler;

    public void DetachDocumentLoad(DSldWorksEvents_DocumentLoadNotify2EventHandler handler)
        => _events.DocumentLoadNotify2 -= handler;

    public void AttachFileClose(DSldWorksEvents_FileCloseNotifyEventHandler handler)
        => _events.FileCloseNotify += handler;

    public void DetachFileClose(DSldWorksEvents_FileCloseNotifyEventHandler handler)
        => _events.FileCloseNotify -= handler;
}
