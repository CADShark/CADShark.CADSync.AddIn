namespace CADShark.CADSync.Runtime;

internal readonly struct SolidWorksDocumentEvent
{
    internal SolidWorksDocumentEvent(SolidWorksDocumentEventKind kind, string filePath)
    {
        Kind = kind;
        FilePath = filePath ?? string.Empty;
    }

    internal SolidWorksDocumentEventKind Kind { get; }

    internal string FilePath { get; }
}