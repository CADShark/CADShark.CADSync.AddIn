using System;
using SolidWorks.Interop.sldworks;

namespace CADShark.CADSync.Runtime;

internal class CommandGroupRemover : ICommandGroupRemover
{
    private readonly CommandManager _commandManager;

    internal CommandGroupRemover(CommandManager commandManager)
    {
        _commandManager = commandManager ?? throw new ArgumentNullException(nameof(commandManager));
    }

    public void Remove(int commandGroupId)
    {
        _commandManager.RemoveCommandGroup2(commandGroupId, true);
    }
}
