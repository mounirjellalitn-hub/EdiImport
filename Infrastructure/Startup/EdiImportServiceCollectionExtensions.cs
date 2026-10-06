using EDIImportSOR.Core.Interfaces;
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

        services.AddSingleton<SftpConnectionInfoProvider>();
        services.AddSingleton<ISftpTransferService, SftpTransferService>();
        services.AddSingleton<ISftpFileOperations, SftpFileOperations>();
        services.AddSingleton<IFileArchiveService, FileArchiveService>();
        services.AddSingleton<ITextEncodingService, TextEncodingService>();
        services.AddSingleton<IXmlPathsProvider, XmlPathsProvider>();
        services.AddSingleton<IXmlDocumentBuilder, XmlDocumentBuilder>();
        services.AddSingleton<IXmlStreamValidator, XmlStreamValidator>();

        services.AddSingleton<IBusinessCalendarService, BusinessCalendarService>();
        services.AddScoped<IXmlImportDocumentFactory, XmlImportDocumentFactory>();
        services.AddSingleton<IXmlImportValidationService, XmlImportValidationService>();
        services.AddSingleton<IXmlImportFileArchivingService, XmlImportFileArchivingService>();
        services.AddSingleton<IXmlExportDocumentFactory, XmlExportDocumentFactory>();
        services.AddSingleton<IXmlExportFileService, XmlExportFileService>();
        services.AddSingleton<ISftpSessionFactory, SftpSessionFactory>();
        services.AddScoped<EdiImportFileService>();
        services.AddScoped<IEdiEnvoiDossiersOrchestrator, EdiEnvoiDossiersOrchestrator>();
        services.AddScoped<EdiSalarieXmlMapper>();
        services.AddScoped<EdiFinancialImportService>();
        services.AddScoped<EdiAfImportService>();
        services.AddScoped<EdiDrImportService>();
        services.AddScoped<EdiAtpImportService>();
        services.AddScoped<IEdiRecupUidService, EdiRecupUidService>();
        services.AddScoped<EdiExportQueryService>();
        services.AddScoped<EdiExportFileService>();
        services.AddScoped<IEdiExportOrchestrator, EdiExportOrchestrator>();
        services.AddScoped<IEdiImportService, EdiImportService>();

        services.AddDbContext<ImportEdiContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("dbImportEDI")));
        services.AddDbContext<ContextSorBackOffice>(options =>
            options.UseSqlServer(configuration.GetConnectionString("dbSorAkto")));
        services.AddDbContext<ReferentielContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("dbReferentiel")));

        return services;
    }
}
