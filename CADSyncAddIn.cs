using CADShark.CADSync.Runtime;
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

    private readonly IAddInRuntimeFactory _runtimeFactory;
    private readonly IAddInHostFactory _hostFactory;

    private SldWorks _swApp;
    private int _cookie;
    private IAddInRuntime _runtime;

    public CadSyncAddIn()
        : this(new AddInRuntimeFactory(), new SldWorksAddInHostFactory())
    {
    }

    internal CadSyncAddIn(IAddInRuntimeFactory runtimeFactory, IAddInHostFactory hostFactory)
    {
        _runtimeFactory = runtimeFactory ?? throw new ArgumentNullException(nameof(runtimeFactory));
        _hostFactory = hostFactory ?? throw new ArgumentNullException(nameof(hostFactory));
    }

    public bool ConnectToSW(object thisSw, int cookie)
    {
        IAddInRuntime candidate = null;

        try
        {
            if (_runtime != null)
            {
                TryNotifyUser(_swApp, "Add-in is already connected.");
                return false;
            }

            _swApp = _hostFactory.Create(thisSw, this, cookie);
            _cookie = cookie;

            candidate = _runtimeFactory.Create(_swApp, _cookie);
            candidate.Start();

            _runtime = candidate;
            return true;
        }
        catch (Exception ex)
        {
            Exception cleanupException = null;
            try
            {
                candidate?.Dispose();
            }
            catch (Exception cleanupEx)
            {
                cleanupException = cleanupEx;
            }

            var appForNotification = _swApp;
            candidate = null;
            _runtime = null;
            _swApp = null;
            _cookie = 0;

            TryNotifyUser(appForNotification, BuildLoadFailedMessage(ex, cleanupException));
            return false;
        }
    }

    private static string BuildLoadFailedMessage(Exception original, Exception cleanup)
    {
        if (cleanup == null)
            return "Add-in failed to load:\n" + original.Message;

        return "Add-in failed to load:\n"
            + original.Message
            + "\n\nCleanup also failed:\n"
            + cleanup.Message;
    }

    public bool DisconnectFromSW()
    {
        var runtime = _runtime;
        _runtime = null;

        if (runtime != null)
        {
            try
            {
                runtime.Dispose();
            }
            catch (Exception ex)
            {
                var appForNotification = _swApp;
                _swApp = null;
                _cookie = 0;

                TryNotifyUser(appForNotification, "Add-in failed to unload:\n" + ex.Message);
                return false;
            }
        }

        _swApp = null;
        _cookie = 0;
        return true;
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

    public void OnStructureTreeClicked()
    {
        ExecuteCommand(AddInCommand.StructureTree);
    }

    public void OnDocumentCardClicked()
    {
        ExecuteCommand(AddInCommand.DocumentCard);
    }

    public void OnFormatClicked()
    {
        ExecuteCommand(AddInCommand.Format);
    }

    public void OnRoughnessClicked()
    {
        ExecuteCommand(AddInCommand.Roughness);
    }

    public void OnUnspecifiedRoughnessClicked()
    {
        ExecuteCommand(AddInCommand.UnspecifiedRoughness);
    }

    private void ExecuteCommand(AddInCommand command)
    {
        try
        {
            if (_runtime == null)
                throw new InvalidOperationException("Add-in runtime is not initialized.");

            _runtime.Execute(command);
        }
        catch (Exception ex)
        {
            TryNotifyUser(_swApp, "CADSync command failed:\n" + ex.Message);
        }
    }

    private static void TryNotifyUser(SldWorks app, string message)
    {
        try
        {
            app?.SendMsgToUser(message);
        }
        catch
        {
        }
    }
}
