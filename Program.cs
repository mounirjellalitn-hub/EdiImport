
using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Infrastructure.Consumers;
using EDIImportSOR.Infrastructure.Persistence;
using EDIImportSOR.Infrastructure;
using EDIImportSOR.Infrastructure.Services;
using EDIImportSOR.Model.Contexts.EdiImport;
using EDIImportSOR.Model.Contexts.Referentiel;
using EDIImportSOR.Model.Contexts.SorAkto;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.EntityFrameworkCore;
using System;

var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddSingleton<ILogService, LogService>();
builder.Services.AddHttpClient<IMessageApiClient, MessageApiClient>();
builder.Services.AddScoped<IMessageApiCallLogger, EfMessageApiCallLogger>();

// Infrastructure adapters used by the XML/SFTP application services below.
// These are stateless wrappers around configuration and the Renci.SshNet /
// System.Xml APIs, so they are safe to register as singletons alongside the
// legacy services that consume them.
builder.Services.AddSingleton<SftpConnectionInfoProvider>();
builder.Services.AddSingleton<ISftpTransferService, SftpTransferService>();
builder.Services.AddSingleton<ISftpFileOperations, SftpFileOperations>();
builder.Services.AddSingleton<IFileArchiveService, FileArchiveService>();
builder.Services.AddSingleton<ITextEncodingService, TextEncodingService>();
builder.Services.AddSingleton<IXmlPathsProvider, XmlPathsProvider>();
builder.Services.AddSingleton<IXmlDocumentBuilder, XmlDocumentBuilder>();
builder.Services.AddSingleton<IXmlStreamValidator, XmlStreamValidator>();

builder.Services.AddSingleton<IBusinessCalendarService, BusinessCalendarService>();
builder.Services.AddSingleton<IXmlImportDocumentFactory, XmlImportDocumentFactory>();
builder.Services.AddSingleton<IXmlImportValidationService, XmlImportValidationService>();
builder.Services.AddSingleton<IXmlImportFileArchivingService, XmlImportFileArchivingService>();
builder.Services.AddSingleton<IXmlExportDocumentFactory, XmlExportDocumentFactory>();
builder.Services.AddSingleton<IXmlExportFileService, XmlExportFileService>();
builder.Services.AddSingleton<ISftpSessionFactory, SftpSessionFactory>();
builder.Services.AddTransient<IEdiEnvoiDossiersOrchestrator, EdiEnvoiDossiersOrchestrator>();
builder.Services.AddTransient<IEdiRecupUidService, EdiRecupUidService>();
builder.Services.AddTransient<IEdiExportOrchestrator, EdiExportOrchestrator>();
builder.Services.AddTransient<IEdiImportService, EdiImportService>();

var environment = Environment.GetEnvironmentVariable("NETCORE_ENVIRONMENT") ?? "Development";
builder.Configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.{environment}.local.json", optional: true, reloadOnChange: true) // Fichier local ignoré par Git
    .AddEnvironmentVariables()
    .Build();

// Register DbContexts
builder.Services.AddDbContext<ImportEdiContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("dbImportEDI")));
builder.Services.AddDbContext<ContextSorBackOffice>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("dbSorAkto")));
builder.Services.AddDbContext<ReferentielContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("dbReferentiel")));

// Hangfire configuration (uses a dedicated connection string "Hangfire" below)
builder.Services.AddHangfire(configuration => configuration
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(builder.Configuration.GetConnectionString("dbImportEDI"), new SqlServerStorageOptions
    {
        CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
        SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
        QueuePollInterval = TimeSpan.FromSeconds(15),
        UseRecommendedIsolationLevel = true,
        DisableGlobalLocks = true
    }));

builder.Services.AddHangfireServer();
var app = builder.Build();

app.UseRouting();
app.UseHangfireDashboard("/hangfire");


var options = new RecurringJobOptions
{
    TimeZone = TimeZoneInfo.Local
};
var hourImport = builder.Configuration.GetValue<int>("Schedule:HourImport");
var minuteImport = builder.Configuration.GetValue<int>("Schedule:MinuteImport");
var hourExport = builder.Configuration.GetValue<int>("Schedule:HourExport");
var minuteExport = builder.Configuration.GetValue<int>("Schedule:MinuteExport");
RecurringJob.AddOrUpdate<IEdiImportService>("EDI Import Dossiers", job => job.RunFirstThenScheduleSecond(), Cron.Daily(hourImport, minuteImport), options);
RecurringJob.AddOrUpdate<IEdiRecupUidService>("EDI Retour Log manuel", job => job.RecuperationResultatsEnvoiDR(true), Cron.Never(), options);
RecurringJob.AddOrUpdate<IEdiExportOrchestrator>("EDI Export Signature", job => job.ExportEDIFichiers(), Cron.Daily(hourExport, minuteExport), options);

app.MapGet("/", () => "Service Hangfire démarré. Dashboard: /hangfire");
var url = builder.Configuration.GetValue<string>("applicationUrl") ?? "http://localhost:5000";
await app.RunAsync(url);

