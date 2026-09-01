using System;
using SolidWorks.Interop.sldworks;

namespace CADShark.CADSync.Runtime;

internal sealed class SolidWorksDocumentSubscriptionProvider : IDocumentSubscriptionProvider
{
    public IDocumentSubscription TryCreate(object document, IDocumentEventSink sink)
    {
        if (document == null)
            throw new ArgumentNullException(nameof(document));
        if (sink == null)
            throw new ArgumentNullException(nameof(sink));

        var modelDoc = document as ModelDoc2;
        if (modelDoc == null)
            return null;

        var drawing = modelDoc as DrawingDoc;
        if (drawing != null)
            return new SolidWorksDocumentEventSubscription(modelDoc, sink, null, null, (DDrawingDocEvents_Event)drawing);

        var assembly = modelDoc as AssemblyDoc;
        if (assembly != null)
            return new SolidWorksDocumentEventSubscription(modelDoc, sink, null, (DAssemblyDocEvents_Event)assembly, null);

        var part = modelDoc as PartDoc;
        if (part != null)
            return new SolidWorksDocumentEventSubscription(modelDoc, sink, (DPartDocEvents_Event)part, null, null);

        return null;
    }
}