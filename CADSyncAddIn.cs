using CADShark.CADSync.Application.Templates;
using CADShark.CADSync.Application.UI;
using CADShark.CADSync.UI;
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

                Commands =
                {
                    new CommandDefinition
                    {
                        Name = "Дерево структури",
                        Position = 0,
                        HintString = "Дерево структури",
                        ToolTip = "Дерево структури",
                        CallbackFunction = nameof(OnStructureTreeClicked),
                        ComandId = CommandIds.AssemblyManager.StructureTree,
                        TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                    },
                    new CommandDefinition
                    {
                        Name = "Карточка документа",
                        Position = 1,
                        HintString = "Карточка документа",
                        ToolTip = "Карточка документа",
                        CallbackFunction = nameof(OnDocumentCardClicked),
                        ComandId = CommandIds.AssemblyManager.DocumentCard,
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

                Commands =
                {
                    new CommandDefinition
                    {
                        Name = "Дерево структури",
                        Position = 0,
                        HintString = "Дерево структури",
                        ToolTip = "Дерево структури",
                        CallbackFunction = nameof(OnStructureTreeClicked),
                        ComandId = CommandIds.PartManager.StructureTree,
                        MenuTbOption = (int)swCommandItemType_e.swMenuItem,
                        TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                    },
                    new CommandDefinition
                    {
                        Name = "Карточка документа",
                        Position = 1,
                        HintString = "Карточка документа",
                        ToolTip = "Карточка документа",
                        CallbackFunction = nameof(OnDocumentCardClicked),
                        ComandId = CommandIds.PartManager.DocumentCard,
                        MenuTbOption = (int)swCommandItemType_e.swMenuItem,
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

                Commands =
                {
                    new CommandDefinition
                    {
                        Name = "Формат",
                        Position = 0,
                        HintString = "Формат",
                        ToolTip = "Формат",
                        CallbackFunction = nameof(OnFormatClicked),
                        ComandId = CommandIds.DrawingManager.Format,
                        TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                    },
                    new CommandDefinition
                    {
                        Name = "Карточка документа",
                        Position = 1,
                        HintString = "Карточка документа",
                        ToolTip = "Карточка документа",
                        CallbackFunction = nameof(OnDocumentCardClicked),
                        ComandId = CommandIds.DrawingManager.DocumentCard,
                        TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                    },
                    new CommandDefinition
                    {
                        Name = "Шорсткість",
                        Position = 2,
                        HintString = "Шорсткість",
                        ToolTip = "Шорсткість",
                        CallbackFunction = nameof(OnRoughnessClicked),
                        ComandId = CommandIds.DrawingManager.Roughness,
                        TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                    },
                    new CommandDefinition
                    {
                        Name = "Шорсткість невказаних",
                        Position = 3,
                        HintString = "Шорсткість невказаних",
                        ToolTip = "Шорсткість невказаних",
                        CallbackFunction = nameof(OnUnspecifiedRoughnessClicked),
                        ComandId = CommandIds.DrawingManager.UnspecifiedRoughness,
                        TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                    }
                }
            }
        ];
    }

    // Callback methods
    public void OnStructureTreeClicked()
    {
        var form = new StructureTreeForm(_swApp);
        form.ShowDialog();
        _formLauncher.ShowStructureTree();
    }

    public void OnDocumentCardClicked()
    {
        var swModelDoc = (ModelDoc2)_swApp.ActiveDoc;
        var form = new DocPropForm(swModelDoc);
        form.ShowDialog();
        //_formLauncher.ShowDocProp();
    }

    public void OnFormatClicked()
    {
        var form = new FormSheetParam(
            _provider.GetRequiredService<CreateDwgTemplateService>());
        form.ShowDialog();
    }

    // Drawing
    public void OnRoughnessClicked()
    {
        _formLauncher.ShowRoughness();
    }

    public void OnUnspecifiedRoughnessClicked()
    {
        var form = new FormUnspecifiedRoughness();
        form.ShowDialog();
    }
}