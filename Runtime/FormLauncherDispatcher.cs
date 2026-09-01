using System;
using CADShark.CADSync.Application.UI;

namespace CADShark.CADSync.Runtime;

internal class FormLauncherDispatcher : IAddInCommandDispatcher
{
    private readonly FormLauncher _launcher;

    internal FormLauncherDispatcher(FormLauncher launcher)
    {
        _launcher = launcher ?? throw new ArgumentNullException(nameof(launcher));
    }

    public void ShowStructureTree() => _launcher.ShowStructureTree();

    public void ShowDocProp() => _launcher.ShowDocProp();

    public void ShowSheetParam() => _launcher.ShowSheetParam();

    public void ShowRoughness() => _launcher.ShowRoughness();

    public void ShowUnspecifiedRoughness() => _launcher.ShowUnspecifiedRoughness();
}
