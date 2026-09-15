using CADShark.CADSync.Application.Attributes;
using CADShark.CADSync.Application.Cad;
using CADShark.CADSync.Application.Configuration;
using CADShark.CADSync.Application.DocumentProperties;
using CADShark.CADSync.Application.Diagnostics;
using CADShark.CADSync.Application.StructureTree;
using CADShark.CADSync.Application.Templates;
using CADShark.CADSync.Domain;
using CADShark.CADSync.Domain.Interfaces;
using CADShark.CADSync.Infrastructure;
using CADShark.CADSync.Infrastructure.Cad;
using CADShark.CADSync.Infrastructure.OpenManage;
using CADShark.CADSync.Stamp;
using CADShark.CADSync.UI;
using Microsoft.Extensions.DependencyInjection;
using SolidWorks.Interop.sldworks;
using System;
using System.IO;

namespace CADShark.CADSync;

public static class AppBootstrapper
{
    public static ServiceProvider Build(SldWorks swApp)
    {
        var services = new ServiceCollection();

        // Deployment-specific filesystem locations belong to the composition root.
        // These values preserve the current installation layout while consumers depend
        // only on CadSyncStorageOptions rather than hard-coded absolute paths.
        var addInDirectory = Path.GetDirectoryName(typeof(AppBootstrapper).Assembly.Location);
        if (string.IsNullOrWhiteSpace(addInDirectory))
            throw new InvalidOperationException("Unable to resolve the CADSync AddIn deployment directory.");

        var stampConfigPath = Path.Combine(addInDirectory, "config", "stamp.json");
        services.AddSingleton(new CadSyncStorageOptions(
            @"D:\OpenManage\items.json",
            stampConfigPath));
        services.AddSingleton(new DrawingTemplateOptions(
            @"D:\OpenManage\Шаблони",
            @"D:\OpenManage\Основні написи"));

        // Legacy SOLIDWORKS compatibility facade. Keep existing consumers on this
        // registration while the CAD application ports move to focused adapters.
        services.AddSingleton<SolidWorksApplication>(provider => new SolidWorksApplication(
            swApp,
            provider.GetRequiredService<DrawingTemplateOptions>()));
        services.AddSingleton<ICadDrawingTemplateService>(provider => provider.GetRequiredService<SolidWorksApplication>());
        services.AddSingleton<SolidWorksCadStructureReader>(provider => new SolidWorksCadStructureReader(swApp,
            provider.GetRequiredService<SolidWorksCadDocumentRegistry>()));
        services.AddSingleton<ICadStructureReader>(provider => provider.GetRequiredService<SolidWorksCadStructureReader>());
        services.AddSingleton<ICadStructureTreeProvider, CadStructureTreeProvider>();
        services.AddSingleton<ICadStructurePropertyService, CadStructurePropertyService>();
        services.AddSingleton<ICadLifecycleDiagnostics, DebugCadLifecycleDiagnostics>();
        services.AddSingleton<ICadSyncDiagnostics, CadSyncFileDiagnostics>();
        services.AddSingleton<IPreviewImageProvider>(provider => provider.GetRequiredService<SolidWorksApplication>());

        // Focused CAD adapters. All live-document ports share one registry so a
        // handle created by one adapter can be resolved by every other adapter.
        services.AddSingleton<SolidWorksCadDocumentRegistry>();
        services.AddSingleton<SolidWorksCadDocumentContext>(provider => new SolidWorksCadDocumentContext(
            swApp,
            provider.GetRequiredService<SolidWorksCadDocumentRegistry>()));
        services.AddSingleton<SolidWorksCadDocumentEditor>(provider => new SolidWorksCadDocumentEditor(
            provider.GetRequiredService<SolidWorksCadDocumentRegistry>()));
        services.AddSingleton<SolidWorksCadDocumentLifecycleService>(provider => new SolidWorksCadDocumentLifecycleService(
            provider.GetRequiredService<SolidWorksCadDocumentRegistry>(),
            provider.GetRequiredService<ICadLifecycleDiagnostics>()));
        services.AddSingleton<SolidWorksCadPropertyAccessor>(provider => new SolidWorksCadPropertyAccessor(
            provider.GetRequiredService<SolidWorksCadDocumentRegistry>()));
        services.AddSingleton<SolidWorksCadMassPropertyReader>(provider => new SolidWorksCadMassPropertyReader(
            provider.GetRequiredService<SolidWorksCadDocumentRegistry>()));
        services.AddSingleton<SolidWorksCadDrawingService>(provider => new SolidWorksCadDrawingService(
            provider.GetRequiredService<SolidWorksCadDocumentRegistry>()));
        services.AddSingleton<SolidWorksCadConfigurationService>(provider => new SolidWorksCadConfigurationService(
            provider.GetRequiredService<SolidWorksCadDocumentRegistry>()));

        services.AddSingleton<ICadDocumentContext>(provider => provider.GetRequiredService<SolidWorksCadDocumentContext>());
        services.AddSingleton<ICadDocumentEditor>(provider => provider.GetRequiredService<SolidWorksCadDocumentEditor>());
        services.AddSingleton<ICadDocumentLifecycleService>(provider => provider.GetRequiredService<SolidWorksCadDocumentLifecycleService>());
        services.AddSingleton<ICadPropertyAccessor>(provider => provider.GetRequiredService<SolidWorksCadPropertyAccessor>());
        services.AddSingleton<ICadMassPropertyReader>(provider => provider.GetRequiredService<SolidWorksCadMassPropertyReader>());
        services.AddSingleton<ICadDrawingReferenceReader>(provider => provider.GetRequiredService<SolidWorksCadDrawingService>());
        services.AddSingleton<ICadDrawingSheetService>(provider => provider.GetRequiredService<SolidWorksCadDrawingService>());
        services.AddSingleton<ICadConfigurationService>(provider => provider.GetRequiredService<SolidWorksCadConfigurationService>());

        // OpenManage publication is fail-closed until the supported OpenManage.Client
        // transport (including file streaming) is wired. Legacy AddObjects/OpenVaultApi
        // is intentionally not registered or restored.
        services.AddSingleton<IStructurePublicationTransport, UnavailableStructurePublicationTransport>();

        services.AddSingleton<FormFactory>();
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
        services.AddSingleton<IMaterialService, SolidWorksMaterialService>();
        services.AddSingleton<IMassOptionsFormatter, MassOptionsFormatter>();
        services.AddSingleton<IMassDefaultSelector, MassDefaultSelector>();
        services.AddSingleton<IMassUnitAvailabilityPolicy, MassUnitAvailabilityPolicy>();
        services.AddTransient<DocPropDrawingService>();

        // Application
        services.AddTransient<CreateDwgTemplateService>();
        services.AddTransient<DocPropForm>();
        services.AddTransient<FormRoughness>();
        services.AddTransient<FormSheetParam>();
        services.AddTransient<FormUnspecifiedRoughness>();
        services.AddTransient<StructureTreeForm>();

        var provider = services.BuildServiceProvider();
        provider.GetRequiredService<ICadSyncDiagnostics>().Info(
            "StampConfig.Path",
            $"StampConfig.Path={stampConfigPath}; StampConfig.Exists={File.Exists(stampConfigPath)}");
        return provider;
    }
}
