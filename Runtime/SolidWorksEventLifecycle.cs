using System;
using System.Collections.Generic;

namespace CADShark.CADSync.Runtime;

internal sealed class SolidWorksEventLifecycle : ISolidWorksEventLifecycle,
    IApplicationEventSink,
    IDocumentEventSink
{
    private const int StateCreated = 0;
    private const int StateAttached = 1;
    private const int StateDisposed = 2;

    private readonly IApplicationEventSubscriber _applicationSubscriber;
    private readonly IDocumentSubscriptionProvider _documentProvider;
    private readonly ISolidWorksDocumentEventSink _signalSink;

    private readonly Dictionary<object, IDocumentSubscription> _documentSubscriptions =
        new Dictionary<object, IDocumentSubscription>();

    private object _activeDocument;
    private int _state;

    internal SolidWorksEventLifecycle(
        IApplicationEventSubscriber applicationSubscriber,
        IDocumentSubscriptionProvider documentProvider,
        ISolidWorksDocumentEventSink signalSink)
    {
        _applicationSubscriber = applicationSubscriber ?? throw new ArgumentNullException(nameof(applicationSubscriber));
        _documentProvider = documentProvider ?? throw new ArgumentNullException(nameof(documentProvider));
        _signalSink = signalSink;
    }

    public void Attach()
    {
        ThrowIfDisposed();
        if (_state == StateAttached)
            return;

        _applicationSubscriber.Subscribe(this);
        try
        {
            SubscribeActiveDocument();
            _state = StateAttached;
        }
        catch
        {
            UnsubscribeAll();
            try
            {
                _applicationSubscriber.Unsubscribe();
            }
            catch (Exception)
            {
                // Best-effort rollback; the original attach failure remains primary.
            }

            _activeDocument = null;

            throw;
        }
    }

    public void Dispose()
    {
        if (_state == StateDisposed)
            return;

        Exception first = null;

        try
        {
            _applicationSubscriber.Unsubscribe();
        }
        catch (Exception ex)
        {
            first = ex;
        }

        var documentCleanupFirst = UnsubscribeAll();
        if (first == null)
            first = documentCleanupFirst;

        _activeDocument = null;
        _state = StateDisposed;

        if (first != null)
            throw first;
    }

    void IApplicationEventSink.OnActiveDocumentChanged()
    {
        try
        {
            var activeDocument = _applicationSubscriber.GetActiveDocument();
            if (activeDocument == null)
                return;

            _activeDocument = activeDocument;
            SubscribeDocument(activeDocument);
            RaiseSignal(SolidWorksDocumentEventKind.Activated, string.Empty);
        }
        catch (Exception)
        {
            // Event callbacks must never leak a managed exception into SOLIDWORKS.
        }
    }

    void IApplicationEventSink.OnDocumentCreated(object newDocument)
    {
        try
        {
            if (newDocument == null)
                return;

            SubscribeDocument(newDocument);
            RaiseSignal(SolidWorksDocumentEventKind.Opened, string.Empty);
        }
        catch (Exception)
        {
            // Event callbacks must never leak a managed exception into SOLIDWORKS.
        }
    }

    void IApplicationEventSink.OnDocumentLoaded(string documentPath)
    {
        try
        {
            var document = string.IsNullOrEmpty(documentPath)
                ? null
                : _applicationSubscriber.GetOpenDocument(documentPath);

            if (document != null)
                SubscribeDocument(document);

            RaiseSignal(SolidWorksDocumentEventKind.Opened, documentPath ?? string.Empty);
        }
        catch (Exception)
        {
            // Event callbacks must never leak a managed exception into SOLIDWORKS.
        }
    }

    void IApplicationEventSink.OnDocumentClosing(string fileName)
    {
        try
        {
            RaiseSignal(SolidWorksDocumentEventKind.Closing, fileName ?? string.Empty);
        }
        catch (Exception)
        {
            // Event callbacks must never leak a managed exception into SOLIDWORKS.
        }
    }

    void IDocumentEventSink.OnDocumentDestroying(object document)
    {
        try
        {
            if (document == null)
                return;

            RemoveSubscription(document);
            RaiseSignal(SolidWorksDocumentEventKind.Closing, string.Empty);
        }
        catch (Exception)
        {
            // Event callbacks must never leak a managed exception into SOLIDWORKS.
        }
    }

    void IDocumentEventSink.OnDocumentSaved(string fileName)
    {
        try
        {
            RaiseSignal(SolidWorksDocumentEventKind.Saved, fileName ?? string.Empty);
        }
        catch (Exception)
        {
            // Event callbacks must never leak a managed exception into SOLIDWORKS.
        }
    }

    private void SubscribeActiveDocument()
    {
        var activeDocument = _applicationSubscriber.GetActiveDocument();
        if (activeDocument == null)
            return;

        _activeDocument = activeDocument;
        SubscribeDocument(activeDocument);
    }

    private void SubscribeDocument(object document)
    {
        if (_state == StateDisposed)
            return;

        if (_documentSubscriptions.ContainsKey(document))
            return;

        var subscription = _documentProvider.TryCreate(document, this);
        if (subscription == null)
            return;

        _documentSubscriptions.Add(document, subscription);
        try
        {
            subscription.Attach();
        }
        catch
        {
            _documentSubscriptions.Remove(document);
            try
            {
                subscription.Dispose();
            }
            catch (Exception)
            {
                // Best-effort rollback after a partial attach failure.
            }

            throw;
        }
    }

    private void RemoveSubscription(object document)
    {
        IDocumentSubscription subscription;
        if (!_documentSubscriptions.TryGetValue(document, out subscription))
            return;

        _documentSubscriptions.Remove(document);
        try
        {
            subscription.Dispose();
        }
        catch (Exception)
        {
            // Best-effort cleanup inside a SOLIDWORKS callback context.
        }

        if (ReferenceEquals(_activeDocument, document))
            _activeDocument = null;
    }

    private Exception UnsubscribeAll()
    {
        Exception first = null;

        foreach (var subscription in _documentSubscriptions.Values)
        {
            try
            {
                subscription.Dispose();
            }
            catch (Exception ex)
            {
                if (first == null)
                    first = ex;
            }
        }

        _documentSubscriptions.Clear();
        return first;
    }

    private void RaiseSignal(SolidWorksDocumentEventKind kind, string filePath)
    {
        if (_signalSink != null)
            _signalSink.Handle(new SolidWorksDocumentEvent(kind, filePath ?? string.Empty));
    }

    private void ThrowIfDisposed()
    {
        if (_state == StateDisposed)
            throw new ObjectDisposedException(nameof(SolidWorksEventLifecycle));
    }
}