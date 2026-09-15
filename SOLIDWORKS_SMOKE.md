# CADSync SolidWorks smoke test

Build `SolidWorksSmoke` and copy the contents of `bin\SolidWorksSmoke` to a machine with the compatible SOLIDWORKS version installed. Register `CADShark.CADSync.AddIn.dll` using the normal .NET Framework COM registration procedure for that machine.

1. Confirm `SOFTWARE\SolidWorks\AddIns\{A871CC45-C50B-4B34-9E21-560500CDB963}` exists.
2. Start SOLIDWORKS and open Tools > Add-Ins.
3. Enable CADSync.
4. Confirm the load succeeds and the tabs `Менеджер складання`, `Менеджер деталі`, and `Оформлення` appear for the corresponding document types.
5. Do not press command buttons; callbacks are intentionally no-op in smoke mode.
6. Disable the AddIn and inspect `%LOCALAPPDATA%\CADShark\CADSync\Logs\CadSyncAddIn-smoke.log`.

Expected markers include `ConnectToSW entered`, `SetAddinCallbackInfo success`, `GetCommandManager success`, `CommandManagerBuilder.Build start`, `CreateTab`, `CreateGroup`, `Activate`, `CommandManagerBuilder.Build completed`, and `DisconnectFromSW success`.

This artifact validates host loading and CommandManager registration only. It does not validate CADSync application, UI, PDM, or OpenManage behavior.
