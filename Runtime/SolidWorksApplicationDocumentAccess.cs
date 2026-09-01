using SolidWorks.Interop.sldworks;

namespace CADShark.CADSync.Runtime;

/// <summary>
/// Production <see cref="IApplicationDocumentAccess"/> over the real
/// SOLIDWORKS application object. COM reads are best-effort and never throw.
/// </summary>
internal sealed class SolidWorksApplicationDocumentAccess : IApplicationDocumentAccess
{
    private readonly SldWorks _application;

    internal SolidWorksApplicationDocumentAccess(SldWorks application)
    {
        if (application == null)
            throw new System.ArgumentNullException(nameof(application));

        _application = application;
    }

    public object GetActiveDocument()
    {
        try
        {
            return _application.ActiveDoc as ModelDoc2;
        }
        catch (System.Exception)
        {
            return null;
        }
    }

    public object GetOpenDocument(string fileName)
    {
        if (string.IsNullOrEmpty(fileName))
            return null;

        try
        {
            return _application.GetOpenDocumentByName(fileName) as ModelDoc2;
        }
        catch (System.Exception)
        {
            return null;
        }
    }
}
