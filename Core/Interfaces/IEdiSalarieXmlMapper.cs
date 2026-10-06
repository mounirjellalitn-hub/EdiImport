using System.Xml;
using EDIImportSOR.Model.Af.Enums;
using EDIImportSOR.Model.Af.Models;
using EDIImportSOR.Model.Contexts.EdiImport;
using EDIImportSOR.Model.Enums;

namespace EDIImportSOR.Core.Interfaces;

public interface IEdiSalarieXmlMapper
{
    List<Salarie> GetListeStagiairesFromBalise(
        XmlNode? xNodeStagiaire,
        string typeDossierStagiaire,
        decimal dureeFormationDossier,
        DateTime debut,
        DateTime fin,
        ref TypePublicEnum typePublic,
        List<TranscodageCsp> transcodageCsp,
        List<TranscodageNaturecontrat> transcodageNatureContrat,
        List<TranscodageNiveaucertification> transcodageNiveauCertification);
}
