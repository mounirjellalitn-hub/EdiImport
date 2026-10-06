using EDIImportSOR.Model.Contexts.EdiImport;

namespace EDIImportSOR.Core.Interfaces;

public interface IEdiExportQueryService
{
    List<CheminSftpExport> GetXmlExportPaths();
    List<CheminSftpExport> GetXmlGroupExportPaths();
    List<CheminSftpExport> GetDatExportPaths();
    List<EdiDossierExport> GetDossierExportEDIs(List<string?> sirenList);
    List<EdiDossierExport> GetATPExportEDIs(List<string?> sirenList);
    List<EdiDossierExport> GetDossierExportEDIs(List<int?> idGroupList);
    List<EdiDossierExport> GetATPExportEDIs(List<int?> idGroupList);
    List<EdiDossierExport> GetDossierExportEDIGroupBy(List<EdiDossierExport> ediDossierExports);
    List<DossierExportDatEDI> GetDossierExportDatEDIs(List<string?> sirenList);
    List<DossierExportDatEDI> GetATPResteAChargeExportDatEDIs(List<string?> sirenList);
    List<ATPExportDatEDI> GetATPExportDatEDIs(List<string?> sirenList);
    void UpdateRefStagiaire(List<EdiDossierExport> ediDossierExports);
}
