#if !CADSYNC_ADDIN_SMOKE
using CADShark.CADSync.UI;
using CADShark.CADSync.Application.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
#endif
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorks.Interop.swpublished;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace CADShark.CADSync;

[Guid("A871CC45-C50B-4B34-9E21-560500CDB963")]
[ComVisible(true)]
[ProgId("CADSync")]
public class CadSyncAddIn : ISwAddin
{
    private const string Title = "CADSync";
    private const string Description = "Description";


    private SldWorks _swApp;
    private CommandManager _cmdMgr;
    private int _cookie;

#if !CADSYNC_ADDIN_SMOKE
    private ServiceProvider _provider;
    private FormLauncher _formLauncher;
    private ICadSyncDiagnostics _diagnostics;
#endif

    public bool ConnectToSW(object thisSw, int cookie)
    {
        try
        {
#if CADSYNC_ADDIN_SMOKE
            SmokeFileLogger.Info($"ConnectToSW entered | cookie={cookie} | type={thisSw?.GetType().FullName}");
#endif
            _swApp = (SldWorks)thisSw;
#if CADSYNC_ADDIN_SMOKE
            SmokeFileLogger.Info("ConnectToSW cast to SldWorks success");
#endif
            _swApp.SetAddinCallbackInfo(0, this, cookie);
#if CADSYNC_ADDIN_SMOKE
            SmokeFileLogger.Info("SetAddinCallbackInfo success");
#endif
            _cookie = cookie;
            _cmdMgr = _swApp.GetCommandManager(_cookie);
#if CADSYNC_ADDIN_SMOKE
#if CADSYNC_ADDIN_SMOKE
            SmokeFileLogger.Info("GetCommandManager success | CADSYNC_ADDIN_SMOKE active | AppBootstrapper skipped");
#endif
#else
            _provider = AppBootstrapper.Build(_swApp);
            _formLauncher = _provider.GetRequiredService<FormLauncher>();
            _diagnostics = _provider.GetRequiredService<ICadSyncDiagnostics>();
#endif

            var builder = new CommandManagerBuilder(_swApp, _cookie);

            builder.Build(CreateUi());
#if CADSYNC_ADDIN_SMOKE
            SmokeFileLogger.Info("ConnectToSW success");
#endif

            return true;
        }
        catch (Exception ex)
        {
#if CADSYNC_ADDIN_SMOKE
            SmokeFileLogger.Error("ConnectToSW failed", ex);
#endif
            _swApp?.SendMsgToUser("Add-in failed to load:\n" + ex.Message);
            return false;
        }
    }

    public bool DisconnectFromSW()
    {
        try
        {
#if CADSYNC_ADDIN_SMOKE
            SmokeFileLogger.Info("DisconnectFromSW entered");
#endif
            if (_cmdMgr != null)
                foreach (var commandGroupId in CommandIds.CommandGroupIds)
                    _cmdMgr.RemoveCommandGroup2(commandGroupId, true);

#if !CADSYNC_ADDIN_SMOKE
            _provider?.Dispose();
            _provider = null;
            _formLauncher = null;
            _diagnostics = null;
#endif
            _cmdMgr = null;
            _swApp = null;

            GC.Collect();
            GC.WaitForPendingFinalizers();
#if CADSYNC_ADDIN_SMOKE
            SmokeFileLogger.Info("DisconnectFromSW success");
#endif

            return true;
        }
        catch (Exception ex)
        {
#if CADSYNC_ADDIN_SMOKE
            SmokeFileLogger.Error("DisconnectFromSW failed", ex);
#endif
            _swApp?.SendMsgToUser("Add-in failed to unload:\n" + ex.Message);
            return false;
        }
    }

    [ComRegisterFunction]
    private static void ComRegister(Type t)
    {
        var keyPath = $@"SOFTWARE\SolidWorks\AddIns\{t.GUID:b}";
        using var rk = Microsoft.Win32.Registry.LocalMachine.CreateSubKey(keyPath);
        if (rk == null) return;
        rk.SetValue(null, 1);
        rk.SetValue("Title", Title);
        rk.SetValue("Description", Description);
#if CADSYNC_ADDIN_SMOKE
        SmokeFileLogger.Info($"ComRegister success | GUID={t.GUID:b} | key={keyPath}");
#endif
    }

