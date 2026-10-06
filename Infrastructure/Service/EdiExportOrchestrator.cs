using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Xml;
using EDIImportSOR.Model.Af.Enums;
using EDIImportSOR.Model.Contexts.EdiImport;
using EDIImportSOR.Model.Contexts.SorAkto;
using EDIImportSOR.Model.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Xml;


namespace EDIImportSOR.Infrastructure.Services
{
    /// <summary>Coordinates export queries and the generation of outbound EDI files.</summary>
    public sealed class EdiExportOrchestrator : IEdiExportOrchestrator
    {
        private readonly ILogService _logService;
        private readonly IEdiExportQueryService _queryService;
        private readonly IEdiExportFileService _fileService;

        public EdiExportOrchestrator(
            ILogService logService,
            IEdiExportQueryService queryService,
            IEdiExportFileService fileService)
        {
            _logService = logService;
            _queryService = queryService;
            _fileService = fileService;
        }

        public bool ExportEDIFichiers()
        {
            try
            {
                _fileService.InitDirectory();
                ExportEDIFichiersXML(_queryService.GetXmlExportPaths(), false);
                ExportEDIFichiersXML(_queryService.GetXmlGroupExportPaths(), true);
                ExportEDIFichiersDAT(_queryService.GetDatExportPaths());
                return true;
            }
            catch (Exception ex)
            {
                _logService.WriteLog(ex.Message);
                return false;
            }
        }

        private bool ExportEDIFichiersXML(List<CheminSftpExport> listeCheminsSignature, bool indGroup)
        {
            try
            {
                List<EdiDossierExport> listExport = [];
                if (indGroup)
                {
                    var groupList = listeCheminsSignature
                        .Where(x => x.IdGroupe.HasValue && x.TypeFichier == TypeFichierEnum.XML.ToString())
                        .Select(x => x.IdGroupe).ToList();
                    if (groupList.Any())
                    {
                        listExport = _queryService.GetDossierExportEDIs(groupList);
                        listExport.AddRange(_queryService.GetATPExportEDIs(groupList));
                        _queryService.UpdateRefStagiaire(listExport);
                        foreach (var chemin in listeCheminsSignature)
                        {
                            _fileService.GenererExportXML(listExport.Where(x => x.IdGroupe == chemin.IdGroupe).ToList(), chemin.CheminRepertoire, chemin.TypeFichier);
                        }
                    }
                }
                else
                {
                    var sirenList = listeCheminsSignature
                        .Where(x => !string.IsNullOrEmpty(x.Siren) &&
                            (x.TypeFichier == TypeFichierEnum.XML.ToString() || x.TypeFichier == TypeFichierEnum.ZIP.ToString()))
                        .Select(x => x.Siren).ToList();
                    if (sirenList.Any())
                    {
                        listExport = _queryService.GetDossierExportEDIs(sirenList);
                        listExport.AddRange(_queryService.GetATPExportEDIs(sirenList));
                        if (listExport.Any())
                            _queryService.UpdateRefStagiaire(listExport);
                        foreach (var chemin in listeCheminsSignature)
                        {
                            _fileService.GenererExportXML(listExport.Where(x => x.Siren == chemin.Siren).ToList(), chemin.CheminRepertoire, chemin.TypeFichier);
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                _logService.WriteLog(ex.Message);
                return false;
            }
        }

        private bool ExportEDIFichiersDAT(List<CheminSftpExport> listeCheminsSignature)
        {
            try
            {
                var sirenList = listeCheminsSignature
                    .Where(x => x.TypeFichier == TypeFichierEnum.DAT.ToString())
                    .Select(x => x.Siren).ToList();
                if (sirenList.Any())
                {
                    List<DossierExportDatEDI> listExport = _queryService.GetDossierExportDatEDIs(sirenList);
                    listExport.AddRange(_queryService.GetATPResteAChargeExportDatEDIs(sirenList));
                    foreach (var chemin in listeCheminsSignature)
                    {
                        _fileService.GenererExportDAT(listExport.Where(x => x.Siren == chemin.Siren).ToList(), chemin.CheminRepertoire);
                    }
                    List<ATPExportDatEDI> listAtpExport = _queryService.GetATPExportDatEDIs(sirenList);
                    foreach (var chemin in listeCheminsSignature)
                    {
                        _fileService.GenererExportAtpDAT(listAtpExport.Where(x => x.Siren == chemin.Siren).ToList(), chemin.CheminRepertoire);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                _logService.WriteLog(ex.Message);
                return false;
            }
        }
    }
}
