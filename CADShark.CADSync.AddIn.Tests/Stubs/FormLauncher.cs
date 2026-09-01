// Test-only compile stub.
//
// This stub exists only so that the production source file CADSyncAddIn.cs
// (linked into this test assembly) compiles without the production CADSync.UI
// forms. It is never invoked by any test and implements no user-visible
// behavior. It must not be used to assert the real FormLauncher semantics.
namespace CADShark.CADSync.Application.UI;

public class FormLauncher
{
    public void ShowDocProp() { }
    public void ShowSheetParam() { }
    public void ShowRoughness() { }
    public void ShowUnspecifiedRoughness() { }
    public void ShowStructureTree() { }
}
