using SolidWorks.Interop.swconst;

namespace CADShark.CADSync;

public class CommandDefinition
{
    public string Title { get; set; } = string.Empty;
    public string Tooltip { get; set; } = string.Empty;
    public string Callback { get; set; } = string.Empty;
    public string IconPath { get; set; } = string.Empty;
    public swCommandTabButtonTextDisplay_e TextDisplay { get; set; } =
        swCommandTabButtonTextDisplay_e.swCommandTabButton_TextBelow;
}