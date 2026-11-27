//using EDIImportSOR.Core.Interfaces;
//using EDIImportSOR.Core.Xml;
//using EDIImportSOR.Model;
//using EDIImportSOR.Model.Af.Enums;
//using EDIImportSOR.Model.Af.Models;
//using EDIImportSOR.Model.Contexts.EdiImport;
//using EDIImportSOR.Model.Contexts.Referentiel;
//using EDIImportSOR.Model.Contexts.SorAkto;
//using EDIImportSOR.Model.DR;
//using EDIImportSOR.Model.Enums;
//using EDIImportSOR.Model.Lov;
//using EDIImportSOR.Model.ValueObjects;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
//using Microsoft.Extensions.Configuration;
//using Newtonsoft.Json;
//using System.IO.Compression;
//using System.Linq;
//using System.Xml;


//namespace EDIImportSOR.Infrastructure.Services
//{
//    /// <summary>
//    /// Handles SFTP intake, XML validation/response files, and dispatches dossiers
//    /// to the AF, DR, and ATP processors.
//    /// </summary>
//    public sealed class EdiImportFileService : IEdiImportFileService
//    {
//        #region Declarations
//        private readonly IConfiguration _config;
//        private readonly ImportEdiContext _contextImportEDI;
//        private readonly ContextSorBackOffice _contextSorAkto;
//        private readonly ReferentielContext _contextReferentiel;
//        private readonly IXmlImportDocumentFactory _xmlDocumentFactory;
//        private readonly IXmlImportValidationService _xmlValidationService;
//        private readonly IXmlImportFileArchivingService _xmlArchivingService;
//        private readonly ICalendarService _calendarService;
//        private readonly ISftpService _sftpService;
//        private readonly ILogService _logService;
//        private readonly IFileArchiveService _fileArchiveService;
//        private readonly IEdiAfImportService _afImportService;
//        private readonly IEdiDrImportService _drImportService;
//        private readonly IEdiAtpImportService _atpImportService;
//        private ISftpSession? _sftpSession;
//        #endregion

//        #region Constructeur
//        public EdiImportFileService(
//            IConfiguration config,
//            ImportEdiContext contextImportEDI,
//            ContextSorBackOffice contextSorAkto,
//            ReferentielContext contextReferentiel,
//            IXmlImportDocumentFactory xmlDocumentFactory,
//            IXmlImportValidationService xmlValidationService,
//            IXmlImportFileArchivingService xmlArchivingService,
//            ICalendarService calendarService,
//            ISftpService sftpService,
//            ILogService logService,
//            IFileArchiveService fileArchiveService,
//            IEdiAfImportService afImportService,
//            IEdiDrImportService drImportService,
//            IEdiAtpImportService atpImportService)
//        {
//            _config = config;
//            _contextImportEDI = contextImportEDI;
//            _contextSorAkto = contextSorAkto;
//            _contextReferentiel = contextReferentiel;
//            _xmlDocumentFactory = xmlDocumentFactory;
//            _xmlValidationService = xmlValidationService;
//            _xmlArchivingService = xmlArchivingService;
//            _calendarService = calendarService;
//            _sftpService = sftpService;
//            _logService = logService;
//            _fileArchiveService = fileArchiveService;
//            _afImportService = afImportService;
//            _drImportService = drImportService;
//            _atpImportService = atpImportService;
//        }
//        #endregion

//        #region Methodes
//        /// <summary>
//        /// Parcourir tous les répetroires du serveux sftp et envoyer les données à SOR
//        /// </summary>
//        public bool ImportEDIFichiersXML(NomEtapeEnum nomEtape)
//        {
//            var sftp = _sftpService.CreateSession();
//            _sftpSession = sftp;
//            try
//            {
//                sftp.Connect();
//                string Exp_Ett = "";
//                string Exp_ChemRep = "";
//                string Exp_ChemRepRetour = "";
//                string sCheminFichiersZip = "";
//                string Exp_FicDonnees = "";

//                bool bErreur = false;
//                bool bAuMoinsUnFichierTraite = false;
//                bool bExistRepertoireTraite = false;
//                bool bExistZip = false;
//                bool isAF = false;
//                LogEdiImportFichier? lOG_EDI_IMPORT_FICHIER;
//                Dictionary<string, List<string>> zipFiles = new Dictionary<string, List<string>>();

//                _afImportService.LoadReferenceData();
//                List<CheminSftp> listeChemins = _contextImportEDI.CheminSftps.Where(x => x.IndActif.HasValue && x.IndActif.Value).ToList();

//                if (listeChemins.Any())
//                {
//                    bExistRepertoireTraite = true;

//                    foreach (CheminSftp chemin in listeChemins)
//                    {
//                        #region Récupération du paramétrage pour chaque ETT

//                        Exp_Ett = chemin.Ett ?? "";
//                        Exp_ChemRep = chemin.CheminRepertoire ?? "";
//                        Exp_FicDonnees = chemin.TypeFichier ?? "";
//                        Exp_ChemRepRetour = chemin.CheminRetour ?? "";


//                        #endregion Récupération du paramétrage pour chaque ETT


//                        List<Core.Models.SftpFileEntry> fichiers = new List<Core.Models.SftpFileEntry>();

//                        bExistZip = false;

//                        fichiers = sftp.ListDirectory(Exp_ChemRep).Where(e => !e.IsDirectory).ToList();
//                        sCheminFichiersZip = _config.GetValue<string>("CheminReseau:CheminFichiersZip") ?? string.Empty;
//                        // Récupérer les fichiers xml dans les fichiers zip | formatter les fichiers zip interne en xml
//                        foreach (var fileToDecompress in fichiers.Where(f => f.Name.EndsWith("zip")))
//                        {
//                            bExistZip = true;
//                            zipFiles.Add(fileToDecompress.Name, new List<string>()); // Utilisé pour re-compresser l'ensemble des logs à la fin du traitement

//                            // Télécharger & Décompresser le fichier zip en local

