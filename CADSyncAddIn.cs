using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CADShark.CADSync.Application.Templates;
using CADShark.CADSync.Application.UI;
using CADShark.CADSync.UI;
using Microsoft.Extensions.DependencyInjection;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorks.Interop.swpublished;

namespace CADShark.CADSync;


[Guid("0AACA2DD-DE64-4AB6-885B-537276DB57E1")]
[ComVisible(true)]
[ProgId("CADSync")]
public class CadSyncAddIn : ISwAddin
{
    private const string Title = "CADSync";
    private const string Description = "Description";

    private SldWorks _swApp;
    private CommandManager _cmdMgr;
    private int _cmdGroupId, _cookie;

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

            var builder = new CommandManagerBuilder(_swApp, _cookie);

            builder.Build(CreateUi());

            return true;
        }
        catch (Exception ex)
        {
            _swApp.SendMsgToUser("Add-in failed to load:\n" + ex.Message);
            return false;
        }
    }

    public bool DisconnectFromSW()
    {
        _cmdMgr?.RemoveCommandGroup(_cmdGroupId);
        _cmdMgr = null;
        _swApp = null;

        GC.Collect();
        GC.WaitForPendingFinalizers();

        return true;
    }

    [ComRegisterFunction]
    private static void ComRegister(Type t)
    {
        var keyPath = $@"SOFTWARE\SolidWorks\AddIns\{t.GUID:b}";
        using var rk = Microsoft.Win32.Registry.LocalMachine.CreateSubKey(keyPath);
        if (rk != null)
        {
            rk.SetValue(null, 1);
            rk.SetValue("Title", Title);
            rk.SetValue("Description", Description);
        }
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
            Title = "Менеджер складання",
            DocumentTypes = { (int)swDocumentTypes_e.swDocASSEMBLY },

            Groups =
            {
                new CommandGroupDefinition
                {
                    Commands =
                    {
                        new CommandDefinition
                        {
                            Title = "Дерево структури",
                            Tooltip = "Дерево структури",
                            Callback = nameof(OnStructureTreeClicked),
                            TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                        }
                    }
                },
                new CommandGroupDefinition
                {
                    Commands =
                    {
                        new CommandDefinition
                        {
                            Title = "Карточка документа",
                            Tooltip = "Карточка документа",
                            Callback = nameof(OnDocumentCardClicked),
                            TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                        }
                    }
                }
            }
        },

        new CommandTabDefinition
        {
            Title = "Менеджер деталі",
            DocumentTypes = { (int)swDocumentTypes_e.swDocPART },

            Groups =
            {
                new CommandGroupDefinition
                {
                    Commands =
                    {
                        new CommandDefinition
                        {
                            Title = "Дерево структури",
                            Tooltip = "Дерево структури",
                            Callback = nameof(OnStructureTreeClicked),
                            TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                        }
                    }
                },
                new CommandGroupDefinition
                {
                    Commands =
                    {
                        new CommandDefinition
                        {
                            Title = "Карточка документа",
                            Tooltip = "Карточка документа",
                            Callback = nameof(OnDocumentCardClicked),
                            TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                        }
                    }
                }
            }
        },

        new CommandTabDefinition
        {
            Title = "Оформлення",
            DocumentTypes = { (int)swDocumentTypes_e.swDocDRAWING },

            Groups =
            {
                new CommandGroupDefinition
                {
                    Commands =
                    {
                        new CommandDefinition
                        {
                            Title = "Формат",
                            Tooltip = "Формат",
                            Callback = nameof(OnFormatClicked),
                            TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                        }
                    }
                },
                new CommandGroupDefinition
                {
                    Commands =
                    {
                        new CommandDefinition
                        {
                            Title = "Карточка документа",
                            Tooltip = "Карточка документа",
                            Callback = nameof(OnDocumentCardClicked),
                            TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                        }
                    }
                },
                new CommandGroupDefinition
                {
                    Commands =
                    {
                        new CommandDefinition
                        {
                            Title = "Шорсткість",
                            Tooltip = "Шорсткість",
                            Callback = nameof(OnRoughnessClicked),
                            TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                        }
                    }
                },
                new CommandGroupDefinition
                {
                    Commands =
                    {
                        new CommandDefinition
                        {
                            Title = "Шорсткість невказаних",
                            Tooltip = "Шорсткість невказаних",
                            Callback = nameof(OnUnspecifiedRoughnessClicked),
                            TextDisplay = swCommandTabButtonTextDisplay_e.swCommandTabButton_TextHorizontal
                        }
                    }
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
        //_formLauncher.ShowStructureTree();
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
        var provider = AppBootstrapper.Build(_swApp);
        var form = new FormSheetParam(
            provider.GetRequiredService<CreateDwgTemplateService>());
        form.ShowDialog();
    }

    //Drawing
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