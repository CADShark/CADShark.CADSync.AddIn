using System;
using SolidWorks.Interop.sldworks;

namespace CADShark.CADSync.Runtime;

internal sealed class SolidWorksApplicationEventSubscriber : IApplicationEventSubscriber
{
    private readonly IApplicationDocumentAccess _documentAccess;
    private readonly IApplicationEventBindings _bindings;

    private IApplicationEventSink _sink;
    private bool _activeDocAttached;
    private bool _fileNewAttached;
    private bool _documentLoadAttached;
    private bool _fileCloseAttached;

    internal SolidWorksApplicationEventSubscriber(
        IApplicationDocumentAccess documentAccess,
        IApplicationEventBindings bindings)
    {
        _documentAccess = documentAccess ?? throw new ArgumentNullException(nameof(documentAccess));
        _bindings = bindings ?? throw new ArgumentNullException(nameof(bindings));
    }

    public void Subscribe(IApplicationEventSink sink)
    {
        if (sink == null)
            throw new ArgumentNullException(nameof(sink));
        if (_sink != null)
            throw new InvalidOperationException("Application event subscriber is already subscribed.");
        if (HasAttachments())
            throw new InvalidOperationException("Application event subscriber is in an inconsistent state with outstanding subscriptions.");

        _sink = sink;

        try
        {
            _bindings.AttachActiveDocChange(OnActiveDocChangeNotify);
            _activeDocAttached = true;

            _bindings.AttachFileNew(OnFileNewNotify2);
            _fileNewAttached = true;

            _bindings.AttachDocumentLoad(OnDocumentLoadNotify2);
            _documentLoadAttached = true;

            _bindings.AttachFileClose(OnFileCloseNotify);
            _fileCloseAttached = true;
        }
        catch
        {
            DetachAll();
            _sink = null;
            throw;
        }
    }

    public void Unsubscribe()
    {
        if (_sink == null && !HasAttachments())
            return;

        var first = DetachAll();
        _sink = null;

        if (first != null)
            throw first;
    }

    public object GetActiveDocument()
        => _documentAccess.GetActiveDocument();

    public object GetOpenDocument(string fileName)
        => _documentAccess.GetOpenDocument(fileName);

    private Exception DetachAll()
    {
        // Reverse attach order. Every event is detached independently so a
        // failure of one detach cannot block the remaining detach operations.
        // Flags are cleared only when the corresponding detach succeeded, so
        // the subscriber's ownership state stays deterministic and a later
        // Unsubscribe can retry any event that failed to detach.
        Exception first = null;

        if (_fileCloseAttached)
        {
            try
            {
                _bindings.DetachFileClose(OnFileCloseNotify);
                _fileCloseAttached = false;
            }
            catch (Exception ex)
            {
                first = first ?? ex;
            }
        }

        if (_documentLoadAttached)
        {
            try
            {
                _bindings.DetachDocumentLoad(OnDocumentLoadNotify2);
                _documentLoadAttached = false;
            }
            catch (Exception ex)
            {
                first = first ?? ex;
            }
        }

        if (_fileNewAttached)
        {
            try
            {
                _bindings.DetachFileNew(OnFileNewNotify2);
                _fileNewAttached = false;
            }
            catch (Exception ex)
            {
                first = first ?? ex;
            }
        }

        if (_activeDocAttached)
        {
            try
            {
                _bindings.DetachActiveDocChange(OnActiveDocChangeNotify);
                _activeDocAttached = false;
            }
            catch (Exception ex)
            {
                first = first ?? ex;
            }
        }

        return first;
    }

    private bool HasAttachments()
        => _activeDocAttached || _fileNewAttached || _documentLoadAttached || _fileCloseAttached;

    private int OnActiveDocChangeNotify()
    {
        _sink?.OnActiveDocumentChanged();
        return 0;
    }

    private int OnFileNewNotify2(object newDocument, int documentType, string templateName)
    {
        _sink?.OnDocumentCreated(newDocument as ModelDoc2);
        return 0;
    }

    private int OnDocumentLoadNotify2(string documentTitle, string documentPath)
    {
        _sink?.OnDocumentLoaded(documentPath);
        return 0;
    }

    private int OnFileCloseNotify(string fileName, int reason)
    {
        _sink?.OnDocumentClosing(fileName);
        return 0;
    }
}