//                            if (sCheminFichiersZip != null && !Directory.Exists(sCheminFichiersZip))
//                                Directory.CreateDirectory(sCheminFichiersZip);
//                            if (string.IsNullOrWhiteSpace(sCheminFichiersZip))
//                            {
//                                throw new InvalidOperationException("CheminReseau:CheminFichiersZip est obligatoire pour traiter les archives.");
//                            }
//                            using (FileStream fileStream = System.IO.File.Create(sCheminFichiersZip + "\\" + fileToDecompress.Name))
//                            {
//                                sftp.DownloadFile(fileToDecompress.FullName, fileStream);
//                            }

//                            // Initialisation du dossier d'extraction
//                            string extractPath = sCheminFichiersZip + "\\Extract\\";
//                            try
//                            {
//                                if (Directory.Exists(extractPath))
//                                    Directory.Delete(extractPath, true);
//                                Directory.CreateDirectory(extractPath);
//                            }
//                            catch (Exception e)
//                            {
//                                _logService.WriteLog("Bef: Init extract Path " + extractPath + " Erreur - " + e, false);
//                            }
//                            ZipFile.ExtractToDirectory(Path.GetFullPath(sCheminFichiersZip + "\\" + fileToDecompress.Name), Path.GetFullPath(extractPath));
//                            Console.WriteLine("Decompressed: {0}", fileToDecompress.Name);

//                            // Formatter les fichiers zip interne en xml & Charger les fichiers xml dans le répertoire d'import
//                            DirectoryInfo oIoDir = new System.IO.DirectoryInfo(extractPath);
//                            if (oIoDir.Exists)
//                            {
//                                foreach (System.IO.FileInfo DecompressedFile in oIoDir.GetFiles())
//                                {
//                                    if (DecompressedFile.Extension.ToLower().Equals(".xml") || DecompressedFile.Extension.ToLower().Equals(".zip"))
//                                    {
//                                        zipFiles[fileToDecompress.Name].Add(DecompressedFile.Name);
//                                        using (FileStream fileStream = DecompressedFile.OpenRead())
//                                        {
//                                            sftp.UploadFile(fileStream, Exp_ChemRep + '/' + DecompressedFile.Name.Replace(".zip", ".xml"));
//                                        }
//                                        while (!sftp.Exists(Exp_ChemRep + '/' + DecompressedFile.Name.Replace(".zip", ".xml"))) ;
//                                        Console.WriteLine("Fichier extrait: {0}", DecompressedFile.Name.Replace(".zip", ".xml"));
//                                    }
//                                }
//                            }
//                            else
//                            {
//                                _logService.WriteLog("Le répertoire " + extractPath + "n'existe pas (aucun fichier dans le zip " + fileToDecompress.Name + ")", false);
//                            }

//                            // On archive le fichier zip décompresse
//                            string sCheminFTPDestinationArchivage = Exp_ChemRep + "/"
//                                        + DateTime.Today.Year.ToString()
//                                        + DateTime.Today.Month.ToString("00")
//                                        + DateTime.Today.Day.ToString("00") + "/";

//                            if (!sftp.Exists(sCheminFTPDestinationArchivage))
//                                sftp.CreateDirectory(sCheminFTPDestinationArchivage);
//                            sftp.MoveFile(fileToDecompress.FullName, sCheminFTPDestinationArchivage + fileToDecompress.Name);


//                            // On recharge la liste des fichiers pour intégrer les xml extraits
//                            fichiers = sftp.ListDirectory(Exp_ChemRep).Where(e => !e.IsDirectory).ToList();
//                        }

//                        // Supprime le répertoire local des fichiers décompressés
//                        if (bExistZip && !string.IsNullOrWhiteSpace(sCheminFichiersZip))
//                        {
//                            try
//                            {
//                                Directory.Delete(sCheminFichiersZip, true);
//                            }
//                            catch (Exception e)
//                            {
//                                _logService.WriteLog("Bef: Path " + sCheminFichiersZip + " Erreur - " + e, false);
//                            }
//                        }

