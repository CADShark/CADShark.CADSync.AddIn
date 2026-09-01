using SolidWorks.Interop.sldworks;

namespace CADShark.CADSync.Runtime;

/// <summary>
/// Narrow internal seam exposing only the four SOLIDWORKS application event
/// bindings owned by <see cref="SolidWorksApplicationEventSubscriber"/>.
/// It lets the subscriber's attach/detach algorithm be tested against the real
/// production code without constructing the COM event interface.
/// </summary>
internal interface IApplicationEventBindings
{
    void AttachActiveDocChange(DSldWorksEvents_ActiveDocChangeNotifyEventHandler handler);

    void DetachActiveDocChange(DSldWorksEvents_ActiveDocChangeNotifyEventHandler handler);

    void AttachFileNew(DSldWorksEvents_FileNewNotify2EventHandler handler);

    void DetachFileNew(DSldWorksEvents_FileNewNotify2EventHandler handler);

    void AttachDocumentLoad(DSldWorksEvents_DocumentLoadNotify2EventHandler handler);

    void DetachDocumentLoad(DSldWorksEvents_DocumentLoadNotify2EventHandler handler);

    void AttachFileClose(DSldWorksEvents_FileCloseNotifyEventHandler handler);

    void DetachFileClose(DSldWorksEvents_FileCloseNotifyEventHandler handler);
}
