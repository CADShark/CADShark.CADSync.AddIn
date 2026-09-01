namespace CADShark.CADSync.Runtime;

internal interface ISolidWorksDocumentEventSink
{
    void Handle(SolidWorksDocumentEvent documentEvent);
}