//                        // Boucle sur les fichiers du répertoire actif
//                        foreach (var sFileFTP in fichiers.Where(x => !x.Name.Contains("Etablissement_Groupe_")
//                        && ( x.Name.Contains("998823504_ADECCO_Dossier_Fpe_20260819105506.xml")
//|| x.Name.Contains("998823504_ADECCO_Dossier_Fpe_20260819110021.xml")
//|| x.Name.Contains("998823504_ADECCO_Dossier_Fpe_20260820094741.xml")
//|| x.Name.Contains("998823504_ADECCO_Dossier_Fpe_20260824102137.xml")
//|| x.Name.Contains("998823504_ADECCO_Dossier_Fpe_20260824103250.xml")
//|| x.Name.Contains("998823504_ADECCO_Dossier_Fpe_20260826091507.xml")
//|| x.Name.Contains("998823504_ADECCO_Dossier_Fpe_20260826091719.xml")
//|| x.Name.Contains("998823504_ADECCO_Dossier_Fpe_20260826092024.xml")
//|| x.Name.Contains("998823504_ADECCO_Dossier_Fpe_20260826092142.xml")
//|| x.Name.Contains("998823504_ADECCO_Dossier_Fpe_20260826092410.xml")
//|| x.Name.Contains("998823504_ADECCO_Dossier_Fpe_20260826092915.xml")
//|| x.Name.Contains("998823504_ADECCO_Dossier_Fpe_20260827101727.xml")
//|| x.Name.Contains("998823504_ADECCO_Dossier_Fpe_20260827102035.xml")
//|| x.Name.Contains("998823504_ADECCO_Dossier_Fpe_20260827102620.xml")
//|| x.Name.Contains("20260727105752_FPETT_32.xml")
//|| x.Name.Contains("20260727110007_FPETT_32.xml")
//|| x.Name.Contains("20260727110233_FPETT_32.xml")
//|| x.Name.Contains("20260727115242_FPETT_32.xml")
//|| x.Name.Contains("20260727115432_FPETT_32.xml")
//|| x.Name.Contains("20260727115611_FPETT_32.xml")
//|| x.Name.Contains("20260727120500_FPETT_32.xml")
//|| x.Name.Contains("20260727120629_FPETT_32.xml")
//|| x.Name.Contains("20260727120732_FPETT_32.xml")
//|| x.Name.Contains("20260727120849_FPETT_32.xml")
//|| x.Name.Contains("20260727121026_FPETT_32.xml")
//|| x.Name.Contains("20260727122203_FPETT_32.xml")
//|| x.Name.Contains("20260728113854_FPETT_32.xml")
//|| x.Name.Contains("20260728114318_FPETT_32.xml")
//|| x.Name.Contains("20260728115213_FPETT_32.xml")
//|| x.Name.Contains("20260728115304_FPETT_32.xml")
//|| x.Name.Contains("20260728120100_FPETT_32.xml")
//|| x.Name.Contains("20260728120427_FPETT_32.xml")
//|| x.Name.Contains("20260728120524_FPETT_32.xml")
//|| x.Name.Contains("20260728121705_FPETT_32.xml")
//|| x.Name.Contains("20260728121855_FPETT_32.xml")
//|| x.Name.Contains("20260728122729_FPETT_32.xml")
//|| x.Name.Contains("20260728123908_FPETT_32.xml")
//|| x.Name.Contains("20260728124021_FPETT_32.xml")
//|| x.Name.Contains("20260728124206_FPETT_32.xml")
//|| x.Name.Contains("20260728124428_FPETT_32.xml")
//|| x.Name.Contains("20260728133003_FPETT_32.xml")
//|| x.Name.Contains("20260728133802_FPETT_32.xml")
//|| x.Name.Contains("20260729103957_FPETT_32.xml")
//|| x.Name.Contains("20260729104431_FPETT_32.xml")
//|| x.Name.Contains("20260729104542_FPETT_32.xml")
//|| x.Name.Contains("20260729105242_FPETT_32.xml")
//|| x.Name.Contains("20260729105713_FPETT_32.xml")
//|| x.Name.Contains("20260729111624_FPETT_32.xml")
//|| x.Name.Contains("20260729111722_FPETT_32.xml")
//|| x.Name.Contains("20260729112516_FPETT_32.xml")
//|| x.Name.Contains("20260729113246_FPETT_32.xml")
//|| x.Name.Contains("20260729113340_FPETT_32.xml")
//|| x.Name.Contains("20260729113654_FPETT_32.xml")
//|| x.Name.Contains("20260729114713_FPETT_32.xml")
//|| x.Name.Contains("20260729121847_FPETT_32.xml")
//|| x.Name.Contains("20260729121948_FPETT_32.xml")
//|| x.Name.Contains("20260729122025_FPETT_32.xml")
//|| x.Name.Contains("20260729122709_FPETT_32.xml")
//|| x.Name.Contains("20260729132033_FPETT_32.xml")
//|| x.Name.Contains("20260730142038_FPETT_32.xml")
//|| x.Name.Contains("20260730142133_FPETT_32.xml")
//|| x.Name.Contains("20260730142808_FPETT_32.xml")
//|| x.Name.Contains("20260730143347_FPETT_32.xml")
//|| x.Name.Contains("20260730144022_FPETT_32.xml")
//|| x.Name.Contains("20260730145418_FPETT_32.xml")
//|| x.Name.Contains("20260730151443_FPETT_32.xml")
//|| x.Name.Contains("20260730152447_FPETT_32.xml")
//|| x.Name.Contains("20260730160650_FPETT_32.xml")
//|| x.Name.Contains("20260730164813_FPETT_32.xml")
//|| x.Name.Contains("20260730175317_FPETT_32.xml")
//|| x.Name.Contains("20260730180426_FPETT_32.xml")
//|| x.Name.Contains("20260731162449_FPETT_32.xml")
//|| x.Name.Contains("20260731163052_FPETT_32.xml")
//|| x.Name.Contains("20260731163157_FPETT_32.xml")
//|| x.Name.Contains("20260731164020_FPETT_32.xml")
//|| x.Name.Contains("20260731164513_FPETT_32.xml")
//|| x.Name.Contains("20260731164738_FPETT_32.xml")
//|| x.Name.Contains("20260731172852_FPETT_32.xml")
//|| x.Name.Contains("20260731173507_FPETT_32.xml")
//|| x.Name.Contains("20260731174148_FPETT_32.xml")
//|| x.Name.Contains("20260731174332_FPETT_32.xml")
//|| x.Name.Contains("20260731174525_FPETT_32.xml")
//|| x.Name.Contains("20260731174635_FPETT_32.xml")
//|| x.Name.Contains("20260731174750_FPETT_32.xml")
//|| x.Name.Contains("20260731174937_FPETT_32.xml")
//|| x.Name.Contains("20260731175805_FPETT_32.xml")
//|| x.Name.Contains("429955297202609110745.xml")
//|| x.Name.Contains("433999356_VB_202607240435.xml")
//|| x.Name.Contains("339993164-StartPeople-Sonia-20260915-082147.xml")
//                        )))
//                        {
//                            string sFileNameFTP = sFileFTP.Name;
//                            //if (!File.Exists(_config.GetValue<string>("CheminReseau:CheminFichiersOfInactif") + "\\" + sFileNameFTP.ToLower().Replace("xml", "txt")))
//                            {
//                                if (sFileNameFTP.EndsWith(".xml"))
//                                {
//                                    string? filePath = Exp_ChemRep;

//                                    if (filePath != null && !filePath.EndsWith("/"))
//                                    {
//                                        filePath += "/";
//                                    }
//                                    filePath += sFileNameFTP;
                                   
