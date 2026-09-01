namespace CADShark.CADSync.Runtime;

internal interface IApplicationEventSubscriber
{
    void Subscribe(IApplicationEventSink sink);

    void Unsubscribe();

    object GetActiveDocument();

    object GetOpenDocument(string fileName);
}