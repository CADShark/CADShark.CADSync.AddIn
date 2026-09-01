using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swpublished;

namespace CADShark.CADSync.Runtime;

internal interface IAddInHostFactory
{
    SldWorks Create(object thisSw, ISwAddin addin, int cookie);
}
