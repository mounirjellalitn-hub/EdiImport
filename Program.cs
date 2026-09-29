
using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Infrastructure.Consumers;
using EDIImportSOR.Infrastructure.Persistence;
using EDIImportSOR.Infrastructure;
using EDIImportSOR.Infrastructure.Services;
using EDIImportSOR.Model.Contexts.EdiImport;
using EDIImportSOR.Model.Contexts.Referentiel;
using EDIImportSOR.Model.Contexts.SorAkto;
using EDIImportSOR.Service;
using EDIImportSOR.Services;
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
builder.Services.AddSingleton<ISftpConnectionInfoProvider, SftpConnectionInfoProvider>();
builder.Services.AddSingleton<ISftpTransferService, SftpTransferService>();
builder.Services.AddSingleton<ISftpClientOperations, SftpClientOperations>();
builder.Services.AddSingleton<IFileArchiveService, FileArchiveService>();
builder.Services.AddSingleton<ITextEncodingService, TextEncodingService>();
builder.Services.AddSingleton<IXmlPathsProvider, XmlPathsProvider>();
builder.Services.AddSingleton<IXmlDocumentBuilder, XmlDocumentBuilder>();
builder.Services.AddSingleton<IXmlStreamValidator, XmlStreamValidator>();

builder.Services.AddSingleton<IUtilsService, UtilsService>();
builder.Services.AddSingleton<IXmlImportService, XmlImportService>();
builder.Services.AddSingleton<IXmlExportService, XmlExportService>();
builder.Services.AddSingleton<ISftpClientFactory, SftpClientFactory>();
builder.Services.AddTransient<IEDIImportEnvoiDossiersService, EDIImportEnvoiDossiersService>();
builder.Services.AddTransient<IEDIImportRecupUidService, EDIImportRecupUidService>();
builder.Services.AddTransient<IEDIExportSignatureService, EDIExportSignatureService>();
builder.Services.AddTransient<IEDIImportService, EDIImportService>();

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
var hourImport = builder.Configuration.GetValue<int>("Schedule:HourImport") ;
var minuteImport = builder.Configuration.GetValue<int>("Schedule:MinuteImport");
var hourExport = builder.Configuration.GetValue<int>("Schedule:HourExport") ;
var minuteExport = builder.Configuration.GetValue<int>("Schedule:MinuteExport");
RecurringJob.AddOrUpdate<IEDIImportService>("EDI Import Dossiers", job => job.RunFirstThenScheduleSecond(), Cron.Daily(hourImport, minuteImport), options);
RecurringJob.AddOrUpdate<IEDIImportRecupUidService>("EDI Retour Log manuel", job => job.RecuperationResultatsEnvoiDR(true), Cron.Never(), options);
RecurringJob.AddOrUpdate<IEDIExportSignatureService>("EDI Export Signature", job => job.ExportEDIFichiers(), Cron.Daily(hourExport, minuteExport), options);

app.MapGet("/", () => "Service Hangfire démarré. Dashboard: /hangfire");
var url = builder.Configuration.GetValue<string>("applicationUrl") ?? "http://localhost:5000";
await app.RunAsync(url);
