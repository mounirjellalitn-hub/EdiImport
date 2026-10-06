
using EDIImportSOR.Infrastructure;
using EDIImportSOR.Infrastructure.Startup;
using EDIImportSOR.Core.Interfaces;
using Hangfire;
using Hangfire.SqlServer;
using System;

var builder = WebApplication.CreateBuilder(args);

var kvResult = builder.AddOrgKeyVault();

if (builder.Environment.IsDevelopment())
{
    builder.Configuration
        .AddJsonFile("appsettings.local.json", optional: true, reloadOnChange: true);
}

builder.Services.AddEdiImportServices(builder.Configuration);

var environment = Environment.GetEnvironmentVariable("NETCORE_ENVIRONMENT") ?? "Development";
builder.Configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.{environment}.local.json", optional: true, reloadOnChange: true) // Fichier local ignoré par Git
    .AddEnvironmentVariables()
    .Build();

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