//                                    isAF = _xmlValidationService.IsXMLAf(sftp, filePath, sFileNameFTP);                                       
//                                    if (isAF || nomEtape == NomEtapeEnum.ImportDossier)
//                                    {
//                                        //vérifie si le fichier a été déjà traité 
//                                       // if (!((nomEtape == NomEtapeEnum.ImportDossier
//                                       //&& _contextImportEDI.LogEdiImportFichiers
//                                       //    .Join(
//                                       //        _contextImportEDI.LogEdiImportEtapes,
//                                       //        fich => fich.Id,
//                                       //        etp => etp.IdImportFichier,
//                                       //        (fich, etp) => new { fich, etp }
//                                       //    )
//                                       //    .Any(x => x.etp.NomEtape == NomEtapeEnum.ImportDossier.ToString()
//                                       //              && x.etp.StatutEtape == StatutEtapeEnum.Completed.ToString()
//                                       //              && x.fich.NomFichier == filePath))
//                                       // || (nomEtape == NomEtapeEnum.ImportDR
//                                       //&& _contextImportEDI.EdiDossiers
//                                       //    .Where(x => x.NomFichier == filePath)
//                                       //    .All(x => !string.IsNullOrEmpty(x.UidCodeDr)))))
//                                        {
//                                            bErreur = false;
//                                            _logService.WriteLog("Analyse du fichier : " + sFileNameFTP);

//                                            if (nomEtape == NomEtapeEnum.ImportDossier)
//                                            {
//                                                if (!_contextImportEDI.LogEdiImportFichiers.Any(x => x.NomFichier == filePath))
//                                                {
//                                                    if (!_xmlValidationService.ValidateXmlFTP(sftp, filePath, sFileNameFTP, "Reception"))
//                                                    {
//                                                        bErreur = true;
//                                                    }
//                                                    lOG_EDI_IMPORT_FICHIER = new LogEdiImportFichier
//                                                    {
//                                                        NomFichier = filePath,
//                                                        DateCreation = DateTime.Now,
//                                                        IndFichierValide = !bErreur
//                                                    };
//                                                    lOG_EDI_IMPORT_FICHIER.LogEdiImportEtapes.Add(new LogEdiImportEtape
//                                                    {
//                                                        NomEtape = NomEtapeEnum.ValidationFichier.ToString(),
//                                                        DateCreation = DateTime.Now,
//                                                        StatutEtape = bErreur ? StatutEtapeEnum.Failed.ToString() : StatutEtapeEnum.Completed.ToString()
//                                                    });
//                                                    _contextImportEDI.Add(lOG_EDI_IMPORT_FICHIER);
//                                                    _contextImportEDI.SaveChanges();
//                                                }
//                                                else
//                                                {
//                                                    lOG_EDI_IMPORT_FICHIER = _contextImportEDI.LogEdiImportFichiers.FirstOrDefault(x => x.NomFichier == filePath);
//                                                }
//                                            }
//                                            else
//                                            {
//                                                lOG_EDI_IMPORT_FICHIER = _contextImportEDI.LogEdiImportFichiers.FirstOrDefault(x => x.NomFichier == filePath);
//                                            }
//                                            // Lit le fichier XML et l'intègre dans Sor
//                                            if (nomEtape == NomEtapeEnum.ImportDossier || _contextImportEDI.EdiDossiers.Any(x => x.NomFichier == filePath))
//                                            {
//                                                this.ReadXmlEnregistrementFTP(nomEtape, filePath, sFileNameFTP, Exp_Ett, bErreur, "log", isAF, lOG_EDI_IMPORT_FICHIER);
//                                            }
//                                            bAuMoinsUnFichierTraite = true;
//                                        }
//                                    }                                                                      
//                                }
//                            }
//                        }
//                        if (bExistZip)
//                        {
//                            // Initialisation du répertoire local de travail
//                            string zipPathTmp = sCheminFichiersZip;
//                            if (!Directory.Exists(zipPathTmp))
//                                Directory.CreateDirectory(zipPathTmp);

//                            foreach (KeyValuePair<string, List<string>> zip in zipFiles)
//                            {
//                                //Créer un zip local contenant l'ensemble des retours des fichiers xml inclue dans le zip initial
//                                using (ZipArchive s = ZipFile.Open(zipPathTmp + "\\LOG_" + zip.Key, ZipArchiveMode.Create))
//                                {
//                                    List<Core.Models.SftpFileEntry> returnList = sftp.ListDirectory(Exp_ChemRepRetour).Where(e => !e.IsDirectory).ToList();

//                                    foreach (string file in returnList.Select(e => e.FullName))
//                                    {
//                                        // S'il existe un fichier de log correspondant à un fichier dézippé
//                                        if (zip.Value.Exists(e => e.Contains(Path.GetFileNameWithoutExtension(file))))
//                                        {
//                                            // Ajout du fichier de log à l'archive
//                                            ZipArchiveEntry entry = s.CreateEntry(Path.GetFileName(file), CompressionLevel.Fastest);

//                                            using (Stream stream = entry.Open())
//                                            {
//                                                using (Stream fs = sftp.OpenRead(file))
//                                                {
//                                                    fs.CopyTo(stream);
//                                                }
//                                            }
//                                            // Suppression du fichier de log du répertoire de sortie
//                                            sftp.DeleteFile(file);
//                                        }
//                                    }
//                                    s.Dispose();

//                                    // Déposer l'archive dans le répertoire de sortie
//                                    using (FileStream fileStream = new FileStream(zipPathTmp + "\\LOG_" + zip.Key, FileMode.Open))
//                                    {
//                                        sftp.UploadFile(fileStream, Exp_ChemRepRetour + '/' + "LOG_" + zip.Key);
//                                    }
//                                    while (!sftp.Exists(Exp_ChemRepRetour + '/' + "LOG_" + zip.Key)) ;
//                                    Console.WriteLine("Fichier zip {0} créé et déposé dans le répertoire de sortie", "LOG_" + zip.Key);
//                                }
//                            }

//                            // On supprime le dossier temporaire contenant les Zips
//                            try
//                            {
//                                Directory.Delete(zipPathTmp, true);
//                            }
//                            catch (Exception e)
//                            {
//                                _logService.WriteLog("Bef: Path " + zipPathTmp + " Erreur - " + e, false);
//                            }
//                        }


//                    }
//                    sftp.Disconnect();
//                    if (!bAuMoinsUnFichierTraite)
//                    {
//                        _logService.WriteLog("Aucun fichier à traiter", false);
//                    }
//                }

