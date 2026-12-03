using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Model.Contexts.EdiImport;
using EDIImportSOR.Model.Enums;

namespace EDIImportSOR.Infrastructure.Services;

/// <summary>Public entry point for processing incoming EDI dossier files.</summary>
public sealed class EdiEnvoiDossiersOrchestrator : IEdiEnvoiDossiersOrchestrator
{
    private readonly IEdiImportFileService _fileImportService;

    public EdiEnvoiDossiersOrchestrator(IEdiImportFileService fileImportService)
    {
        _fileImportService = fileImportService;
    }

    public bool ImportEDIFichiersXML(NomEtapeEnum nomEtape) =>
        _fileImportService.ImportEDIFichiersXML(nomEtape);

    public bool ReadXmlEnregistrementFTP(
        NomEtapeEnum nomEtape,
        string sCheminFTP,
        string sFileName,
        string adherent,
        bool bErreur,
        string extentionFichierRetour,
        bool isAf,
        LogEdiImportFichier? lOG_EDI_IMPORT_FICHIER) =>
        _fileImportService.ReadXmlEnregistrementFTP(
            nomEtape,
            sCheminFTP,
            sFileName,
            adherent,
            bErreur,
            extentionFichierRetour,
            isAf,
            lOG_EDI_IMPORT_FICHIER);
}