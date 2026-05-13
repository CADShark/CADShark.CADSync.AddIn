using SolidWorks.Interop.swconst;

namespace CADShark.CADSync;

public class CommandDefinition
{
    public string Name { get; set; } = "";
    public int Position { get; set; } = -1;
    public string HintString { get; set; } = "";
    public string ToolTip { get; set; } = "";

    // Индекс иконки внутри strip
    public int ImageListIndex { get; set; } = -1;

    public string CallbackFunction { get; set; } = "";
    public string EnableMethod { get; set; } = "";

    public int CommandId { get; set; }

    public int MenuTbOption { get; set; } =
        (int)swCommandItemType_e.swMenuItem |
        (int)swCommandItemType_e.swToolbarItem;

    public swCommandTabButtonTextDisplay_e TextDisplay { get; set; }
}