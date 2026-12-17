using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Infrastructure.Configuration;
using EDIImportSOR.Infrastructure.Consumers;
using EDIImportSOR.Infrastructure.Persistence;
using EDIImportSOR.Infrastructure.Services;
using EDIImportSOR.Model.Contexts.EdiImport;
using EDIImportSOR.Model.Contexts.Referentiel;
using EDIImportSOR.Model.Contexts.SorAkto;
using Microsoft.EntityFrameworkCore;

namespace EDIImportSOR.Infrastructure.Startup;

public static class EdiImportServiceCollectionExtensions
{
    public static IServiceCollection AddEdiImportServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddLogging();
        services.AddSingleton<ILogService, LogService>();
        services.AddHttpClient<IMessageApiClient, MessageApiClient>();
        services.AddScoped<IMessageApiCallLogger, EfMessageApiCallLogger>();

        services.AddSingleton<ISftpService, SftpService>();
        services.AddSingleton<IFileArchiveService, FileArchiveService>();
        services.AddSingleton<ITextEncodingService, TextEncodingService>();
        services.AddOptions<XmlPathsOptions>()
            .Bind(configuration.GetSection(XmlPathsOptions.SectionName));
        services.AddSingleton<IXmlDocumentBuilder, XmlDocumentBuilder>();
        services.AddScoped<IXmlImportDocumentFactory, XmlImportDocumentFactory>();
        services.AddSingleton<IXmlImportValidationService, XmlImportValidationService>();
        services.AddSingleton<IXmlImportFileArchivingService, XmlImportFileArchivingService>();
        services.AddSingleton<IXmlExportDocumentFactory, XmlExportDocumentFactory>();
        services.AddSingleton<IXmlExportFileService, XmlExportFileService>();
        services.AddScoped<IEdiImportFileService, EdiImportFileService>();
        services.AddScoped<IEdiEnvoiDossiersOrchestrator, EdiEnvoiDossiersOrchestrator>();
        services.AddScoped<IEdiSalarieXmlMapper, EdiSalarieXmlMapper>();
        services.AddScoped<IEdiFinancialImportService, EdiFinancialImportService>();
        services.AddScoped<IEdiAfImportService, EdiAfImportService>();
        services.AddScoped<IEdiDrImportService, EdiDrImportService>();
        services.AddScoped<IEdiAtpImportService, EdiAtpImportService>();
        services.AddScoped<IEdiRecupUidService, EdiRecupUidService>();
        services.AddScoped<IEdiExportQueryService, EdiExportQueryService>();
        services.AddScoped<IEdiExportFileService, EdiExportFileService>();
        services.AddScoped<IEdiExportOrchestrator, EdiExportOrchestrator>();
        services.AddScoped<IEdiImportService, EdiImportService>();
        services.AddScoped<ICalendarService, CalendarService>();
        services.AddScoped<IEdiSuiviDossiersService, EdiSuiviDossiersService>();
        services.AddScoped<ILogEdiImportFichierRepository, EfLogEdiImportFichierRepository>();
        services.AddScoped<IImportDashboardRepository, EfImportDashboardRepository>();
        services.AddScoped<IEdiDossierRepository, EfEdiDossierRepository>();
        services.AddScoped<IEdiDossierExportRepository, EfEdiDossierExportRepository>();
        services.AddScoped<ICheminSftpRepository, EfCheminSftpRepository>();
        services.AddScoped<ICheminSftpExportRepository, EfCheminSftpExportRepository>();

        services.AddDbContext<ImportEdiContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("dbImportEDI")));
        services.AddDbContext<ContextSorBackOffice>(options =>
            options.UseSqlServer(configuration.GetConnectionString("dbSorAkto")));
        services.AddDbContext<ReferentielContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("dbReferentiel")));

        return services;
    }
}
