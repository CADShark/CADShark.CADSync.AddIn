using SolidWorks.Interop.sldworks;

namespace CADShark.CADSync.Runtime;

internal interface IAddInRuntimeFactory
{
    IAddInRuntime Create(SldWorks app, int cookie);
}