//                if (!bExistRepertoireTraite)
//                {
//                    _logService.WriteLog("Aucun répertoire à traiter", false);
//                }
//            }
//            catch (Exception exc)
//            {
//                _logService.WriteLog("KO" + " : " + exc.Message + ((null != exc.StackTrace) ? ("\n" + exc.StackTrace) : ""), false);
//                return false;
//            }
//            finally
//            {
//                _sftpSession = null;
//                try
//                {
//                    if (sftp.IsConnected)
//                    {
//                        sftp.Disconnect();
//                    }
//                }
//                finally
//                {
//                    sftp.Dispose();
//                }
//            }
//            return true;

//        }
//        /// <summary>
//        /// Lit le fichier
//        /// </summary>
//        /// <param name="sFileFullName">Chemin complet du fichier</param>
//        /// <param name="sFileName">Nom du fichier</param>
//        public bool ReadXmlEnregistrementFTP(NomEtapeEnum nomEtape, string sCheminFTP, string sFileName, string adherent, bool bErreur, string extentionFichierRetour,bool isAf, LogEdiImportFichier? lOG_EDI_IMPORT_FICHIER)
//        {
//            bool bContinuerTraitement = true;
//            string siretEtabPpal = "";
//            string sirenEmetteur = "";
//            SiretEtablissementDto? siretAdhDto = null, siretOfDto = null;

//            var sftp = _sftpSession;
//            if (sftp is null)
//            {
//                _logService.WriteLog("Aucune session SFTP active pour lire le fichier.");
//                return false;
//            }

//            var txtTmp = sftp.OpenText(sCheminFTP);

//            XmlTextReader LireXml = new XmlTextReader(txtTmp);
//            XmlElement? Contenu = null;
//            XmlDocument XdocOutput = new XmlDocument();
//            XmlDocument XdocInput = new XmlDocument();
//            XmlNode? Xnode = null, nodeSirenEmetteur = null;
//            XmlNodeList? XNodeObjets = null;
//            string msFichierGenere = "";
//            string cheminRepRetourFTP = _config.GetValue<string>("CheminReseau:cheminRepRetourFTP") ?? "";

//            try
//            {
//                if (nomEtape == NomEtapeEnum.ImportDossier)
//                {

//                    if (lOG_EDI_IMPORT_FICHIER != null)
//                    {
//                        LogEdiImportEtape lOG_EDI_IMPORT_ETAPE = new LogEdiImportEtape
//                        {
//                            DateCreation = DateTime.Now,
//                            NomEtape = NomEtapeEnum.CreationLogRetour.ToString()
//                        };
//                        // Création du fichier XML de retour
//                        if (!_xmlDocumentFactory.CreateXmlReturn(XdocOutput, ref Contenu, sFileName, ref msFichierGenere, cheminRepRetourFTP,
//                            extentionFichierRetour, false))
//                        {
//                            _logService.WriteLog("Problème à la création du fichier XML retour");
//                            lOG_EDI_IMPORT_ETAPE.StatutEtape = StatutEtapeEnum.Failed.ToString();
//                        }
//                        else
//                        {
//                            lOG_EDI_IMPORT_ETAPE.StatutEtape = StatutEtapeEnum.Completed.ToString();
//                        }
//                        lOG_EDI_IMPORT_FICHIER.LogEdiImportEtapes.Add(lOG_EDI_IMPORT_ETAPE);
//                        _contextImportEDI.SaveChanges();
//                    }


//                    XmlElement ErreurImport = XdocOutput.CreateElement(LoggingTags.ErreurImport);
//                    string sVal = "";
//                    if (bErreur)
//                    {
//                        sVal = "Le fichier " + sFileName + " n'a pas été validé";
//                        _logService.WriteLog(sVal);

//                        // Crée la balise erreur
//                        if (Contenu is null || !_xmlDocumentFactory.CreerElementXML(XdocOutput, Contenu, ErreurImport, false, sVal))
//                        {
//                            _logService.WriteLog("Erreur à l'ajout dans le fichier XML");
//                        }
//                        XdocOutput.Save(msFichierGenere);
//                        _sftpService.UploadAndArchive(msFichierGenere, sCheminFTP);                       
//                        LireXml.Close();
//                        _xmlArchivingService.ArchiverFichierCourant(sCheminFTP);
//                        bContinuerTraitement = false;
//                    }
//                    else
//                    {
//                        if (Contenu is null || !_xmlDocumentFactory.CreerElementXML(XdocOutput, Contenu, ErreurImport, false, sVal))
//                        {
//                            _logService.WriteLog("Erreur à l'ajout dans le fichier XML");
//                        }
//                    }
//                }
//                _logService.WriteLog("Importation du fichier : " + sFileName);
//                XdocInput.Load(LireXml);
//                Xnode = XdocInput.DocumentElement;
//                if (Xnode is null)
//                {
//                    throw new InvalidDataException($"Le fichier {sFileName} ne contient pas d'élément XML racine.");
//                }

//                nodeSirenEmetteur = Xnode.SelectSingleNode("//" + EnvelopeXmlTag.Emetteur.ToTagName());
//                XNodeObjets = Xnode.SelectNodes("//" + FileTypeTag.Objet.ToTagName());
//                sirenEmetteur = nodeSirenEmetteur != null ? nodeSirenEmetteur.InnerText : "";
//                if (nomEtape == NomEtapeEnum.ImportDossier && isAf)
//                {                  
//                    var adherentNodes = Xnode.SelectNodes("//.//Adherent");
//                    var siretAdherentNodes = Xnode.SelectNodes("//.//Adherent//SiretEtt");
//                    if (adherentNodes != null
//                        && adherentNodes.Count > 0 && siretAdherentNodes != null)

