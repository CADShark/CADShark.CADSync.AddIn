using SolidWorks.Interop.sldworks;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace CADShark.CADSync;

public class CommandManagerBuilder(ISldWorks app, int addId)
{
    public void Build(IEnumerable<CommandTabDefinition> tabs)
    {
        var cmdMgr = app.GetCommandManager(addId);

        foreach (var tabDef in tabs)
        foreach (var docType in tabDef.DocumentTypes)
            CreateTab(cmdMgr, tabDef, docType);
    }

    private void CreateTab(ICommandManager cmdMgr, CommandTabDefinition tabDef, int docType)
    {
        var existingTab = cmdMgr.GetCommandTab(docType, tabDef.Title);

        if (existingTab != null)
            cmdMgr.RemoveCommandTab(existingTab);

        var tab = cmdMgr.AddCommandTab(docType, tabDef.Title);

        var box = tab.AddCommandTabBox();


        var cmdIds = CreateGroup(cmdMgr, tabDef);

        var textTypes = tabDef.Commands
            .Select(c => (int)c.TextDisplay)
            .ToArray();

        box.AddCommands(cmdIds, textTypes);
    }

    private int[] CreateGroup(
        ICommandManager cmdMgr,
        CommandTabDefinition groupDef)
    {
        var errors = 0;

        var group = cmdMgr.CreateCommandGroup2(
            groupDef.UserId,
            groupDef.Title,
            groupDef.ToolTip,
            groupDef.Hint,
            groupDef.Position,
            groupDef.IgnorePrevious,
            ref errors);

        // Bitmap strips
        group.IconList = new[]
        {
            groupDef.Icons.Toolbar20
        };

        group.MainIconList = new[]
        {
            string.IsNullOrWhiteSpace(groupDef.Icons.Toolbar32)
                ? groupDef.Icons.Toolbar20
                : groupDef.Icons.Toolbar32
        };

        var commandIndexes = new List<int>();

        foreach (var cmd in groupDef.Commands)
        {
            var commandIndex = group.AddCommandItem2(
                cmd.Name,
                cmd.Position,
                cmd.HintString,
                cmd.ToolTip,
                cmd.ImageListIndex,
                cmd.CallbackFunction,
                cmd.EnableMethod,
                cmd.CommandId,
                cmd.MenuTbOption);

            commandIndexes.Add(commandIndex);
        }

        group.HasToolbar = true;
        group.HasMenu = true;

        group.Activate();

        return commandIndexes
            .Select(index => group.CommandID[index])
            .ToArray();
    }
}