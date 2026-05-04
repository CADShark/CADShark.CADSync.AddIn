using CADShark.CADSync.Application.Templates;
using CADShark.CADSync.Application.UI;
using CADShark.CADSync.Domain;
using CADShark.CADSync.Domain.Interfaces;
using CADShark.CADSync.Infrastructure;
using CADShark.CADSync.UI;
using Microsoft.Extensions.DependencyInjection;
using SolidWorks.Interop.sldworks;

namespace CADShark.CADSync;

public static class AppBootstrapper
{
    public static ServiceProvider Build(SldWorks swApp)
    {
        var services = new ServiceCollection();

        // Infrastructure
        services.AddSingleton<ISolidWorksApp>(
            new SolidWorksApplication(swApp));

        services.AddSingleton<IFormFactory, FormFactory>();
        services.AddSingleton<FormLauncher>();

        // Business
        services.AddTransient<IFormatTemplate, FormatTemplate>();

        // Application
        services.AddTransient<CreateDwgTemplateService>();
        services.AddTransient<DocPropForm>();
        services.AddTransient<FormRoughness>();
        services.AddTransient<StructureTreeForm>();

        return services.BuildServiceProvider();
    }
}