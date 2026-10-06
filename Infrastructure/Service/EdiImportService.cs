using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Model.Enums;
using Hangfire;

namespace EDIImportSOR.Infrastructure.Services;

/// <summary>
/// Hangfire-triggered orchestrator chaining the dossier-ingestion,
/// DR-upload and Message API reconciliation steps.
/// </summary>
public sealed class EdiImportService : IEdiImportService
{
    private readonly IBackgroundJobClient _backgroundJobs;
    private readonly IEdiEnvoiDossiersOrchestrator _envoiService;
    private readonly IEdiRecupUidService _recupService;

    public EdiImportService(
        IBackgroundJobClient backgroundJobs,
        IEdiEnvoiDossiersOrchestrator envoiService,
        IEdiRecupUidService recupService)
    {
        _backgroundJobs = backgroundJobs;
        _envoiService = envoiService;
        _recupService = recupService;
    }

    /// <summary>Job déclenché par la tâche récurrente.</summary>
    public void RunFirstThenScheduleSecond()
    {
        _envoiService.ImportEDIFichiersXML(NomEtapeEnum.ImportDossier);

        _backgroundJobs.Schedule<IEdiImportService>(
            x => x.RunSecondThenScheduleThird(),
            TimeSpan.FromMinutes(0));
    }

    /// <summary>Job exécuté 5 minutes après la fin du 1er.</summary>
    public void RunSecondThenScheduleThird()
    {
        _envoiService.ImportEDIFichiersXML(NomEtapeEnum.ImportDR);

        _backgroundJobs.Schedule<IEdiImportService>(
            x => x.RunThird(),
            TimeSpan.FromMinutes(0));
    }

    /// <summary>Job exécuté 5 minutes après la fin du 2ème.</summary>
    public void RunThird()
    {
        _recupService.RecuperationResultatsEnvoiDR(false);
    }
}
