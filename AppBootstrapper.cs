using CADShark.CADSync.Application.Attributes;
using CADShark.CADSync.Application.Cad;
using CADShark.CADSync.Application.DocumentProperties;
using CADShark.CADSync.Application.StructureTree;
using CADShark.CADSync.Application.Templates;
using CADShark.CADSync.Application.UI;
using CADShark.CADSync.Domain;
using CADShark.CADSync.Domain.Interfaces;
using CADShark.CADSync.Infrastructure;
using CADShark.CADSync.Stamp;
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
        services.AddSingleton<SolidWorksApplication>(_ => new SolidWorksApplication(swApp));
        services.AddSingleton<ISolidWorksApp>(provider => provider.GetRequiredService<SolidWorksApplication>());
        services.AddSingleton<ISolidWorksDocumentContext>(provider => provider.GetRequiredService<SolidWorksApplication>());
        services.AddSingleton<IStructureTreeProvider>(provider => provider.GetRequiredService<SolidWorksApplication>());
        services.AddSingleton<INodePropertyWriter>(provider => provider.GetRequiredService<SolidWorksApplication>());
        services.AddSingleton<IPreviewImageProvider>(provider => provider.GetRequiredService<SolidWorksApplication>());
        services.AddSingleton<ICadPropertyAccessor>(provider => provider.GetRequiredService<SolidWorksApplication>());
        services.AddSingleton<ICadDocumentContext>(provider => provider.GetRequiredService<SolidWorksApplication>());
        services.AddSingleton<ICadDocumentEditor>(provider => provider.GetRequiredService<SolidWorksApplication>());
        services.AddSingleton<ICadMassPropertyReader>(provider => provider.GetRequiredService<SolidWorksApplication>());
        services.AddSingleton<ICadDrawingReferenceReader>(provider => provider.GetRequiredService<SolidWorksApplication>());
        services.AddSingleton<ICadDrawingSheetService>(provider => provider.GetRequiredService<SolidWorksApplication>());

        services.AddSingleton<IFormFactory, FormFactory>();
        services.AddSingleton<ISetParamFormFactory, SetParamFormFactory>();
        services.AddSingleton<ILinkToMaterialFormFactory, LinkToMaterialFormFactory>();
        services.AddSingleton<FormLauncher>();

        // Business
        services.AddTransient<IFormatTemplate, FormatTemplate>();
        services.AddSingleton<IStampConfigService, FileStampConfigService>();
        services.AddSingleton<IPropertyNameResolver, PropertyNameResolver>();
        services.AddTransient<IAttributeStore, JsonAttributeStore>();
        services.AddTransient<IActiveConfigurationService, ActiveConfigurationService>();
        services.AddTransient<IStructureTreePublisher, OpenManageStructureTreePublisher>();
        services.AddTransient<DocPropService>();
        services.AddTransient<DocPropDrawingService>();

        // Application
        services.AddTransient<CreateDwgTemplateService>();
        services.AddTransient<DocPropForm>();
        services.AddTransient<FormRoughness>();
        services.AddTransient<FormSheetParam>();
        services.AddTransient<FormUnspecifiedRoughness>();
        services.AddTransient<StructureTreeForm>();

        return services.BuildServiceProvider();
    }
}
