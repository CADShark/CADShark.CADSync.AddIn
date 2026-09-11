using SolidWorks.Interop.sldworks;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CADShark.CADSync;

public class CommandManagerBuilder(ISldWorks app, int addId)
{
    public void Build(IEnumerable<CommandTabDefinition> tabs)
    {
#if CADSYNC_ADDIN_SMOKE
        SmokeFileLogger.Info($"CommandManagerBuilder.Build start | tabCount={tabs?.Count() ?? 0}");
#endif
        var cmdMgr = app.GetCommandManager(addId);

        foreach (var tabDef in tabs)
        foreach (var docType in tabDef.DocumentTypes)
            CreateTab(cmdMgr, tabDef, docType);
#if CADSYNC_ADDIN_SMOKE
        SmokeFileLogger.Info("CommandManagerBuilder.Build completed");
#endif
    }

    private void CreateTab(ICommandManager cmdMgr, CommandTabDefinition tabDef, int docType)
    {
        var existingTab = cmdMgr.GetCommandTab(docType, tabDef.Title);
#if CADSYNC_ADDIN_SMOKE
        SmokeFileLogger.Info($"CreateTab | docType={docType} | title={tabDef.Title} | existing={(existingTab != null)}");
#endif

        if (existingTab != null)
            cmdMgr.RemoveCommandTab(existingTab);

        var tab = cmdMgr.AddCommandTab(docType, tabDef.Title);
        if (tab == null)
        {
#if CADSYNC_ADDIN_SMOKE
            SmokeFileLogger.Error($"AddCommandTab returned null | title={tabDef.Title}", null);
            throw new InvalidOperationException($"SOLIDWORKS AddCommandTab failed for '{tabDef.Title}'.");
#endif
        }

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
#if CADSYNC_ADDIN_SMOKE
        SmokeFileLogger.Info($"CreateGroup | id={groupDef.UserId} | title={groupDef.Title} | errors={errors} | null={(group == null)}");
#endif
        if (group == null)
        {
#if CADSYNC_ADDIN_SMOKE
            throw new InvalidOperationException($"SOLIDWORKS CreateCommandGroup2 failed for '{groupDef.Title}' (id {groupDef.UserId}, errors {errors}).");
#endif
        }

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
#if CADSYNC_ADDIN_SMOKE
            SmokeFileLogger.Info($"AddCommandItem2 | name={cmd.Name} | callback={cmd.CallbackFunction} | commandId={cmd.CommandId} | index={commandIndex}");
#endif

            commandIndexes.Add(commandIndex);
        }

        group.HasToolbar = true;
        group.HasMenu = true;

        group.Activate();
#if CADSYNC_ADDIN_SMOKE
        SmokeFileLogger.Info($"Activate | groupId={groupDef.UserId}");
#endif

        return commandIndexes
            .Select(index => group.CommandID[index])
            .ToArray();
    }
}
