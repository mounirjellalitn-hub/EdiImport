using EDIImportSOR.Model.Contexts.EdiImport;
using EDIImportSOR.Model.Enums;

namespace EDIImportSOR.Core.Interfaces;

public interface IEdiEnvoiDossiersOrchestrator
{
    bool ImportEDIFichiersXML(NomEtapeEnum nomEtape);

    bool ReadXmlEnregistrementFTP(
        NomEtapeEnum nomEtape,
        string sCheminFTP,
        string sFileName,
        string adherent,
        bool bErreur,
        string extentionFichierRetour,
        bool isAf,
        LogEdiImportFichier lOG_EDI_IMPORT_FICHIER);
}
