namespace CADShark.CADSync.Runtime;

internal interface IApplicationEventSink
{
    void OnActiveDocumentChanged();

    void OnDocumentCreated(object newDocument);

    void OnDocumentLoaded(string documentPath);

    void OnDocumentClosing(string fileName);
}