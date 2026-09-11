#if !CADSYNC_ADDIN_SMOKE
using CADShark.CADSync.UI;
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
#endif

    public bool ConnectToSW(object thisSw, int cookie)
    {
        try
        {
            SmokeFileLogger.Info($"ConnectToSW entered | cookie={cookie} | type={thisSw?.GetType().FullName}");
            _swApp = (SldWorks)thisSw;
            SmokeFileLogger.Info("ConnectToSW cast to SldWorks success");
            _swApp.SetAddinCallbackInfo(0, this, cookie);
            SmokeFileLogger.Info("SetAddinCallbackInfo success");
            _cookie = cookie;
            _cmdMgr = _swApp.GetCommandManager(_cookie);
#if CADSYNC_ADDIN_SMOKE
            SmokeFileLogger.Info("GetCommandManager success | CADSYNC_ADDIN_SMOKE active | AppBootstrapper skipped");
#else
            _provider = AppBootstrapper.Build(_swApp);
            _formLauncher = _provider.GetRequiredService<FormLauncher>();
#endif

            var builder = new CommandManagerBuilder(_swApp, _cookie);

            builder.Build(CreateUi());
            SmokeFileLogger.Info("ConnectToSW success");

            return true;
        }
        catch (Exception ex)
        {
            SmokeFileLogger.Error("ConnectToSW failed", ex);
            _swApp?.SendMsgToUser("Add-in failed to load:\n" + ex.Message);
            return false;
        }
    }

    public bool DisconnectFromSW()
    {
        try
        {
            SmokeFileLogger.Info("DisconnectFromSW entered");
            if (_cmdMgr != null)
                foreach (var commandGroupId in CommandIds.CommandGroupIds)
                    _cmdMgr.RemoveCommandGroup2(commandGroupId, true);

#if !CADSYNC_ADDIN_SMOKE
            _provider?.Dispose();
            _provider = null;
            _formLauncher = null;
#endif
            _cmdMgr = null;
            _swApp = null;

            GC.Collect();
            GC.WaitForPendingFinalizers();
            SmokeFileLogger.Info("DisconnectFromSW success");

            return true;
        }
        catch (Exception ex)
        {
            SmokeFileLogger.Error("DisconnectFromSW failed", ex);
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
        SmokeFileLogger.Info($"ComRegister success | GUID={t.GUID:b} | key={keyPath}");
    }

    [ComUnregisterFunction]
    private static void ComUnregister(Type t)
    {
        var keyPath = $@"SOFTWARE\SolidWorks\AddIns\{t.GUID:b}";
        Microsoft.Win32.Registry.LocalMachine.DeleteSubKey(keyPath, false);
        SmokeFileLogger.Info($"ComUnregister success | GUID={t.GUID:b} | key={keyPath}");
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
                        CommandId = CommandIds.DrawingManager.Roughness,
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
        ExecuteCommand(() => _formLauncher.ShowDocProp());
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
}
