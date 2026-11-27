using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Infrastructure;
using EDIImportSOR.Infrastructure.Startup;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

// Permet l'exécution comme Service Windows en production
builder.Services.AddWindowsService();

// Chargement de la configuration avant la lecture des chaînes de connexion et secrets
var environment = builder.Environment.EnvironmentName;
var basePath = AppContext.BaseDirectory;

builder.Configuration
    .SetBasePath(basePath)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile("appsettings.local.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.{environment}.local.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

// Chargement des secrets Azure Key Vault selon l'environnement et le certificat
var kvResult = builder.AddOrgKeyVault();

// Enregistrement des services métier de l'application
builder.Services.AddEdiImportServices(builder.Configuration);

// Configuration Hangfire avec stockage SQL Server
var connectionString = builder.Configuration.GetConnectionString("dbImportEDI")
    ?? throw new InvalidOperationException("La chaîne de connexion 'ConnectionStrings:dbImportEDI' est introuvable ou vide.");

builder.Services.AddHangfire(configuration => configuration
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(connectionString, new SqlServerStorageOptions
    {
        CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
        SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
        QueuePollInterval = TimeSpan.FromSeconds(15),
        UseRecommendedIsolationLevel = true,
        DisableGlobalLocks = true
    }));

builder.Services.AddHangfireServer();

using var host = builder.Build();

if (args.Contains("--retour-log", StringComparer.OrdinalIgnoreCase))
{
    var client = host.Services.GetRequiredService<IBackgroundJobClient>();
    var jobId = client.Enqueue<IEdiRecupUidService>(job => job.RecuperationResultatsEnvoiDR(true));
    Console.WriteLine($"Job 'EDI Retour Log manuel' mis en file d'attente (id {jobId}).");
    return;
}
if (args.Contains("--import-edi", StringComparer.OrdinalIgnoreCase))
{
    var client = host.Services.GetRequiredService<IBackgroundJobClient>();
    var jobId = client.Enqueue<IEdiImportService>(job => job.RunFirstThenScheduleSecond());
    Console.WriteLine($"Job 'EDI import lancement manuel (id {jobId}).");
    return;
}
if (args.Contains("--analyse", StringComparer.OrdinalIgnoreCase))
{
    var client = host.Services.GetRequiredService<IBackgroundJobClient>();
    var jobId = client.Enqueue<IEdiSuiviDossiersService>(job => job.AnalyserDossiersRestants());
    Console.WriteLine($"Job 'EDI Analyse dossiers restants' mis en file d'attente (id {jobId}).");
    return;
}
// Enregistrement des jobs récurrents via IRecurringJobManager (une fois le host construit)
var recurringJobManager = host.Services.GetRequiredService<IRecurringJobManager>();

var options = new RecurringJobOptions
{
    TimeZone = TimeZoneInfo.Local
};

var hourImport = builder.Configuration.GetValue<int>("Schedule:HourImport");
var minuteImport = builder.Configuration.GetValue<int>("Schedule:MinuteImport");
var hourExport = builder.Configuration.GetValue<int>("Schedule:HourExport");
var minuteExport = builder.Configuration.GetValue<int>("Schedule:MinuteExport");

recurringJobManager.AddOrUpdate<IEdiImportService>(
    "EDI Import Dossiers",
    job => job.RunFirstThenScheduleSecond(),
    Cron.Daily(hourImport, minuteImport),
    options);

recurringJobManager.AddOrUpdate<IEdiRecupUidService>(
    "EDI Retour Log manuel",
    job => job.RecuperationResultatsEnvoiDR(true),
    Cron.Never(),
    options);

recurringJobManager.AddOrUpdate<IEdiExportOrchestrator>(
    "EDI Export Signature",
    job => job.ExportEDIFichiers(),
    Cron.Daily(hourExport, minuteExport),
    options);
recurringJobManager.AddOrUpdate<IEdiSuiviDossiersService>(
    "EDI Analyse dossiers restants",
    job => job.AnalyserDossiersRestants(),
    Cron.Never(),
    options);


await host.RunAsync();