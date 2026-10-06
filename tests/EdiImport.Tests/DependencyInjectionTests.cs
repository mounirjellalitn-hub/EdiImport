using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Models;
using EDIImportSOR.Core.Xml;
using EDIImportSOR.Infrastructure.Configuration;
using EDIImportSOR.Infrastructure.Services;
using EDIImportSOR.Infrastructure.Startup;
using EDIImportSOR.Model.Contexts.EdiImport;
using Hangfire;
using Hangfire.MemoryStorage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Xml;

namespace EdiImport.Tests;

public sealed class DependencyInjectionTests
{
    [Fact]
    public void Application_services_resolve_in_scopes_without_external_services()
    {
        using var provider = CreateServiceProvider();

        using var firstScope = provider.CreateScope();
        var sftpService = firstScope.ServiceProvider.GetRequiredService<ISftpService>();
        Assert.IsType<SftpService>(sftpService);
        Assert.IsType<XmlImportDocumentFactory>(firstScope.ServiceProvider.GetRequiredService<IXmlImportDocumentFactory>());
        Assert.IsType<XmlImportValidationService>(firstScope.ServiceProvider.GetRequiredService<IXmlImportValidationService>());
        Assert.NotNull(firstScope.ServiceProvider.GetRequiredService<IEdiImportFileService>());
        Assert.NotNull(firstScope.ServiceProvider.GetRequiredService<IEdiEnvoiDossiersOrchestrator>());
        Assert.NotNull(firstScope.ServiceProvider.GetRequiredService<IEdiSalarieXmlMapper>());
        Assert.NotNull(firstScope.ServiceProvider.GetRequiredService<IEdiFinancialImportService>());
        Assert.NotNull(firstScope.ServiceProvider.GetRequiredService<IEdiAfImportService>());
        Assert.NotNull(firstScope.ServiceProvider.GetRequiredService<IEdiDrImportService>());
        Assert.NotNull(firstScope.ServiceProvider.GetRequiredService<IEdiAtpImportService>());
        Assert.NotNull(firstScope.ServiceProvider.GetRequiredService<IEdiExportOrchestrator>());
        Assert.NotNull(firstScope.ServiceProvider.GetRequiredService<IEdiExportQueryService>());
        Assert.NotNull(firstScope.ServiceProvider.GetRequiredService<IEdiExportFileService>());
        Assert.NotNull(firstScope.ServiceProvider.GetRequiredService<IEdiImportService>());
        Assert.NotNull(firstScope.ServiceProvider.GetRequiredService<IEdiRecupUidService>());
        var firstContext = firstScope.ServiceProvider.GetRequiredService<ImportEdiContext>();

        using var secondScope = provider.CreateScope();
        Assert.Same(sftpService, secondScope.ServiceProvider.GetRequiredService<ISftpService>());
        var secondContext = secondScope.ServiceProvider.GetRequiredService<ImportEdiContext>();

        Assert.NotSame(firstContext, secondContext);
    }

    [Fact]
    public void Af_processor_rejects_a_dossier_without_an_ett_reference_without_external_services()
    {
        using var provider = CreateServiceProvider();
        using var scope = provider.CreateScope();
        var processor = scope.ServiceProvider.GetRequiredService<IEdiAfImportService>();
        var document = new XmlDocument();
        document.LoadXml("<Dossier />");
        var sirenEmetteur = string.Empty;

        var result = processor.Process(
            document.DocumentElement!,
            null,
            string.Empty,
            FileTypeTag.DossierPlan.ToTagName(),
            string.Empty,
            "test.xml",
            string.Empty,
            ref sirenEmetteur);

        Assert.False(result);
    }

    [Fact]
    public void Export_file_service_skips_xml_when_destination_is_missing()
    {
        using var provider = CreateServiceProvider();
        using var scope = provider.CreateScope();
        var fileService = scope.ServiceProvider.GetRequiredService<IEdiExportFileService>();
        var context = scope.ServiceProvider.GetRequiredService<ImportEdiContext>();
        var exports = new List<EdiDossierExport> { new() };

        fileService.GenererExportXML(exports, null, "XML");

        Assert.Empty(context.ChangeTracker.Entries<EdiDossierExport>());
    }

    [Theory]
    [InlineData("CheminFichiersXMLImport", nameof(XmlPathsOptions.CheminFichiersXMLImport))]
    [InlineData("CheminFichiersXMLExport", nameof(XmlPathsOptions.CheminFichiersXMLExport))]
    [InlineData("CheminFichiersXMLCrees", nameof(XmlPathsOptions.CheminFichiersXMLCrees))]
    [InlineData("CheminFichiersZip", nameof(XmlPathsOptions.CheminFichiersZip))]
    [InlineData("CheminFichiersOfInactif", nameof(XmlPathsOptions.CheminFichiersOfInactif))]
    [InlineData("CheminFichiersXMLArchive", nameof(XmlPathsOptions.CheminFichiersXMLArchive))]
    [InlineData("CheminXSD", nameof(XmlPathsOptions.CheminXSD))]
    [InlineData("CheminXSD_Entrant", nameof(XmlPathsOptions.CheminXSDEntrant))]
    [InlineData("CheminFichiersExport", nameof(XmlPathsOptions.CheminFichiersExport))]
    [InlineData("CheminFichiersXMLExportSignature", nameof(XmlPathsOptions.CheminFichiersXMLExportSignature))]
    [InlineData("cheminRepRetourFTP", nameof(XmlPathsOptions.CheminRepRetourFTP))]
    [InlineData("FinChemin", nameof(XmlPathsOptions.FinChemin))]
    public void Xml_paths_options_bind_existing_configuration_keys(string key, string propertyName)
    {
        using var provider = CreateServiceProvider(new Dictionary<string, string?>
        {
            [$"CheminReseau:{key}"] = "configured-path"
        });

        var paths = provider.GetRequiredService<IOptions<XmlPathsOptions>>().Value;

        Assert.Equal("configured-path", typeof(XmlPathsOptions).GetProperty(propertyName)!.GetValue(paths));
    }

    [Fact]
    public void Xml_paths_options_default_to_empty_strings_when_section_is_missing()
    {
        using var provider = CreateServiceProvider();
        var paths = provider.GetRequiredService<IOptions<XmlPathsOptions>>().Value;

        Assert.All(typeof(XmlPathsOptions).GetProperties(),
            property => Assert.Equal(string.Empty, property.GetValue(paths)));
    }

    private static ServiceProvider CreateServiceProvider(Dictionary<string, string?>? pathsConfiguration = null)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:dbImportEDI"] = "Server=localhost;Database=EdiImportTests;TrustServerCertificate=True",
                ["ConnectionStrings:dbSorAkto"] = "Server=localhost;Database=SorTests;TrustServerCertificate=True",
                ["ConnectionStrings:dbReferentiel"] = "Server=localhost;Database=ReferentielTests;TrustServerCertificate=True",
                ["MessageAPIAccess:ApiMessageAbsoluteUri"] = "https://example.invalid/",
                ["MessageAPIAccess:ApiMessageTenantId"] = "00000000-0000-0000-0000-000000000000",
                ["MessageAPIAccess:ApiMessageClientId"] = "11111111-1111-1111-1111-111111111111",
                ["MessageAPIAccess:ApiMessageClientSecret"] = "test-only-placeholder-not-a-secret",
                ["MessageAPIAccess:ApiMessageScope"] = "api://test/.default"
            })
            .AddInMemoryCollection(pathsConfiguration ?? [])
            .Build();
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddEdiImportServices(configuration);
        services.AddHangfire(options => options.UseMemoryStorage());

        return services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true
        });
    }
}
