namespace CADShark.CADSync.Runtime;

/// <summary>
/// Narrow seam isolating the subscriber from the SOLIDWORKS application COM
/// object so the real subscriber can be constructed and tested in-process.
/// </summary>
internal interface IApplicationDocumentAccess
{
    object GetActiveDocument();

    object GetOpenDocument(string fileName);
}
