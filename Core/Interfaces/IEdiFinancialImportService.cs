using System.Xml;
using EDIImportSOR.Model;
using EDIImportSOR.Model.Contexts.EdiImport;
using EDIImportSOR.Model.Contexts.SorAkto;
using EDIImportSOR.Model.DR;
using EDIImportSOR.Model.Enums;

namespace EDIImportSOR.Core.Interfaces;

public interface IEdiFinancialImportService
{
    void TraiterMontantCp(XmlNode nodePec, List<FraisDR> listFraisDR, DisDossier disDossier, decimal tauxTva, int idModule);
    void RemplirDatesAttestation(List<AttestationDR> attestations, DateOnly? dateDebut, DateOnly? dateFin, decimal? duree);
    List<FraisDR> GetListeFraisDRFromBaliseStagiaire(
        XmlNodeList? xNodeStagiaireList,
        decimal tauxTva,
        string typeDossierStagiaire,
        DisDossier dossier,
        int idModule,
        List<EdiStagiaire> ediStagiaires,
        out List<AttestationDR> listAtpDR);
    List<Frais> GetFraisByModule(List<Frais>? fraisStagiaires);
    List<FraisDR> GetFraisCoutsReelsATP(XmlNode xNodeCoutReel, long idModule, long idSalarie, DispositifEnum dispositif);
    FraisDR? GetFraisCoutsReelsATPByTypeCout(
        SousNatureFraisEnum sousNatureFraisEnum,
        XmlNode xNodeTypeCout,
        long idModule,
        long idSalarie);
}
