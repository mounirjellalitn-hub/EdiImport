using System.Xml;
using EDIImportSOR.Model;
using EDIImportSOR.Model.ValueObjects;

namespace EDIImportSOR.Core.Interfaces;

public interface IEdiAfImportService
{
    void LoadReferenceData();

    bool Process(
        XmlNode nodePec,
        SiretEtablissementDto? siretAdhDto,
        string siretEtabPpal,
        string siretOfPpal,
        bool ofInactif,
        bool ofInactifInsee,
        string typeDossier,
        string adherent,
        string sFileName,
        string sftpChemin,
        ref string sirenEmetteur);
}