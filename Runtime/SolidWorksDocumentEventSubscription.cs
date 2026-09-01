using System;
using SolidWorks.Interop.sldworks;

namespace CADShark.CADSync.Runtime;

internal sealed class SolidWorksDocumentEventSubscription : IDocumentSubscription
{
    private readonly ModelDoc2 _document;
    private readonly IDocumentEventSink _sink;
    private readonly DPartDocEvents_Event _partEvents;
    private readonly DAssemblyDocEvents_Event _assemblyEvents;
    private readonly DDrawingDocEvents_Event _drawingEvents;
    private bool _disposed;

    internal SolidWorksDocumentEventSubscription(
        ModelDoc2 document,
        IDocumentEventSink sink,
        DPartDocEvents_Event partEvents,
        DAssemblyDocEvents_Event assemblyEvents,
        DDrawingDocEvents_Event drawingEvents)
    {
        _document = document ?? throw new ArgumentNullException(nameof(document));
        _sink = sink ?? throw new ArgumentNullException(nameof(sink));
        _partEvents = partEvents;
        _assemblyEvents = assemblyEvents;
        _drawingEvents = drawingEvents;
    }

    public object Document => _document;

    public void Attach()
    {
        ThrowIfDisposed();

        if (_partEvents != null)
        {
            _partEvents.DestroyNotify2 += OnDestroyNotify2;
            _partEvents.FileSaveNotify += OnFileSaveNotify;
            _partEvents.FileSavePostNotify += OnFileSavePostNotify;
        }

        if (_assemblyEvents != null)
        {
            _assemblyEvents.DestroyNotify2 += OnDestroyNotify2;
            _assemblyEvents.FileSaveNotify += OnFileSaveNotify;
            _assemblyEvents.FileSavePostNotify += OnFileSavePostNotify;
        }

        if (_drawingEvents != null)
        {
            _drawingEvents.DestroyNotify2 += OnDestroyNotify2;
            _drawingEvents.FileSaveNotify += OnFileSaveNotify;
            _drawingEvents.FileSavePostNotify += OnFileSavePostNotify;
        }
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        Exception first = null;

        if (_partEvents != null)
        {
            try
            {
                _partEvents.DestroyNotify2 -= OnDestroyNotify2;
            }
            catch (Exception ex)
            {
                first = first ?? ex;
            }

            try
            {
                _partEvents.FileSaveNotify -= OnFileSaveNotify;
            }
            catch (Exception ex)
            {
                first = first ?? ex;
            }

            try
            {
                _partEvents.FileSavePostNotify -= OnFileSavePostNotify;
            }
            catch (Exception ex)
            {
                first = first ?? ex;
            }
        }

        if (_assemblyEvents != null)
        {
            try
            {
                _assemblyEvents.DestroyNotify2 -= OnDestroyNotify2;
            }
            catch (Exception ex)
            {
                first = first ?? ex;
            }

            try
            {
                _assemblyEvents.FileSaveNotify -= OnFileSaveNotify;
            }
            catch (Exception ex)
            {
                first = first ?? ex;
            }

            try
            {
                _assemblyEvents.FileSavePostNotify -= OnFileSavePostNotify;
            }
            catch (Exception ex)
            {
                first = first ?? ex;
            }
        }

        if (_drawingEvents != null)
        {
            try
            {
                _drawingEvents.DestroyNotify2 -= OnDestroyNotify2;
            }
            catch (Exception ex)
            {
                first = first ?? ex;
            }

            try
            {
                _drawingEvents.FileSaveNotify -= OnFileSaveNotify;
            }
            catch (Exception ex)
            {
                first = first ?? ex;
            }

            try
            {
                _drawingEvents.FileSavePostNotify -= OnFileSavePostNotify;
            }
            catch (Exception ex)
            {
                first = first ?? ex;
            }
        }

        if (first != null)
            throw first;
    }

    private int OnDestroyNotify2(int destroyType)
    {
        _sink.OnDocumentDestroying(_document);
        return 0;
    }

    private int OnFileSaveNotify(string fileName)
    {
        // FileSaveNotify is the pre-save notification. The canonical Saved
        // signal is emitted only from FileSavePostNotify to avoid duplicate
        // normalized signals for a single physical save (A3-REVIEW-004).
        return 0;
    }

    private int OnFileSavePostNotify(int saveType, string fileName)
    {
        _sink.OnDocumentSaved(fileName);
        return 0;
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(SolidWorksDocumentEventSubscription));
    }
}