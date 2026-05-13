using System.Collections.Generic;
using static System.String;

namespace CADShark.CADSync;

public class CommandTabDefinition
{
    public int UserId { get; set; }

    public string Title { get; set; } = Empty;
    public string ToolTip { get; set; } = Empty;
    public string Hint { get; set; } = Empty;

    public int Position { get; set; } = -1;

    public bool IgnorePrevious { get; set; } = true;

    public List<int> DocumentTypes { get; set; } = [];

    public List<CommandDefinition> Commands { get; set; } = [];

    public CommandGroupIcons Icons { get; set; } = new();
}