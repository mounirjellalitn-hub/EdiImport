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
    public sealed class EdiExportFileService : IEdiExportFileService
    {
        private readonly IConfiguration _config;
        private readonly IXmlExportDocumentFactory _xmlDocumentFactory;
        private readonly IXmlExportFileService _xmlFileService;
        private readonly ITextEncodingService _textEncodingService;
        private readonly IFileArchiveService _fileArchiveService;
        private readonly ISftpService _sftpService;
        private readonly ILogService _logService;
        private readonly ImportEdiContext _contextEdiImport;

        public EdiExportFileService(
            IConfiguration config,
            IXmlExportDocumentFactory xmlDocumentFactory,
            IXmlExportFileService xmlFileService,
            ITextEncodingService textEncodingService,
            IFileArchiveService fileArchiveService,
            ISftpService sftpService,
            ILogService logService,
            ImportEdiContext contextEdiImport)
        {
            _config = config;
            _xmlDocumentFactory = xmlDocumentFactory;
            _xmlFileService = xmlFileService;
            _textEncodingService = textEncodingService;
            _fileArchiveService = fileArchiveService;
            _sftpService = sftpService;
            _logService = logService;
            _contextEdiImport = contextEdiImport;
        }

        public bool InitDirectory()
        {
            try
            {
                // Initialisation du répertoire local de travail
                string? configuredExportPath = _config.GetValue<string>("CheminReseau:CheminFichiersXMLExportSignature");
                if (string.IsNullOrWhiteSpace(configuredExportPath))
                {
                    throw new InvalidOperationException("CheminReseau:CheminFichiersXMLExportSignature est obligatoire.");
                }

                string xmlExportPathTmp = configuredExportPath;
                if (!Directory.Exists(xmlExportPathTmp))
                    Directory.CreateDirectory(xmlExportPathTmp);
                //else
                //{
                //    try
                //    {
                //        Directory.Delete(xmlExportPathTmp, true);
                //        Directory.CreateDirectory(xmlExportPathTmp);
                //    }
                //    catch (Exception e)
                //    {
                //        _logService.WriteLog("Bef: Path " + xmlExportPathTmp + " Erreur - " + e, false);
                //    }
                //}

                string cheminRepRetourFTP = xmlExportPathTmp + "\\" + _config.GetValue<string>("CheminReseau:cheminRepRetourFTP");
                if (!Directory.Exists(cheminRepRetourFTP))
                    Directory.CreateDirectory(cheminRepRetourFTP);
                //else
                //{
                //    try
                //    {
                //        Directory.Delete(cheminRepRetourFTP, true);
                //        Directory.CreateDirectory(cheminRepRetourFTP);
                //    }
                //    catch (Exception e)
                //    {
                //        _logService.WriteLog("Bef: Path " + cheminRepRetourFTP + " Erreur - " + e, false);
                //    }
                //}
                return true;
            }
            catch (Exception ex)
            {
                _logService.WriteLog(ex);
                return false;
            }
        }
        public void GenererExportXML
            (List<EdiDossierExport> modeleExports, string? cheminRep, string? typeFichier)
        {
            string msCheminCompletFicherCree = "", sMessage = "";
            bool exportreussi;

            try
            {
                if (string.IsNullOrWhiteSpace(cheminRep) || string.IsNullOrWhiteSpace(typeFichier))
                {
                    _logService.WriteLog("Chemin SFTP ou type de fichier absent pour l'export XML.");
                    return;
                }

                if (modeleExports.Any())
                {
                    XmlElement? Contenus = null;
                    XmlDocument XdocOutput = new XmlDocument();
                    string sDateTmp = DateTime.Now.Year.ToString()
                                       + ((DateTime.Now.Month < 10) ? ("0" + DateTime.Now.Month.ToString()) : DateTime.Now.Month.ToString())
                                       + ((DateTime.Now.Day < 10) ? ("0" + DateTime.Now.Day.ToString()) : DateTime.Now.Day.ToString())
                                       + ((DateTime.Now.Hour < 10) ? ("0" + DateTime.Now.Hour.ToString()) : DateTime.Now.Hour.ToString())
                                       + ((DateTime.Now.Minute < 10) ? ("0" + DateTime.Now.Minute.ToString()) : DateTime.Now.Minute.ToString());
                    //création de l'XML
                    string sFileName = "SIGNATURE_" + modeleExports.First().Siren + "_" + sDateTmp + ".XML";
                    if (!_xmlFileService.CreateXmlReturnFTP(XdocOutput, ref Contenus, sFileName, ref msCheminCompletFicherCree)
                        || Contenus is null)
                    {
                        _logService.WriteLog("Problème à la création du fichier XML retour");
                        return;
                    }
                    foreach (var export in modeleExports)
                    {
                        if (export.TypeDossier is null)
                        {
                            _logService.WriteLog("Type de dossier absent pour un élément de l'export XML.");
                            return;
                        }

                        if (export.TypeDossier.Contains("Atp"))
                        {
                            if (!_xmlDocumentFactory.PopulateProExportXml(XdocOutput, Contenus, export, sMessage))
                            {
                                _logService.WriteLog("Erreur lors de l'alimentation du fichier XML spécifique à la PEC");
                            }
                        }
                        else
                        {
                            if (!_xmlDocumentFactory.PopulateStandardExportXml(XdocOutput, Contenus, export, sMessage))
                            {
                                _logService.WriteLog("Erreur lors de l'alimentation du fichier XML spécifique à la PEC");
                            }
                        }

                    }
                    XdocOutput.Save(msCheminCompletFicherCree);

                    if (!_fileArchiveService.BackupFile(msCheminCompletFicherCree, null))
                    {
                        _logService.WriteLog("Erreur lors de l'archivage du fichier généré " + msCheminCompletFicherCree);
                    }
                    Console.WriteLine("- " + msCheminCompletFicherCree + " traité avec succès");

                    if (string.IsNullOrWhiteSpace(cheminRep))
                    {
                        _logService.WriteLog("Le répertoire distant du fichier généré est manquant");
                        return;
                    }
                    if (typeFichier == TypeFichierEnum.ZIP.ToString())
                        exportreussi = _sftpService.UploadZipFile(msCheminCompletFicherCree, cheminRep);
                    else
                        exportreussi = _sftpService.UploadFile(msCheminCompletFicherCree, cheminRep);
                    if (exportreussi)
                    {
                        foreach (var modeleExport in modeleExports)
                        {
                            modeleExport.DateEnvoi = DateTime.Now;
                            modeleExport.NomFichier = msCheminCompletFicherCree;
                        }
                    }
                    else
                    {
                        foreach (var modeleExport in modeleExports)
                        {
                            modeleExport.Anomalie = "Erreur lors de l'envoi du fichier";
                            modeleExport.NomFichier = msCheminCompletFicherCree;
                        }
                    }
                    _contextEdiImport.EdiDossierExports.AddRange(modeleExports);
                    _contextEdiImport.SaveChanges();
                }

            }
            catch (Exception ex)
            {
                _logService.WriteLog(ex.Message);
            }

        }

        public void GenererExportDAT(List<DossierExportDatEDI> modeleExports, string? cheminSftp)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(cheminSftp))
                {
                    _logService.WriteLog("Chemin SFTP absent pour l'export DAT.");
                    return;
                }

                if (modeleExports.Any())
                {
                    string cheminLocal = _config.GetValue<string>("CheminReseau:CheminFichiersExport") + "\\" + _config.GetValue<string>("CheminReseau:cheminRepRetourFTP");

                    if (modeleExports.Any(x => x.TypeDossier == FileTypeTag.DossierPlan.ToTagName() || x.ResteChargeContributionEnum == ResteChargeContributionEnum.Investissement))
                    {
                        this.GenFileDossierPlanDAT(modeleExports.Where(x => x.TypeDossier == FileTypeTag.DossierPlan.ToTagName() || x.ResteChargeContributionEnum == ResteChargeContributionEnum.Investissement).ToList(),
                           DeviceTypeTag.Plan.ToTagName(), cheminLocal, cheminSftp);
                    }
                    if (modeleExports.Any(x => x.TypeDossier == FileTypeTag.DossierFpe.ToTagName() || x.TypeDossier == FileTypeTag.DossierFspiCdii.ToTagName()
                    || x.ResteChargeContributionEnum == ResteChargeContributionEnum.FPE || x.ResteChargeContributionEnum == ResteChargeContributionEnum.FPE10PourcentCDII))
                    {
                        this.GenFileDossierFpeDAT(modeleExports.Where(x => x.TypeDossier == FileTypeTag.DossierFpe.ToTagName() || x.TypeDossier == FileTypeTag.DossierFspiCdii.ToTagName()
                    || x.ResteChargeContributionEnum == ResteChargeContributionEnum.FPE || x.ResteChargeContributionEnum == ResteChargeContributionEnum.FPE10PourcentCDII).ToList(),
                          DeviceTypeTag.Fpe.ToTagName(), cheminLocal, cheminSftp);
                    }
                }
            }
            catch (Exception ex)
            {
                _logService.WriteLog(ex.Message);
            }

        }
        public bool GenFileDossierPlanDAT(List<DossierExportDatEDI> modeleExports, string typeDossier, string cheminLocal, string cheminFtp)
        {
            string ligne;
            bool exportreussi;
            try
            {

                var groupsByVirement = modeleExports
                    .GroupBy(d => new { d.NumVirement, d.DateRemboursement })
                    .OrderBy(g => g.Key.DateRemboursement ?? DateTime.MinValue)
                    .ThenBy(g => g.Key.NumVirement)
                    .ToList();
                // Dictionary to track how many files have been created for each date
                Dictionary<string, int> dateCounter = new Dictionary<string, int>();



                // int groupIndex = 0;
                foreach (var group in groupsByVirement)
                {
                    DateTime dateRemb = group.Key.DateRemboursement.HasValue ? group.Key.DateRemboursement.Value : DateTime.Now;
                    string dateString = dateRemb.ToString("yyyyMMdd");

                    // Track and increment counter for this date
                    if (!dateCounter.ContainsKey(dateString))
                    {
                        dateCounter[dateString] = 1;
                    }
                    else
                    {
                        dateCounter[dateString]++;
                    }

                    // Add sequence number to filename if multiple groups share same date
                    string fileName = Path.Combine(cheminLocal,
                        "SIGNATURE_" + modeleExports.First().Siren + "_" + typeDossier + "_" + dateString +
                        $"{dateCounter[dateString]:D4}" +
                        ".dat");
                    using (var sw = new StreamWriter(fileName, false))
                    {
                        foreach (var dr in group)
                        {
                            ligne = dr.CodeDossierSor_Formate +
                         dr.RefDossierEtt_Formate +
                         dr.UO_Formate +
                         "".PadRight(20, ' ') +
                         "".PadRight(50, ' ') +
                         "".PadRight(50, ' ') +
                         "".PadRight(20, ' ') +
                         "N" +
                         dr.DUREE_Formate +
                         dr.DateDeb_Formate +
                         dr.DateFin_Formate +
                         dr.MT_CP_Formate +
                         dr.MT_REMU_Formate +
                         dr.MT_FA_Formate +
                         dr.MT_FD_Formate +
                         dr.MT_DEPASSEMENT_Formate + //MT_DEPASSEMENT ??
                         "0".PadRight(15, '0') + //MT_STC_P4
                         dr.MT_REGLE_HT_Formate +
                         dr.MT_REGLE_TTC_Formate +
                         dr.TYPE_BUDGET_Formate +
                         "    " +
                         dr.NumVirement_Formate +
                          "0".PadRight(15, '0')  //MT_DEPASSEMENT_CPF
                         ;
                            sw.WriteLine(ligne);
                        }
                    }
                    if (!_fileArchiveService.BackupFile(fileName, null))
                    {
                        _logService.WriteLog("Erreur lors de l'archivage du fichier généré");
                        //return false;
                    }

                    exportreussi = _sftpService.UploadFile(fileName, cheminFtp);

                    if (exportreussi)
                    {
                        foreach (var modeleExport in modeleExports)
                        {
                            modeleExport.DateEnvoi = DateTime.Now;
                            modeleExport.NomFichier = fileName;
                        }
                    }
                    else
                    {
                        foreach (var modeleExport in modeleExports)
                        {
                            modeleExport.Anomalie = "Erreur lors de l'envoi du fichier";
                        }
                    }
                }


                _contextEdiImport.EdiDossierExports.AddRange(modeleExports);
                _contextEdiImport.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                _logService.WriteLog(ex.Message);
                return false;
            }
        }

        public bool GenFileDossierFpeDAT(List<DossierExportDatEDI> modeleExports, string typeDossier, string cheminLocal, string cheminFtp)
        {
            string ligne;
            bool exportreussi;
            try
            {

                var groupsByVirement = modeleExports
                    .GroupBy(d => new { d.NumVirement, d.DateRemboursement })
                    .OrderBy(g => g.Key.DateRemboursement ?? DateTime.MinValue)
                    .ThenBy(g => g.Key.NumVirement)
                    .ToList();
                // Dictionary to track how many files have been created for each date
                Dictionary<string, int> dateCounter = new Dictionary<string, int>();



                // int groupIndex = 0;
                foreach (var group in groupsByVirement)
                {
                    DateTime dateRemb = group.Key.DateRemboursement.HasValue ? group.Key.DateRemboursement.Value : DateTime.Now;
                    string dateString = dateRemb.ToString("yyyyMMdd");

                    // Track and increment counter for this date
                    if (!dateCounter.ContainsKey(dateString))
                    {
                        dateCounter[dateString] = 1;
                    }
                    else
                    {
                        dateCounter[dateString]++;
                    }

                    // Add sequence number to filename if multiple groups share same date
                    string fileName = Path.Combine(cheminLocal,
                        "SIGNATURE_" + modeleExports.First().Siren + "_" + typeDossier + "_" + dateString +
                        $"{dateCounter[dateString]:D4}" +
                        ".dat");
                    using (var sw = new StreamWriter(fileName, false))
                    {
                        foreach (var dr in group)
                        {
                            ligne = dr.CodeDossierSor_Formate +
                         dr.RefDossierEtt_Formate +
                         dr.UO_Formate +
                         "DR Plan".PadRight(20, ' ') +
                         (_textEncodingService.RemoveAccents(dr.IntituleFormation_Formate) ?? string.Empty).PadRight(50, ' ').Substring(0, 50) +
                            dr.NomEntreprise?.PadRight(50, ' ') +
                         "".PadRight(20, ' ') +
                          "N" +
                         dr.DUREE_Formate +
                         dr.DateDeb_Formate +
                         dr.DateFin_Formate +
                         dr.MT_CP_Formate +
                         dr.MT_REMU_Formate +
                         dr.MT_FA_Formate +
                         dr.MT_FD_Formate +
                         dr.MT_DEPASSEMENT_Formate +
                         dr.MT_REGLE_HT_Formate +
                         dr.MT_REGLE_TTC_Formate +
                         dr.TYPE_BUDGET_Formate +
                            dr.ANNEE_BUDGET +
                         dr.NumVirement_Formate
                         ;
                            sw.WriteLine(ligne);
                        }
                    }
                    if (!_fileArchiveService.BackupFile(fileName, null))
                    {
                        _logService.WriteLog("Erreur lors de l'archivage du fichier généré");
                        //return false;
                    }

                    exportreussi = _sftpService.UploadFile(fileName, cheminFtp);

                    if (exportreussi)
                    {
                        foreach (var modeleExport in modeleExports)
                        {
                            modeleExport.DateEnvoi = DateTime.Now;
                            modeleExport.NomFichier = fileName;
                        }
                    }
                    else
                    {
                        foreach (var modeleExport in modeleExports)
                        {
                            modeleExport.Anomalie = "Erreur lors de l'envoi du fichier";
                        }
                    }
                }


                _contextEdiImport.EdiDossierExports.AddRange(modeleExports);
                _contextEdiImport.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                _logService.WriteLog(ex.Message);
                return false;
            }
        }
        public bool GenererExportAtpDAT(List<ATPExportDatEDI> modeleExports, string? cheminFtp)
        {
            string ligne;
            bool exportreussi;
            try
            {
                if (string.IsNullOrWhiteSpace(cheminFtp))
                {
                    _logService.WriteLog("Chemin SFTP absent pour l'export ATP DAT.");
                    return false;
                }

                if (modeleExports.Any())
                {
                    string cheminLocal = _config.GetValue<string>("CheminReseau:CheminFichiersExport") + "\\" + _config.GetValue<string>("CheminReseau:cheminRepRetourFTP");

                    var groupsByVirement = modeleExports
                    .GroupBy(d => new { d.NumVirement, d.DateRemboursement })
                    .OrderBy(g => g.Key.DateRemboursement ?? DateTime.MinValue)
                    .ThenBy(g => g.Key.NumVirement)
                    .ToList();

                    Dictionary<string, int> dateCounter = new Dictionary<string, int>();
                    // Regrouper par date de remboursement pour détecter les doublons
                    var groupsByDate = groupsByVirement
                        .GroupBy(g => g.Key.DateRemboursement.GetValueOrDefault())
                        .ToDictionary(g => g.Key, g => g.ToList());


                    foreach (var group in groupsByVirement)
                    {
                        DateTime dateRemb = group.Key.DateRemboursement.GetValueOrDefault(DateTime.Now);
                        string dateString = dateRemb.ToString("yyyyMMdd");

                        // Track and increment counter for this date
                        if (!dateCounter.ContainsKey(dateString))
                        {
                            dateCounter[dateString] = 1;
                        }
                        else
                        {
                            dateCounter[dateString]++;
                        }

                        // Add sequence number to filename if multiple groups share same date
                        string fileName = Path.Combine(cheminLocal,
                            "SIGNATURE_" + modeleExports.First().Siren + "_PRO_" + dateString +
                           $"{dateCounter[dateString]:D4}" +
                            ".dat");

                        using (var sw = new StreamWriter(fileName, false))
                        {
                            foreach (var dr in group)
                            {
                                ligne = "".PadRight(8, ' ') +
                              "".PadRight(10, ' ') +
                              dr.CodeDossierSor_Formate +
                              dr.ReferenceATP_Formate +
                              dr.UO_Formate +
                               "".PadRight(30, ' ') +
                              dr.NOM_Formate +
                              dr.PRENOM_Formate +
                               dr.DateDeb_Formate +
                              dr.DateFin_Formate +
                              dr.DUREE_Formate +
                               dr.MT_REGLE_HT_Formate +
                              dr.MT_REGLE_TTC_Formate +
                              dr.DUREE_Formate +
                              dr.MT_REGLE_HT_Formate +
                              "0".PadRight(60, '0')
                              ;
                                sw.WriteLine(ligne);
                            }
                        }
                        if (!_fileArchiveService.BackupFile(fileName, null))
                        {
                            _logService.WriteLog("Erreur lors de l'archivage du fichier généré");
                            //return false;
                        }

                        exportreussi = _sftpService.UploadFile(fileName, cheminFtp);

                        if (exportreussi)
                        {
                            foreach (var modeleExport in modeleExports)
                            {
                                modeleExport.DateEnvoi = DateTime.Now;
                                modeleExport.NomFichier = fileName;
                            }
                        }
                        else
                        {
                            foreach (var modeleExport in modeleExports)
                            {
                                modeleExport.Anomalie = "Erreur lors de l'envoi du fichier";
                            }
                        }
                    }
                }
                _contextEdiImport.EdiDossierExports.AddRange(modeleExports);
                _contextEdiImport.SaveChanges();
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