    [ComUnregisterFunction]
    private static void ComUnregister(Type t)
    {
        var keyPath = $@"SOFTWARE\SolidWorks\AddIns\{t.GUID:b}";
        Microsoft.Win32.Registry.LocalMachine.DeleteSubKey(keyPath, false);
#if CADSYNC_ADDIN_SMOKE
        SmokeFileLogger.Info($"ComUnregister success | GUID={t.GUID:b} | key={keyPath}");
#endif
    }

    private IEnumerable<CommandTabDefinition> CreateUi()
    {
        return
        [
            new CommandTabDefinition
            {
                UserId = CommandIds.AssemblyManager.Group,
                Title = "Менеджер складання",
                ToolTip = "Менеджер складання",
                Hint = "Менеджер складання",
                DocumentTypes ={ (int)swDocumentTypes_e.swDocASSEMBLY},
                Icons = new CommandGroupIcons
                {
                    Toolbar20 = IconPaths.Get("Part.png"),
                    Toolbar32 = IconPaths.Get("Part.png"),
                },
                Commands =
                {
                    new CommandDefinition
                    {
                        Name = "Дерево структури",
                        Position = 0,
                        HintString = "Показати дерево структури",
                        ToolTip = "Показати дерево структури",
                        ImageListIndex = 0,
                        CallbackFunction = nameof(OnStructureTreeClicked),
                        CommandId = CommandIds.AssemblyManager.StructureTree,
                        TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                    },
                    new CommandDefinition
                    {
                        Name = "Карточка документа",
                        Position = 1,
                        HintString = "Карточка документа",
                        ToolTip = "Карточка документа",
                        ImageListIndex = 1,
                        CallbackFunction = nameof(OnDocumentCardClicked),
                        CommandId = CommandIds.AssemblyManager.DocumentCard,
                        TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                    }
                }
            },

            new CommandTabDefinition
            {
                UserId = CommandIds.PartManager.Group,
                Title = "Менеджер деталі",
                ToolTip = "Менеджер деталі",
                Hint = "Менеджер деталі",
                DocumentTypes = {(int)swDocumentTypes_e.swDocPART},
                Icons = new CommandGroupIcons
                {
                    Toolbar20 = IconPaths.Get("Part.png"),
                    Toolbar32 = IconPaths.Get("Part.png"),
                },
                Commands =
                {
                    new CommandDefinition
                    {
                        Name = "Дерево структури",
                        Position = 0,
                        HintString = "Показати Дерево структури",
                        ToolTip = "Показати Дерево структури",
                        ImageListIndex = 0,
                        CallbackFunction = nameof(OnStructureTreeClicked),
                        CommandId = CommandIds.PartManager.StructureTree,
                        TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                    },
                    new CommandDefinition
                    {
                        Name = "Карточка документа",
                        Position = 1,
                        HintString = "Карточка документа",
                        ToolTip = "Карточка документа",
                        ImageListIndex = 1,
                        CallbackFunction = nameof(OnDocumentCardClicked),
                        CommandId = CommandIds.PartManager.DocumentCard,
                        TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                    }
                }
            },

            new CommandTabDefinition
            {
                UserId = CommandIds.DrawingManager.Group,
                Title = "Оформлення",
                ToolTip = "Оформлення",
                Hint = "Оформлення",
                DocumentTypes = {(int)swDocumentTypes_e.swDocDRAWING},
                                Icons = new CommandGroupIcons
                {
                    Toolbar20 = IconPaths.Get("Drawing.png"),
                    Toolbar32 = IconPaths.Get("Drawing.png"),
                },
                Commands =
                {
                    new CommandDefinition
                    {
                        Name = "Формат",
                        Position = 0,
                        HintString = "Формат",
                        ToolTip = "Формат",
                        ImageListIndex = 0,
                        CallbackFunction = nameof(OnFormatClicked),
                        CommandId = CommandIds.DrawingManager.Format,
                        TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                    },
                    new CommandDefinition
                    {
                        Name = "Карточка документа",
                        Position = 1,
                        HintString = "Карточка документа",
                        ToolTip = "Карточка документа",
                        ImageListIndex = 1,
                        CallbackFunction = nameof(OnDocumentCardClicked),
                        CommandId = CommandIds.DrawingManager.DocumentCard,
                        TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                    },
                    new CommandDefinition
                    {
                        Name = "Технічні вимоги",
                        Position = 2,
                        HintString = "Технічні вимоги",
                        ToolTip = "Технічні вимоги",
                        ImageListIndex = 2,
                        CallbackFunction = nameof(OnRoughnessClicked),
                        CommandId = CommandIds.DrawingManager.TechnicalRequirements,
                        TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                    },
                    new CommandDefinition
                    {
                        Name = "Шорсткість",
                        Position = 3,
                        HintString = "Шорсткість",
                        ToolTip = "Шорсткість",
                        ImageListIndex = 3,
                        CallbackFunction = nameof(OnRoughnessClicked),
                        CommandId = CommandIds.DrawingManager.Roughness,
                        TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                    },
                    new CommandDefinition
                    {
                        Name = "Шорсткість невказаних",
                        Position = 4,
                        HintString = "Шорсткість невказаних",
                        ToolTip = "Шорсткість невказаних",
                        ImageListIndex = 4,
                        CallbackFunction = nameof(OnUnspecifiedRoughnessClicked),
                        CommandId = CommandIds.DrawingManager.UnspecifiedRoughness,
                        TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                    }
                }
            }
        ];
    }

