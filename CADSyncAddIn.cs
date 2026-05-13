using CADShark.CADSync.Application.UI;
using Microsoft.Extensions.DependencyInjection;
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
    private const string StructureTree = @"D:\Projects\CADShark.CADSync.AddIn\Browser.png";
    private const string DocumentCardIcon = @"D:\Projects\CADShark.CADSync.AddIn\DocCard.png";
    private const string DrawingDocumentCardIcon = @"D:\Projects\CADShark.CADSync.AddIn\Browser.png";
    private const string FormatIcon = @"D:\Projects\CADShark.CADSync.AddIn\Format.png";
    private const string RoughnessIcon = @"D:\Projects\CADShark.CADSync.AddIn\Browser.png";
    private const string UnspecifiedRoughnessIcon = @"D:\Projects\CADShark.CADSync.AddIn\Browser.png";


    private SldWorks _swApp;
    private CommandManager _cmdMgr;
    private int _cookie;

    private ServiceProvider _provider;
    private FormLauncher _formLauncher;

    public bool ConnectToSW(object thisSw, int cookie)
    {
        try
        {
            _swApp = (SldWorks)thisSw;
            _swApp.SetAddinCallbackInfo(0, this, cookie);
            _cookie = cookie;
            _cmdMgr = _swApp.GetCommandManager(_cookie);
            _provider = AppBootstrapper.Build(_swApp);
            _formLauncher = _provider.GetRequiredService<FormLauncher>();

            var builder = new CommandManagerBuilder(_swApp, _cookie);

            builder.Build(CreateUi());

            return true;
        }
        catch (Exception ex)
        {
            _swApp?.SendMsgToUser("Add-in failed to load:\n" + ex.Message);
            return false;
        }
    }

    public bool DisconnectFromSW()
    {
        try
        {
            if (_cmdMgr != null)
                foreach (var commandGroupId in CommandIds.CommandGroupIds)
                    _cmdMgr.RemoveCommandGroup2(commandGroupId, true);

            _provider?.Dispose();
            _provider = null;
            _formLauncher = null;
            _cmdMgr = null;
            _swApp = null;

            GC.Collect();
            GC.WaitForPendingFinalizers();

            return true;
        }
        catch (Exception ex)
        {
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
    }

    [ComUnregisterFunction]
    private static void ComUnregister(Type t)
    {
        var keyPath = $@"SOFTWARE\SolidWorks\AddIns\{t.GUID:b}";
        Microsoft.Win32.Registry.LocalMachine.DeleteSubKey(keyPath, false);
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
                    Toolbar20 =
                        @"D:\Projects\CADShark.CADSync.AddIn\Icons\part_toolbar20.png",

                    Toolbar32 =
                        @"D:\Projects\CADShark.CADSync.AddIn\Icons\part_toolbar32.png"
                },
                Commands =
                {
                    new CommandDefinition
                    {
                        Name = "Показати дерево структури",
                        Position = 0,
                        HintString = "Дерево структури",
                        ToolTip = "Дерево структури",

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
                    Toolbar20 =
                        @"D:\Part.png",

                    Toolbar32 =
                        @"D:\Part.png"
                },
                Commands =
                {
                    new CommandDefinition
                    {
                        Name = "Показати дерево структури",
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
                    Toolbar20 =
                        @"D:\Drawing.png",

                    Toolbar32 =
                        @"D:\Drawing.png"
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
        _formLauncher.ShowStructureTree();
    }

    public void OnDocumentCardClicked()
    {
        _formLauncher.ShowDocProp();
    }

    public void OnFormatClicked()
    {
        _formLauncher.ShowSheetParam();
    }

    // Drawing
    public void OnRoughnessClicked()
    {
        _formLauncher.ShowRoughness();
    }

    public void OnUnspecifiedRoughnessClicked()
    {
        _formLauncher.ShowUnspecifiedRoughness();
    }
}
