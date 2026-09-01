using System;
using SolidWorks.Interop.sldworks;

namespace CADShark.CADSync.Runtime;

internal sealed class SolidWorksApplicationEventSubscriber : IApplicationEventSubscriber
{
    private readonly SldWorks _application;

    private IApplicationEventSink _sink;
    private DSldWorksEvents_Event _events;

    internal SolidWorksApplicationEventSubscriber(SldWorks application)
    {
        _application = application ?? throw new ArgumentNullException(nameof(application));
    }

    public void Subscribe(IApplicationEventSink sink)
    {
        if (sink == null)
            throw new ArgumentNullException(nameof(sink));
        if (_sink != null)
            throw new InvalidOperationException("Application event subscriber is already subscribed.");

        _sink = sink;
        _events = (DSldWorksEvents_Event)_application;

        _events.ActiveDocChangeNotify += OnActiveDocChangeNotify;
        _events.FileNewNotify2 += OnFileNewNotify2;
        _events.DocumentLoadNotify2 += OnDocumentLoadNotify2;
        _events.FileCloseNotify += OnFileCloseNotify;
    }

    public void Unsubscribe()
    {
        if (_sink == null)
            return;

        var events = _events;
        _sink = null;
        _events = null;

        if (events == null)
            return;

        events.FileCloseNotify -= OnFileCloseNotify;
        events.DocumentLoadNotify2 -= OnDocumentLoadNotify2;
        events.FileNewNotify2 -= OnFileNewNotify2;
        events.ActiveDocChangeNotify -= OnActiveDocChangeNotify;
    }

    public object GetActiveDocument()
    {
        try
        {
            return _application.ActiveDoc as ModelDoc2;
        }
        catch (Exception)
        {
            return null;
        }
    }

    public object GetOpenDocument(string fileName)
    {
        if (string.IsNullOrEmpty(fileName))
            return null;

        try
        {
            return _application.GetOpenDocumentByName(fileName) as ModelDoc2;
        }
        catch (Exception)
        {
            return null;
        }
    }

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