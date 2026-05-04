using System.Collections.Generic;

namespace CADShark.CADSync;

public class CommandGroupDefinition
{
    public string Title { get; set; } = string.Empty;

    public List<CommandDefinition> Commands { get; set; } = new();
}