using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Infrastructure.Services;
using EDIImportSOR.Model.Contexts.EdiImport;
using EDIImportSOR.Model.Enums;
using Hangfire;
using Hangfire.Common;
using Hangfire.States;

namespace EdiImport.Tests;

public sealed class EdiImportServiceTests
{
    [Fact]
    public void RunFirstThenScheduleSecond_imports_dossiers_before_scheduling_next_stage()
    {
        var envoi = new RecordingEnvoiOrchestrator();
        var jobs = new RecordingBackgroundJobClient();
        var service = new EdiImportService(jobs, envoi, new RecordingUidService());

        service.RunFirstThenScheduleSecond();

        Assert.Equal([NomEtapeEnum.ImportDossier], envoi.ImportedStages);
        Assert.Equal([nameof(IEdiImportService.RunSecondThenScheduleThird)], jobs.ScheduledMethods);
    }

    [Fact]
    public void RunFirstThenScheduleSecond_does_not_schedule_when_import_throws()
    {
        var envoi = new RecordingEnvoiOrchestrator
        {
            ExceptionToThrow = new InvalidOperationException("Import failed")
        };
        var jobs = new RecordingBackgroundJobClient();
        var service = new EdiImportService(jobs, envoi, new RecordingUidService());

        Assert.Throws<InvalidOperationException>(service.RunFirstThenScheduleSecond);
        Assert.Empty(jobs.ScheduledMethods);
    }

    [Fact]
    public void RunSecondThenScheduleThird_imports_reimbursements_before_scheduling_reconciliation()
    {
        var envoi = new RecordingEnvoiOrchestrator();
        var jobs = new RecordingBackgroundJobClient();
        var service = new EdiImportService(jobs, envoi, new RecordingUidService());

        service.RunSecondThenScheduleThird();

        Assert.Equal([NomEtapeEnum.ImportDR], envoi.ImportedStages);
        Assert.Equal([nameof(IEdiImportService.RunThird)], jobs.ScheduledMethods);
    }

    [Fact]
    public void RunThird_reconciles_results_without_sending_anomaly_notifications()
    {
        var uid = new RecordingUidService();
        var service = new EdiImportService(
            new RecordingBackgroundJobClient(),
            new RecordingEnvoiOrchestrator(),
            uid);

        service.RunThird();

        Assert.Equal([false], uid.ReconciliationRequests);
    }

    [Fact]
    public void Remuneration_calculation_preserves_values_when_inputs_are_missing_or_zero()
    {
        var missing = StagiaireRemunerationCalculator.Calculate(null, null, null, null, null);
        var zeroDenominator = StagiaireRemunerationCalculator.Calculate(100, 10, 1, 0, 0);

        Assert.Equal(new StagiaireRemuneration(null, null, null), missing);
        Assert.Equal(new StagiaireRemuneration(0, 10, null), zeroDenominator);
    }

    [Fact]
    public void Remuneration_calculation_computes_charge_and_hourly_rate_for_complete_values()
    {
        var result = StagiaireRemunerationCalculator.Calculate(120, 10, 1, 10, null);

        Assert.Equal(new StagiaireRemuneration(0.2m, 10, 10), result);
    }

    private sealed class RecordingBackgroundJobClient : IBackgroundJobClient
    {
        public List<string> ScheduledMethods { get; } = [];

        public string Create(Job job, IState state)
        {
            ScheduledMethods.Add(job.Method.Name);
            return "test-job";
        }

        public bool ChangeState(string jobId, IState state, string expectedState) => true;
    }

    private sealed class RecordingEnvoiOrchestrator : IEdiEnvoiDossiersOrchestrator
    {
        public List<NomEtapeEnum> ImportedStages { get; } = [];
        public Exception? ExceptionToThrow { get; init; }

        public bool ImportEDIFichiersXML(NomEtapeEnum nomEtape)
        {
            if (ExceptionToThrow is not null)
            {
                throw ExceptionToThrow;
            }

            ImportedStages.Add(nomEtape);
            return true;
        }

        public bool ReadXmlEnregistrementFTP(
            NomEtapeEnum nomEtape,
            string sCheminFTP,
            string sFileName,
            string adherent,
            bool bErreur,
            string extentionFichierRetour,
            LogEdiImportFichier lOG_EDI_IMPORT_FICHIER) => true;
    }

    private sealed class RecordingUidService : IEdiRecupUidService
    {
        public List<bool> ReconciliationRequests { get; } = [];

        public bool RecuperationResultatsEnvoiDossier(EdiDossier ediDossier, out string anomalie)
        {
            anomalie = string.Empty;
            return true;
        }

        public bool RecuperationResultatsEnvoiDR(bool indSendIfAnomaly)
        {
            ReconciliationRequests.Add(indSendIfAnomaly);
            return true;
        }
    }
}
