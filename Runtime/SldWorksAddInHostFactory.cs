using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swpublished;

namespace CADShark.CADSync.Runtime;

internal sealed class SldWorksAddInHostFactory : IAddInHostFactory
{
    public SldWorks Create(object thisSw, ISwAddin addin, int cookie)
    {
        var app = (SldWorks)thisSw;
        app.SetAddinCallbackInfo(0, addin, cookie);
        return app;
    }
}
