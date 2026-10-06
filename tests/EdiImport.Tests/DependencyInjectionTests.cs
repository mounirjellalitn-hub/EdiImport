using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Models;
using EDIImportSOR.Infrastructure.Services;
using EDIImportSOR.Infrastructure.Startup;
using EDIImportSOR.Model.Contexts.EdiImport;
using Hangfire;
using Hangfire.MemoryStorage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EdiImport.Tests;

public sealed class DependencyInjectionTests
{
    [Fact]
    public void Application_services_resolve_in_scopes_without_external_services()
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
            .Build();
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddEdiImportServices(configuration);
        services.AddHangfire(options => options.UseMemoryStorage());

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true
        });

        using var firstScope = provider.CreateScope();
        Assert.NotNull(firstScope.ServiceProvider.GetRequiredService<IEdiEnvoiDossiersOrchestrator>());
        Assert.NotNull(firstScope.ServiceProvider.GetRequiredService<EdiSalarieXmlMapper>());
        Assert.NotNull(firstScope.ServiceProvider.GetRequiredService<EdiFinancialImportService>());
        Assert.NotNull(firstScope.ServiceProvider.GetRequiredService<IEdiExportOrchestrator>());
        Assert.NotNull(firstScope.ServiceProvider.GetRequiredService<IEdiImportService>());
        Assert.NotNull(firstScope.ServiceProvider.GetRequiredService<IEdiRecupUidService>());
        var firstContext = firstScope.ServiceProvider.GetRequiredService<ImportEdiContext>();

        using var secondScope = provider.CreateScope();
        var secondContext = secondScope.ServiceProvider.GetRequiredService<ImportEdiContext>();

        Assert.NotSame(firstContext, secondContext);
    }
}
