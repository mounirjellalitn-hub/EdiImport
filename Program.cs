using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Infrastructure;
using EDIImportSOR.Infrastructure.Startup;
using Hangfire;
using Hangfire.Dashboard;
using Hangfire.SqlServer;

var builder = WebApplication.CreateBuilder(args);

// Optionnel : uniquement si vous hébergez en Service Windows (Kestrel). Inutile sous IIS.
builder.Host.UseWindowsService();

var environment = builder.Environment.EnvironmentName;
var basePath = AppContext.BaseDirectory;

builder.Configuration
    .SetBasePath(basePath)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile("appsettings.local.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.{environment}.local.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

var kvResult = builder.AddOrgKeyVault();

// Les chemins CheminReseau sont configurés relativement à un seul répertoire racine.
// On les résout ici pour que les services qui lisent directement IConfiguration
// et ceux utilisant XmlPathsOptions obtiennent tous des chemins absolus.
var cheminPrincipal = builder.Configuration["CheminReseau:CheminPrincipal"];
if (string.IsNullOrWhiteSpace(cheminPrincipal))
{
    throw new InvalidOperationException("CheminReseau:CheminPrincipal est obligatoire.");
}

var cheminsRelatifs = new[]
{
    "CheminFichiersXMLExport",
    "CheminFichiersXMLExportSignature",
    "CheminFichiersXMLImport",
    "CheminFichiersXMLArchive",
    "CheminFichiersZip",
    "CheminFichiersExport",
    "CheminLog"
};

foreach (var nomChemin in cheminsRelatifs)
{
    var cle = $"CheminReseau:{nomChemin}";
    var chemin = builder.Configuration[cle];
    if (!string.IsNullOrWhiteSpace(chemin) && !Path.IsPathRooted(chemin))
    {
        builder.Configuration[cle] = Path.GetFullPath(Path.Combine(cheminPrincipal, chemin));
    }
}

builder.Services.AddEdiImportServices(builder.Configuration);
builder.Services.AddRazorPages();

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

var app = builder.Build();

// --- Modes ligne de commande (inchangés) ---
if (args.Contains("--retour-log", StringComparer.OrdinalIgnoreCase))
{
    var client = app.Services.GetRequiredService<IBackgroundJobClient>();
    var jobId = client.Enqueue<IEdiRecupUidService>(job => job.RecuperationResultatsEnvoiDR(true));
    Console.WriteLine($"Job 'EDI Retour Log manuel' mis en file d'attente (id {jobId}).");
    return;
}
if (args.Contains("--import-edi", StringComparer.OrdinalIgnoreCase))
{
    var client = app.Services.GetRequiredService<IBackgroundJobClient>();
    var jobId = client.Enqueue<IEdiImportService>(job => job.RunFirstThenScheduleSecond());
    Console.WriteLine($"Job 'EDI import lancement manuel (id {jobId}).");
    return;
}
if (args.Contains("--analyse", StringComparer.OrdinalIgnoreCase))
{
    var client = app.Services.GetRequiredService<IBackgroundJobClient>();
    var jobId = client.Enqueue<IEdiSuiviDossiersService>(job => job.AnalyserDossiersRestants());
    Console.WriteLine($"Job 'EDI Analyse dossiers restants' mis en file d'attente (id {jobId}).");
    return;
}

// Sert les fichiers statiques de wwwroot (dont site.css) aux pages du site.
app.UseStaticFiles();

// --- Dashboard Hangfire : urlsite/hangfire ---
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[] { new HangfireDashboardAuthorizationFilter() }
});

// --- Pages du site ---
app.MapRazorPages();

// --- Jobs récurrents ---
var recurringJobManager = app.Services.GetRequiredService<IRecurringJobManager>();
var options = new RecurringJobOptions { TimeZone = TimeZoneInfo.Local };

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

await app.RunAsync();

// --- Autorisation du dashboard ---
public class HangfireDashboardAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();
        return true;
        //return httpContext.User.Identity?.IsAuthenticated == true;
    }
}
