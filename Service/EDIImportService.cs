
using EDIImportSOR.Model.Contexts.EdiImport;
using EDIImportSOR.Model.Enums;
using EDIImportSOR.Service;
using EDIImportSOR.Utils;
using Hangfire;
using Microsoft.Extensions.Configuration;
using System.Xml;

namespace EDIImportSOR.Services;

/// <summary>
/// Modern XML building service implementation
/// </summary>
public sealed class EDIImportService : IEDIImportService
{
    private readonly IBackgroundJobClient _backgroundJobs;
    private readonly IEDIImportEnvoiDossiersService _envoiService;
    private readonly IEDIImportRecupUidService _recupService;

    public EDIImportService(
        IBackgroundJobClient backgroundJobs,
        IEDIImportEnvoiDossiersService envoiService,
        IEDIImportRecupUidService recupService)
    {
        _backgroundJobs = backgroundJobs;
        _envoiService = envoiService;
        _recupService = recupService;
    }
    // Job déclenché par la tâche récurrente
    public void RunFirstThenScheduleSecond()
    {
        //// 1) Exécute le premier traitement
        //_envoiService.ImportEDIFichiersXML(NomEtapeEnum.ImportDossier);

        //// 2) Après fin du 1er, planifie le 2ème dans 5 minutes
        //_backgroundJobs.Schedule<EDIImportService>(
        //    x => x.RunSecondThenScheduleThird(),
        //    TimeSpan.FromMinutes(5));
    }
    // Job exécuté 5 minutes après la fin du 1er
    public void RunSecondThenScheduleThird()
    {
        //_envoiService.ImportEDIFichiersXML(NomEtapeEnum.ImportDR);

        //// Planifie le 3ème dans 5 minutes après la fin du 2ème
        //_backgroundJobs.Schedule<EDIImportService>(
        //    x => x.RunThird(),
        //    TimeSpan.FromMinutes(5));
    }
    // Job exécuté 5 minutes après la fin du 2ème
    public void RunThird()
    {
        //_recupService.RecuperationResultatsEnvoiDR(false);
    }
}