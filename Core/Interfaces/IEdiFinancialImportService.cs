using EDIImportSOR.Core.Models;
using EDIImportSOR.Model;
using EDIImportSOR.Model.Contexts.EdiImport;
using EDIImportSOR.Model.Contexts.SorAkto;
using EDIImportSOR.Model.DR;
using EDIImportSOR.Model.Enums;
using System.Xml;

namespace EDIImportSOR.Core.Interfaces;

public interface IEdiFinancialImportService
{
    void TraiterMontantCp(XmlNode nodePec, List<FraisDR> listFraisDR, DisDossier disDossier, int idModule, List<string>? erreurs = null);
    void RemplirDatesAttestation(List<AttestationDR> attestations, DateOnly? dateDebut, DateOnly? dateFin, decimal? duree);

    StagiaireRemuneration Calculate(
      decimal? totalRemuneration,
      decimal? tauxHoraireBrut,
      decimal? coefficientMajoration,
      decimal? duree,
      decimal? pctTauxCharge);

    List<FraisDR> GetListeFraisDRFromBaliseStagiaire(
       XmlNodeList? XNodeStagiaireList, string typeDossierStagiaire,
        DisDossier dIS_DOSSIER, int idModule, List<EdiStagiaire> ediStagiaires, out List<AttestationDR> listAtpDR, List<string>? erreurs = null);
    List<Frais> GetFraisByModule(List<Frais>? fraisStagiaires);
    List<FraisDR> GetFraisCoutsReelsATP(XmlNode xNodeCoutReel, long idModule, long idSalarie, bool indEligibleTva, DispositifEnum dispositif, List<string>? erreurs = null);
    FraisDR? GetFraisCoutsReelsATPByTypeCout(
        SousNatureFraisEnum sousNatureFraisEnum, XmlNode xNodeTypeCout, long idModule, long idSalarie, bool indEligibleTva, List<string>? erreurs = null);
}