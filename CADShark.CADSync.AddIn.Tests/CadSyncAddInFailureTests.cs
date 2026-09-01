using CADShark.CADSync.Runtime;
using CADShark.CADSync.Tests.TestDoubles;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CADShark.CADSync.Tests;

[TestClass]
public class CadSyncAddInFailureTests
{
    [TestMethod]
    // TEST-A2-013
    public void Connect_Start_And_Cleanup_Failure_Does_Not_Escape_Com_Boundary()
    {
        var runtime = new ThrowingRuntime();
        var addIn = new CadSyncAddIn(
            new ThrowingRuntimeFactory(runtime),
            new FakeHostFactory());

        bool result;

        // ConnectToSW must not throw even though Start() and Dispose() both throw.
        try
        {
            result = addIn.ConnectToSW(thisSw: null, cookie: 1);
        }
        catch
        {
            Assert.Fail("ConnectToSW must not throw when Start and cleanup both fail.");
            return;
        }

        Assert.IsFalse(result);
        Assert.AreEqual(1, runtime.DisposeCount, "Cleanup must be attempted exactly once.");

        // The failed runtime was never published as the active runtime:
        // a subsequent command callback must not invoke Execute on it.
        addIn.OnFormatClicked();
        Assert.AreEqual(0, runtime.ExecuteCount, "Failed runtime must not execute commands.");

        // The section is left disconnected: a subsequent disconnect is safe.
        Assert.IsTrue(addIn.DisconnectFromSW());
    }
}