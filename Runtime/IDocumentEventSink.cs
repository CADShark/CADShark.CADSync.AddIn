namespace CADShark.CADSync.Runtime;

internal interface IDocumentEventSink
{
    void OnDocumentDestroying(object document);

    void OnDocumentSaved(string fileName);
}