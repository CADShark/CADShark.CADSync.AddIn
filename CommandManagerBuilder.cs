using System;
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
        {
            foreach (var docType in tabDef.DocumentTypes)
            {
                CreateTab(cmdMgr, tabDef, docType);
            }
        }
    }

    private void CreateTab(ICommandManager cmdMgr, CommandTabDefinition tabDef, int docType)
    {
        var existingTab = cmdMgr.GetCommandTab(docType, tabDef.Title);

        if (existingTab != null)
            cmdMgr.RemoveCommandTab(existingTab);

        var tab = cmdMgr.AddCommandTab(docType, tabDef.Title);

        var box = tab.AddCommandTabBox();

        foreach (var groupDef in tabDef.Groups)
        {
            var group = CreateGroup(cmdMgr, groupDef, docType);

            var cmdIds = groupDef.Commands
                .Select((_, i) => group.CommandID[i])
                .ToArray();

            var textTypes = groupDef.Commands
                .Select(c => (int)c.TextDisplay)
                .ToArray();

            box.AddCommands(cmdIds, textTypes);
        }
    }

    private ICommandGroup CreateGroup(ICommandManager cmdMgr, CommandGroupDefinition groupDef, int docType)
    {
        int groupId = GenerateStableId($"{docType}_{groupDef.Title}_{Guid.NewGuid()}");

        int errors = 0;

        var group = cmdMgr.CreateCommandGroup2(
            groupId,
            groupDef.Title,
            groupDef.Title,
            "",
            -1,
            true,
            ref errors);

        int index = 0;

        foreach (var cmd in groupDef.Commands)
        {
            group.AddCommandItem2(
                cmd.Title,
                -1,
                cmd.Tooltip,
                cmd.Tooltip,
                index,
                cmd.Callback,
                "",
                index,
                (int)swCommandItemType_e.swMenuItem |
                (int)swCommandItemType_e.swToolbarItem);

            index++;
        }

        group.HasToolbar = true;
        group.HasMenu = true;

        group.Activate();

        return group;
    }

    private int GenerateStableId(string input)
    {
        return Math.Abs(input.GetHashCode());
    }
}