//                    {
//                        siretAdhDto = GetSiretEtablissementDto(siretAdherentNodes.Cast<XmlNode>().Select(node => node.InnerText).Distinct().ToList(), NatureEtablissementEnum.Adherent);
//                        if (siretAdhDto != null && siretAdhDto.AdressesNouveauxSirets != null && siretAdhDto.AdressesNouveauxSirets.Any(x => x.Value == null))
//                        {
//                            siretEtabPpal = (from adh in _contextSorAkto.AdhEtablissements
//                                             join ent in _contextSorAkto.AdhEntreprises on adh.IdEntreprise equals ent.Id
//                                             where ent.Siren == sirenEmetteur && adh.Principal
//                                             select ent.Siren + adh.Nic).FirstOrDefault() ?? "";
//                        }
//                    }
//                    var prestataireNodes = Xnode.SelectNodes("//.//Prestataire");
//                    var siretPrestataireNodes = Xnode.SelectNodes("//.//Prestataire//SiretPrestataire");
//                    if (prestataireNodes != null && prestataireNodes.Count > 0
//                                                             && siretPrestataireNodes != null)

//                    {
//                        siretOfDto = GetSiretEtablissementDto(siretPrestataireNodes.Cast<XmlNode>().Select(node => node.InnerText).Distinct().ToList(), NatureEtablissementEnum.OF);

//                        var siretInactifsKnown = _contextImportEDI.TranscodageOfInactifs
//                        .Select(x => x.OfInactif)
//                        .ToList();

//                        //if (siretOfDto.InactifEtablissements.Any(x => !x.StartsWith("509432902") && !siretInactifsKnown.Contains(x)))
//                        //{
//                        //    bContinuerTraitement = false;
//                        //    string filePath = _config.GetValue<string>("CheminReseau:CheminFichiersOfInactif") ?? string.Empty;
//                        //    System.IO.File.WriteAllLines(filePath + "\\" + sFileName.Replace("xml", "txt"), siretOfDto.InactifEtablissements);
//                        //}
//                    }
//                }

//                if (bContinuerTraitement)
//                {
//                    if (Xnode != null && Xnode.HasChildNodes)
//                    {


//                        if (null != XNodeObjets && XNodeObjets.Count > 0)
//                        {
//                            //	ETAPE 1 
//                            foreach (XmlNode nodeObjet in XNodeObjets)
//                            {
//                                XmlNode? xmlNodeImport = nodeObjet.SelectSingleNode(".//" + FileTypeTag.ObjetImport.ToTagName());

//                                //	ETAPE 2s
//                                XmlNodeList? xmlNodeDossier = null;
//                                string sTypeDossier = xmlNodeImport != null ? xmlNodeImport.InnerText : "";

//                                if (null != sTypeDossier)
//                                {
//                                    switch (sTypeDossier)
//                                    {
//                                        case var __caseTag when __caseTag == FileTypeTag.DossierPlan.ToTagName(): xmlNodeDossier = nodeObjet.SelectNodes(".//" + FileTypeTag.DossierPlan.ToTagName()); break;
//                                        case var __caseTag when __caseTag == FileTypeTag.DossierFpe.ToTagName(): xmlNodeDossier = nodeObjet.SelectNodes(".//" + FileTypeTag.DossierFpe.ToTagName()); break;
//                                        case var __caseTag when __caseTag == FileTypeTag.DossierFspiCdii.ToTagName(): xmlNodeDossier = nodeObjet.SelectNodes(".//" + FileTypeTag.DossierFspiCdii.ToTagName()); break;
//                                        case var __caseTag when __caseTag == FileTypeTag.DossierPro.ToTagName(): xmlNodeDossier = nodeObjet.SelectNodes(".//" + FileTypeTag.DossierPro.ToTagName()); break;
//                                        case var __caseTag when __caseTag == FileTypeTag.DossierCdpi.ToTagName(): xmlNodeDossier = nodeObjet.SelectNodes(".//" + FileTypeTag.DossierCdpi.ToTagName()); break;
//                                        case var __caseTag when __caseTag == FileTypeTag.DossierCipi.ToTagName(): xmlNodeDossier = nodeObjet.SelectNodes(".//" + FileTypeTag.DossierCipi.ToTagName()); break;
//                                        default: xmlNodeDossier = nodeObjet.SelectNodes(".//" + sTypeDossier); break;
//                                    }
//                                    if (xmlNodeDossier != null)
//                                    {
//                                        foreach (XmlNode doss in xmlNodeDossier)
//                                        {
//                                            if (nomEtape == NomEtapeEnum.ImportDossier)
//                                            {
//                                                if (sTypeDossier == FileTypeTag.DossierPlan.ToTagName() || sTypeDossier == FileTypeTag.DossierFpe.ToTagName() || sTypeDossier == FileTypeTag.DossierFspiCdii.ToTagName())
//                                                {
//                                                    var siretOfPpal = string.Empty;
//                                                    var ofInactif = false;
//                                                    var ofInactifInsee = false;
//                                                    var siretNode = doss.SelectSingleNode(".//Prestataire//SiretPrestataire");
//                                                    if (siretOfDto != null
//                                                            && siretOfDto.InactifEtablissements != null
//                                                            && siretNode != null
//                                                            && siretOfDto.InactifEtablissements.Contains(siretNode.InnerText ?? ""))
//                                                    {
//                                                        ofInactif = true;
//                                                        ofInactifInsee = siretOfDto.InactifEtablissementsReferentiel.Contains(siretNode.InnerText ?? "");
//                                                        siretOfPpal = (from of in _contextSorAkto.OfEtablissements
//                                                                         join ent in _contextSorAkto.OfEntreprises on of.IdEntreprise equals ent.Id
//                                                                         where siretNode.InnerText!= null && ent.Siren == siretNode.InnerText.Substring(0,9) 
//                                                                         && of.Principal && of.Actif
//                                                                         select ent.Siren + of.Nic).FirstOrDefault() ?? "";
//                                                        //var ofInactifInsee = _contextReferentiel.InseeStockEtablissements
//                                                        //    .Where(x => x.EtbIdSiret == siretNode.InnerText)
//                                                        //    .Select(x => x.EtbIdSiret)
//                                                        //    .FirstOrDefault();
//                                                    }