    // Callback methods
    public void OnStructureTreeClicked()
    {
#if CADSYNC_ADDIN_SMOKE
        SmokeFileLogger.Warn("OnStructureTreeClicked ignored in smoke mode");
#else
        ExecuteCommand(() => _formLauncher.ShowStructureTree());
#endif
    }

    public void OnDocumentCardClicked()
    {
#if CADSYNC_ADDIN_SMOKE
        SmokeFileLogger.Warn("OnDocumentCardClicked ignored in smoke mode");
#else
        try
        {
            _diagnostics?.Info("DocumentCard.Callback.Enter", DescribeActiveDocument());
            _diagnostics?.Info("DocumentCard.Callback.BeforeLauncher", "FormLauncher.ShowDocProp");
            _formLauncher.ShowDocProp();
            _diagnostics?.Info("DocumentCard.Callback.AfterLauncher", "FormLauncher.ShowDocProp returned");
        }
        catch (Exception ex)
        {
            _diagnostics?.Error("DocumentCard.Callback.Error", DescribeActiveDocument(), ex);
            _swApp?.SendMsgToUser("CADSync command failed:\n" + ex.Message);
        }
#endif
    }

    public void OnFormatClicked()
    {
#if CADSYNC_ADDIN_SMOKE
        SmokeFileLogger.Warn("OnFormatClicked ignored in smoke mode");
#else
        ExecuteCommand(() => _formLauncher.ShowSheetParam());
#endif
    }

    // Drawing
    public void OnRoughnessClicked()
    {
#if CADSYNC_ADDIN_SMOKE
        SmokeFileLogger.Warn("OnRoughnessClicked ignored in smoke mode");
#else
        ExecuteCommand(() => _formLauncher.ShowRoughness());
#endif
    }

    public void OnUnspecifiedRoughnessClicked()
    {
#if CADSYNC_ADDIN_SMOKE
        SmokeFileLogger.Warn("OnUnspecifiedRoughnessClicked ignored in smoke mode");
#else
        ExecuteCommand(() => _formLauncher.ShowUnspecifiedRoughness());
#endif
    }

    private void ExecuteCommand(Action command)
    {
#if !CADSYNC_ADDIN_SMOKE
        try
        {
            if (_formLauncher == null)
                throw new InvalidOperationException("Form launcher is not initialized.");

            command();
        }
        catch (Exception ex)
        {
            _swApp?.SendMsgToUser("CADSync command failed:\n" + ex.Message);
        }
#endif
    }

#if !CADSYNC_ADDIN_SMOKE
    private string DescribeActiveDocument()
    {
        try
        {
            var document = (ModelDoc2)_swApp?.ActiveDoc;
            if (document == null)
                return "swApp=" + (_swApp == null ? "<null>" : "available") + " activeDocument=<null>";

            var configuration = document.ConfigurationManager?.ActiveConfiguration?.Name ?? "<null>";
            return $"swApp=available type={document.GetType()} title={document.GetTitle() ?? "<null>"} path={document.GetPathName() ?? "<null>"} configuration={configuration}";
        }
        catch (Exception ex)
        {
            return $"activeDocumentContextError={ex.GetType().FullName}: {ex.Message}";
        }
    }
#endif
}
