using EDIImportSOR.Model.Contexts.EdiImport;

namespace EDIImportSOR.Core.Interfaces;

public interface IEdiExportFileService
{
    bool InitDirectory();
    void GenererExportXML(List<EdiDossierExport> modeleExports, string? cheminRep, string? typeFichier);
    void GenererExportDAT(List<DossierExportDatEDI> modeleExports, string? cheminSftp);
    bool GenFileDossierPlanDAT(List<DossierExportDatEDI> modeleExports, string typeDossier, string cheminLocal, string cheminFtp);
    bool GenFileDossierFpeDAT(List<DossierExportDatEDI> modeleExports, string typeDossier, string cheminLocal, string cheminFtp);
    bool GenererExportAtpDAT(List<ATPExportDatEDI> modeleExports, string? cheminFtp);
}