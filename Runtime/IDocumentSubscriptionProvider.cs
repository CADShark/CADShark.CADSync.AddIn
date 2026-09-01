namespace CADShark.CADSync.Runtime;

internal interface IDocumentSubscriptionProvider
{
    IDocumentSubscription TryCreate(object document, IDocumentEventSink sink);
}