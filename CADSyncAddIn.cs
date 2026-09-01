using CADShark.CADSync.Application.UI;
using Microsoft.Extensions.DependencyInjection;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swpublished;
using System;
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

            builder.Build(CommandUiDefinitionFactory.Create());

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

    // Callback methods
    public void OnStructureTreeClicked()
    {
        ExecuteCommand(() => _formLauncher.ShowStructureTree());
    }

    public void OnDocumentCardClicked()
    {
        ExecuteCommand(() => _formLauncher.ShowDocProp());
    }

    public void OnFormatClicked()
    {
        ExecuteCommand(() => _formLauncher.ShowSheetParam());
    }

    // Drawing
    public void OnRoughnessClicked()
    {
        ExecuteCommand(() => _formLauncher.ShowRoughness());
    }

    public void OnUnspecifiedRoughnessClicked()
    {
        ExecuteCommand(() => _formLauncher.ShowUnspecifiedRoughness());
    }

    private void ExecuteCommand(Action command)
    {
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
    }
}
