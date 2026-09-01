// Test-only compile stub.
//
// This stub exists only so that the production source file CADSyncAddIn.cs
// (linked into this test assembly) compiles without the full production DI
// composition root. It is never invoked by any test. It must not be used to
// assert runtime behavior of the real AppBootstrapper.
using Microsoft.Extensions.DependencyInjection;
using SolidWorks.Interop.sldworks;

namespace CADShark.CADSync;

public static class AppBootstrapper
{
    public static ServiceProvider Build(SldWorks swApp)
    {
        return new ServiceCollection().BuildServiceProvider();
    }
}