//                                                    if (!_afImportService.Process(doss, siretAdhDto, siretEtabPpal, siretOfPpal, ofInactif, ofInactifInsee,  sTypeDossier, adherent, sFileName, sCheminFTP, ref sirenEmetteur))
//                                                    {
//                                                        _logService.WriteLog("KO : LireEtIntegrerAF");
//                                                    }
//                                                }
//                                                else if (sTypeDossier == FileTypeTag.DossierPro.ToTagName() || sTypeDossier == FileTypeTag.DossierCipi.ToTagName() || sTypeDossier == FileTypeTag.DossierCdpi.ToTagName())
//                                                {
//                                                    if (!_atpImportService.Process(doss, sTypeDossier, sCheminFTP, ref sirenEmetteur))
//                                                    {
//                                                        _logService.WriteLog("KO : LireEtIntegrerATP");
//                                                    }
//                                                }
//                                                else //cas où le type du dossier n'est pas éligible
//                                                {
//                                                    if (!this.GererFichierEnAnomalie(doss, sTypeDossier, sCheminFTP, XdocInput, ref sirenEmetteur))
//                                                    {
//                                                        _logService.WriteLog("KO : LireEtIntegrerATP");
//                                                    }

//                                                }
//                                            }
//                                            else if (nomEtape == NomEtapeEnum.ImportDR &&
//                                                (sTypeDossier == FileTypeTag.DossierPlan.ToTagName() || sTypeDossier == FileTypeTag.DossierFpe.ToTagName() || sTypeDossier == FileTypeTag.DossierFspiCdii.ToTagName()))
//                                            {
//                                                if (!_drImportService.Process(doss, sTypeDossier, sFileName, sCheminFTP))
//                                                {
//                                                    _logService.WriteLog("KO : LireEtIntegrerDR");
//                                                }
//                                            }
//                                            //Thread.Sleep(4000);
//                                        }
//                                    }
//                                }

//                            }
//                        }
//                        if (bContinuerTraitement)
//                        {
//                            if (nomEtape == NomEtapeEnum.ImportDossier && lOG_EDI_IMPORT_FICHIER != null)
//                            {
//                                lOG_EDI_IMPORT_FICHIER.LogEdiImportEtapes.Add
//                                (new LogEdiImportEtape
//                                {
//                                    DateCreation = DateTime.Now,
//                                    NomEtape = NomEtapeEnum.ImportDossier.ToString(),
//                                    StatutEtape = StatutEtapeEnum.Completed.ToString()
//                                });
//                                //Ecrire le schéma Xml
//                                if (null != XdocOutput)
//                                {
//                                    XmlNode? nodeEmetteur = XdocOutput.SelectSingleNode("//" + EnvelopeXmlTag.Emetteur.ToTagName());

//                                    if (null != nodeEmetteur)
//                                        nodeEmetteur.InnerText = sirenEmetteur;

//                                    XdocOutput.Save(msFichierGenere);
//                                    _fileArchiveService.BackupFile(msFichierGenere, _config.GetValue<string>("CheminReseau:CheminFichiersXMLArchive"));
//                                    _logService.WriteLog("Fichier de retour créé pour : " + sFileName);
//                                }
//                                LireXml.Close();
//                            }
//                            else if (nomEtape == NomEtapeEnum.ImportDR && lOG_EDI_IMPORT_FICHIER != null)
//                            {
//                                lOG_EDI_IMPORT_FICHIER.LogEdiImportEtapes.Add
//                                (new LogEdiImportEtape
//                                {
//                                    DateCreation = DateTime.Now,
//                                    NomEtape = NomEtapeEnum.ImportDR.ToString(),
//                                    StatutEtape = StatutEtapeEnum.Completed.ToString()
//                                });
//                            }
//                            if (lOG_EDI_IMPORT_FICHIER != null)
//                            {
//                                _contextImportEDI.Update(lOG_EDI_IMPORT_FICHIER);
//                                _contextImportEDI.SaveChanges();

//                            }

//                        }
//                    }
//                }
//            }
//            catch (Exception exc)
//            {
//                _logService.WriteLog("KO" + " : " + exc.Message + ((null != exc.StackTrace) ? ("\n" + exc.StackTrace) : ""), false);
//                bContinuerTraitement = false;
//            }
//            finally
//            {
//                txtTmp.Dispose();
//                LireXml.Close();
//            }
//            return bContinuerTraitement;
//        }


//        /// <summary>
//        /// Lit et intègre unitairement un dossier 
//        /// </summary>
//        /// <param name="dossierSor"></param>
//        private bool GererFichierEnAnomalie(XmlNode nodePec, string typeDossier, string sftpChemin, XmlDocument XdocInput, ref string sirenEmetteur)
//        {
//            try
//            {
//                string? typeDossierStagiaire = "";
//                List<Frais> listFrais = new List<Frais>();
//                #region Récupèration des valeurs par transmition

//                // Récupération des valeurs via Xpath

//                XmlNode? XNodeReferenceEtt = nodePec.SelectSingleNode(DossierXmlTag.ReferenceEtt.ToTagName());

//                #region Stagiaire
//                XmlNode? XNodeStagiaire = null;
//                switch (typeDossier)
//                {
//                    case var __caseTag when __caseTag == FileTypeTag.DossierFspi.ToTagName():
//                        XNodeStagiaire = nodePec.SelectSingleNode(DossierXmlTag.StagiaireFspi.ToTagName());
//                        typeDossierStagiaire = DossierXmlTag.StagiaireFspi.ToTagName();
//                        break;
//                    default: break;
//                }
//                List<EdiStagiaire> eDI_STAGIAIREs = new List<EdiStagiaire>();
//                while (XNodeStagiaire != null)
//                {

//                    XmlNode? XNodesRefStagiaire = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.RefStagiaire.ToTagName());

//                    eDI_STAGIAIREs.Add(new EdiStagiaire { RefStagiaireEtt = XNodesRefStagiaire != null ? XNodesRefStagiaire.InnerText : "" });
//                    XNodeStagiaire = XNodeStagiaire.NextSibling;
//                    if (XNodeStagiaire == null)
//                        XNodeStagiaire = null;
//                    else if (XNodeStagiaire.Name != typeDossierStagiaire)
//                        XNodeStagiaire = null;
//                }
//                #endregion Stagiaire               

