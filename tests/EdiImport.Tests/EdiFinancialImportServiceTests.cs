using System.Xml;
using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Infrastructure.Services;
using EDIImportSOR.Model.Contexts.SorAkto;
using EDIImportSOR.Model.DR;
using EDIImportSOR.Model.Enums;

namespace EdiImport.Tests;

public sealed class EdiFinancialImportServiceTests
{
    [Fact]
    public void TraiterMontantCp_distributes_amount_and_corrects_rounding()
    {
        var service = new EdiFinancialImportService(new NullLogService());
        var dossier = new DisDossier();
        dossier.DisDossierStagiaires.Add(new DisDossierStagiaire { IdIndividuAdhEtablissement = 1 });
        dossier.DisDossierStagiaires.Add(new DisDossierStagiaire { IdIndividuAdhEtablissement = 2 });
        dossier.DisDossierStagiaires.Add(new DisDossierStagiaire { IdIndividuAdhEtablissement = 3 });
        var frais = new List<FraisDR>();
        var pec = new XmlDocument();
        pec.LoadXml("<Pec><MtCpFormation>100</MtCpFormation></Pec>");
        var pecRoot = pec.DocumentElement ?? throw new InvalidOperationException("Expected PEC root element.");

        service.TraiterMontantCp(pecRoot, frais, dossier, 0.2m, 42);

        Assert.Equal(3, frais.Count);
        Assert.Equal(100m, frais.Sum(x => x.MontantDemande ?? 0m));
        Assert.Equal(33.34m, frais[^1].MontantDemande);
    }

    [Fact]
    public void TraiterMontantCp_ignores_a_missing_amount()
    {
        var service = new EdiFinancialImportService(new NullLogService());
        var dossier = new DisDossier();
        dossier.DisDossierStagiaires.Add(new DisDossierStagiaire { IdIndividuAdhEtablissement = 1 });
        var frais = new List<FraisDR>();
        var pec = new XmlDocument();
        pec.LoadXml("<Pec />");
        var pecRoot = pec.DocumentElement ?? throw new InvalidOperationException("Expected PEC root element.");

        service.TraiterMontantCp(pecRoot, frais, dossier, 0.2m, 42);

        Assert.Empty(frais);
    }

    private sealed class NullLogService : ILogService
    {
        public void WriteLog(string message) { }
        public void WriteLog(string message, string fichier) { }
        public void WriteLog(Exception exception) { }
        public void WriteLog(string message, bool display) { }
    }
}
