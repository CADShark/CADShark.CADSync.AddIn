using System.Collections.Generic;
using System.Linq;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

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


        var group = CreateGroup(cmdMgr, tabDef);

        var cmdIds = tabDef.Commands
            .Select((_, i) => group.CommandID[i])
            .ToArray();

        var textTypes = tabDef.Commands
            .Select(c => (int)c.TextDisplay)
            .ToArray();

        box.AddCommands(cmdIds, textTypes);
    }

    private ICommandGroup CreateGroup(ICommandManager cmdMgr, CommandTabDefinition groupDef)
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

        var index = 0;

        foreach (var cmd in groupDef.Commands)
        {
            group.AddCommandItem2(
                cmd.Name,
                cmd.Position,
                cmd.HintString,
                cmd.ToolTip,
                index,
                cmd.CallbackFunction,
                cmd.EnableMethod,
                cmd.ComandId,
                (int)swCommandItemType_e.swMenuItem |
                (int)swCommandItemType_e.swToolbarItem);

            index++;
        }

        group.HasToolbar = true;
        group.HasMenu = true;

        group.Activate();

        return group;
    }
}