//                #region Autres balises
//                XmlNode? XNodeEmetteur = XdocInput.SelectSingleNode("//" + EnvelopeXmlTag.Emetteur.ToTagName());
//                sirenEmetteur = XNodeEmetteur?.InnerText ?? string.Empty;
//                #endregion

//                #endregion Récupération des valeurs par transmition

//                #region Enregistrement dans Sor
//                EdiDossier eDI_DOSSIER = new EdiDossier
//                {
//                    RefDossierEtt = (XNodeReferenceEtt != null) ? XNodeReferenceEtt.InnerText : "",
//                    TypeDossier = typeDossier,
//                    NomFichier = sftpChemin,
//                    IndTraite = true,
//                    Anomalie = "Il n'est plus possible de rembourser de dossier sur les fonds FSPI"
//                };
//                eDI_DOSSIER.EdiStagiaires = eDI_STAGIAIREs.ToList();
//                _contextImportEDI.Add(eDI_DOSSIER);
//                _contextImportEDI.SaveChanges();
//                #endregion
//            }
//            catch (Exception)
//            {
//                //_logService.WriteLog("Erreur lors du traitement du dossier : Ref ETT : " + (XNodeReferenceEtt != null) ? XNodeReferenceEtt.InnerText : "");
//                //_logService.WriteLog("KO" + " : " + exc.Message + ((null != exc.StackTrace) ? ("\n" + exc.StackTrace) : ""), false);
//                //// Ecriture dans le fichier de retour
//                //if (!moElementBalisesXML.AlimenterXML(ref XdocOutput, ref Contenus, "", "", "", "Erreur technique lors de l'intégration : Dossier rejeté", typeDossier))
//                //{
//                //    _logService.WriteLog("Erreur sur CreateBaliseContenus pour le fichier " + sftpChemin + "\n Appel à moElementBalisesXML.Element_Contenu pour le stagiaire " +
//                //        "0");
//                //    return false;
//                //}
//                return false;
//            }
//            return true;
//        }


//        private SiretEtablissementDto GetSiretEtablissementDto(List<string> listSiret, NatureEtablissementEnum natureEtablissementEnum)
//        {
//            var result = new SiretEtablissementDto();
//            List<string> listSiretInSor = new List<string>();
//            List<string> listSiretInactif = new List<string>();
//            try
//            {
//                // SIRET déjà présents dans Sor
//                if (natureEtablissementEnum == NatureEtablissementEnum.Adherent)
//                {
//                    listSiretInSor = (from adh in _contextSorAkto.AdhEtablissements
//                                      join ent in _contextSorAkto.AdhEntreprises on adh.IdEntreprise equals ent.Id
//                                      where listSiret.Contains(ent.Siren + adh.Nic)
//                                      select ent.Siren + adh.Nic).ToList();
//                    listSiretInactif = (from adh in _contextSorAkto.AdhEtablissements
//                                        join ent in _contextSorAkto.AdhEntreprises on adh.IdEntreprise equals ent.Id
//                                        where listSiret.Contains(ent.Siren + adh.Nic)
//                                              && (adh.Actif == false)
//                                        select ent.Siren + adh.Nic).ToList();
//                }
//                else if (natureEtablissementEnum == NatureEtablissementEnum.OF)
//                {
//                    listSiretInSor = (from of in _contextSorAkto.OfEtablissements
//                                      join ent in _contextSorAkto.OfEntreprises on of.IdEntreprise equals ent.Id
//                                      where listSiret.Contains(ent.Siren + of.Nic)
//                                      select ent.Siren + of.Nic).ToList();
//                    listSiretInactif = (from of in _contextSorAkto.OfEtablissements
//                                        join ent in _contextSorAkto.OfEntreprises on of.IdEntreprise equals ent.Id
//                                        where listSiret.Contains(ent.Siren + of.Nic)
//                                              && (of.Actif == false)
//                                        select ent.Siren + of.Nic).ToList();
//                    result.InactifEtablissementsReferentiel = _contextReferentiel.InseeStockEtablissements.Where(x => listSiretInactif.Contains(x.EtbIdSiret) && x.EtatAdministratifEtablissement == "F")
//                    .Select(x => x.EtbIdSiret)
//                    .ToList();
//                }


//                // Conserver seulement les SIRET qui ne sont pas déjà dans Sor
//                var remainingSirets = listSiret.Where(x => !listSiretInSor.Contains(x)).ToList();

//                // Récupérer les AdhEtablissements inactifs correspondants (dans Sor)
//                result.InactifEtablissements = listSiretInactif;
                
//                if (remainingSirets.Any())
//                {
//                    var listSiretInsee = _contextReferentiel.InseeStockEtablissements
//                                                 .Where(x => remainingSirets.Contains(x.EtbIdSiret))
//                                                 .ToList();

//                    foreach (var x in listSiretInsee)
//                    {
//                        var voieParts = new[] { x.NumeroVoieEtablissement, x.TypeVoieEtablissement, x.LibelleVoieEtablissement }
//                                        .Where(s => !string.IsNullOrWhiteSpace(s));
//                        result.AdressesNouveauxSirets.Add(x.EtbIdSiret, new Adresse
//                        {
//                            CodePostal = x.CodePostalEtablissement,
//                            Commune = x.LibelleCommuneEtablissement,
//                            Voie = string.Join(" ", voieParts),
//                            Complement = x.ComplementAdresseEtablissement
//                        });
//                    }

//                    // Pour les SIRET restants qui n'ont pas d'adresse insee, ajouter null
//                    var inseeSirets = listSiretInsee.Select(y => y.EtbIdSiret).ToHashSet();
//                    foreach (var siret in remainingSirets.Where(x => !inseeSirets.Contains(x)))
//                    {
//                        result.AdressesNouveauxSirets.Add(siret, null);
//                    }
//                }
//                return result;
//            }
//            catch (Exception ex)
//            {
//                _logService.WriteLog(ex.Message);
//                return result;
//            }
//        }


//        #endregion
       
//    }
//}