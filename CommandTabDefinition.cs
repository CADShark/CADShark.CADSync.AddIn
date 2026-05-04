using System.Collections.Generic;

namespace CADShark.CADSync;

public class CommandTabDefinition
{
    public string Title { get; set; } = string.Empty;
    public List<int> DocumentTypes { get; set; } = new();
    public List<CommandGroupDefinition> Groups { get; set; } = new();
}