using CADShark.CADSync.Application.UI;
using Microsoft.Extensions.DependencyInjection;
using SolidWorks.Interop.sldworks;

namespace CADShark.CADSync.Runtime;

internal class AddInRuntimeFactory : IAddInRuntimeFactory
{
    public IAddInRuntime Create(SldWorks app, int cookie)
    {
        ServiceProvider provider = null;

        try
        {
            provider = AppBootstrapper.Build(app);
            var launcher = provider.GetRequiredService<FormLauncher>();
            var commandManager = app.GetCommandManager(cookie);

            var lifecycle = new CommandLifecycle(
                new CommandRegistrar(new CommandManagerBuilder(app, cookie)),
                new CommandGroupRemover(commandManager));

            var dispatcher = new FormLauncherDispatcher(launcher);

            var eventLifecycle = new SolidWorksEventLifecycle(
                new SolidWorksApplicationEventSubscriber(
                    new SolidWorksApplicationDocumentAccess(app),
                    new SolidWorksApplicationEventBindings(app)),
                new SolidWorksDocumentSubscriptionProvider(),
                signalSink: null);

            return new AddInRuntime(provider, lifecycle, eventLifecycle, dispatcher);
        }
        catch
        {
            try
            {
                provider?.Dispose();
            }
            catch
            {
                // Best-effort provider cleanup; the original factory failure remains primary.
            }
            throw;
        }
    }
}
