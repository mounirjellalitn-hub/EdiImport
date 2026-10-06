using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Xml;
using EDIImportSOR.Model;
using EDIImportSOR.Model.Af.Enums;
using EDIImportSOR.Model.Af.Models;
using EDIImportSOR.Model.Contexts.EdiImport;
using EDIImportSOR.Model.Contexts.Referentiel;
using EDIImportSOR.Model.Contexts.SorAkto;
using EDIImportSOR.Model.DR;
using EDIImportSOR.Model.Enums;
using EDIImportSOR.Model.Lov;
using EDIImportSOR.Model.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.IO.Compression;
using System.Xml;


namespace EDIImportSOR.Infrastructure.Services
{
    /// <summary>
    /// Orchestrates the end-to-end ingestion of EDI dossiers received over
    /// SFTP: directory/zip handling, XML parsing/validation, AF/DR/ATP
    /// domain mapping, frais/CP financial calculation, calling the Message
    /// API and persisting the results across the three EF Core contexts.
    /// </summary>
    /// <remarks>
    /// This class is a direct, DI-modernized port of the former
    /// <c>Service/EDIImportEnvoiDossiersService.cs</c> (2696 lines). It
    /// remains a single large class for now; splitting it into the
    /// <c>EdiFileIngestionService</c> / <c>AfDossierParser</c> /
    /// <c>AtpDossierParser</c> / <c>DemandeRemboursementBuilder</c> /
    /// <c>DossierRepository</c> classes proposed by the refactor plan is a
    /// recommended, carefully-tested follow-up given the scale and
    /// financial-correctness sensitivity of this logic (CP/frais rounding).
    /// </remarks>
    public sealed class EdiEnvoiDossiersOrchestrator : IEdiEnvoiDossiersOrchestrator
    {
        #region Declarations
        private readonly IConfiguration _config;
        private readonly ImportEdiContext _contextImportEDI;
        private readonly ContextSorBackOffice _contextSorAkto;
        private readonly ReferentielContext _contextReferentiel;
        private readonly IXmlImportDocumentFactory _xmlDocumentFactory;
        private readonly IXmlImportValidationService _xmlValidationService;
        private readonly IXmlImportFileArchivingService _xmlArchivingService;
        private readonly IBusinessCalendarService _businessCalendarService;
        private readonly ISftpSessionFactory _sftpSessionFactory;
        private readonly ISftpTransferService _sftpTransferService;
        private readonly IMessageApiClient _apiMessage;
        private readonly ILogService _logService;
        private readonly IFileArchiveService _fileArchiveService;
        private readonly IEdiRecupUidService _recupUidService;
        private readonly EdiSalarieXmlMapper _salarieXmlMapper;
        private readonly EdiFinancialImportService _financialImportService;
        private ISftpSession? _sftpSession;
        private List<TranscodageCsp> tRANSCODAGE_CSPs = [];
        private List<TranscodageNaturecontrat> tRANSCODAGE_NATURECONTRATs = [];
        private List<TranscodageModalitepedagogique> tRANSCODAGE_MODALITEPEDAGOGIQUEs = [];
        private List<TranscodageTypeformation> tRANSCODAGE_TYPEFORMATIONS = [];
        private List<TranscodageObjectifof> tRANSCODAGE_OBJECTIFOFs = [];
        private List<TranscodageObjectifformation> tRANSCODAGE_OBJECTIFFORMATIONs = [];
        private List<TranscodageNiveaucertification> tRANSCODAGE_NIVEAUCERTIFICATIONs = [];
        private List<TranscodageTypeQualification> transcodageTypeQualifications = [];
        private List<TranscodageOfInactif> transcodageOfInactifs = [];
        #endregion

        #region Constructeur
        public EdiEnvoiDossiersOrchestrator(
            IConfiguration config,
            ImportEdiContext contextImportEDI,
            ContextSorBackOffice contextSorAkto,
            ReferentielContext contextReferentiel,
            IXmlImportDocumentFactory xmlDocumentFactory,
            IXmlImportValidationService xmlValidationService,
            IXmlImportFileArchivingService xmlArchivingService,
            IBusinessCalendarService businessCalendarService,
            ISftpSessionFactory sftpSessionFactory,
            ISftpTransferService sftpTransferService,
            IMessageApiClient apiMessage,
            ILogService logService,
            IFileArchiveService fileArchiveService,
            IEdiRecupUidService recupUidService,
            EdiSalarieXmlMapper salarieXmlMapper,
            EdiFinancialImportService financialImportService)
        {
            _config = config;
            _contextImportEDI = contextImportEDI;
            _contextSorAkto = contextSorAkto;
            _contextReferentiel = contextReferentiel;
            _xmlDocumentFactory = xmlDocumentFactory;
            _xmlValidationService = xmlValidationService;
            _xmlArchivingService = xmlArchivingService;
            _businessCalendarService = businessCalendarService;
            _sftpSessionFactory = sftpSessionFactory;
            _sftpTransferService = sftpTransferService;
            _apiMessage = apiMessage;
            _logService = logService;
            _fileArchiveService = fileArchiveService;
            _recupUidService = recupUidService;
            _salarieXmlMapper = salarieXmlMapper;
            _financialImportService = financialImportService;
        }
        #endregion

        #region Methodes
        /// <summary>
        /// Parcourir tous les répetroires du serveux sftp et envoyer les données à SOR
        /// </summary>
        public bool ImportEDIFichiersXML(NomEtapeEnum nomEtape)
        {
            var sftp = _sftpSessionFactory.CreateSession();
            _sftpSession = sftp;
            try
            {
                sftp.Connect();
                string Exp_Ett = "";
                string Exp_ChemRep = "";
                string Exp_ChemRepRetour = "";
                string sCheminFichiersZip = "";
                string Exp_FicDonnees = "";

                bool bErreur = false;
                bool bAuMoinsUnFichierTraite = false;
                bool bExistRepertoireTraite = false;
                bool bExistZip = false;
                LogEdiImportFichier? lOG_EDI_IMPORT_FICHIER;
                Dictionary<string, List<string>> zipFiles = new Dictionary<string, List<string>>();

                tRANSCODAGE_CSPs = _contextImportEDI.TranscodageCsps.ToList();
                tRANSCODAGE_NATURECONTRATs = _contextImportEDI.TranscodageNaturecontrats.ToList();
                tRANSCODAGE_MODALITEPEDAGOGIQUEs = _contextImportEDI.TranscodageModalitepedagogiques.ToList();
                tRANSCODAGE_TYPEFORMATIONS = _contextImportEDI.TranscodageTypeformations.ToList();
                tRANSCODAGE_OBJECTIFOFs = _contextImportEDI.TranscodageObjectifofs.ToList();
                tRANSCODAGE_OBJECTIFFORMATIONs = _contextImportEDI.TranscodageObjectifformations.ToList();
                tRANSCODAGE_NIVEAUCERTIFICATIONs = _contextImportEDI.TranscodageNiveaucertifications.ToList();
                transcodageTypeQualifications = _contextImportEDI.TranscodageTypeQualifications.ToList();
                transcodageOfInactifs = _contextImportEDI.TranscodageOfInactifs.ToList();
                List<CheminSftp> listeChemins = _contextImportEDI.CheminSftps.Where(x => x.IndActif.HasValue && x.IndActif.Value).ToList();

                if (listeChemins.Any())
                {
                    bExistRepertoireTraite = true;

                    foreach (CheminSftp chemin in listeChemins)
                    {
                        #region Récupération du paramétrage pour chaque ETT

                        Exp_Ett = chemin.Ett ?? "";
                        Exp_ChemRep = chemin.CheminRepertoire ?? "";
                        Exp_FicDonnees = chemin.TypeFichier ?? "";
                        Exp_ChemRepRetour = chemin.CheminRetour ?? "";


                        #endregion Récupération du paramétrage pour chaque ETT


                        List<Core.Models.SftpFileEntry> fichiers = new List<Core.Models.SftpFileEntry>();
                        
                        bExistZip = false;

                        fichiers = sftp.ListDirectory(Exp_ChemRep).Where(e => !e.IsDirectory).ToList();
                        sCheminFichiersZip = _config.GetValue<string>("CheminReseau:CheminFichiersZip") ?? string.Empty;
                        // Récupérer les fichiers xml dans les fichiers zip | formatter les fichiers zip interne en xml
                        foreach (var fileToDecompress in fichiers.Where(f => f.Name.EndsWith("zip")))
                        {
                            bExistZip = true;
                            zipFiles.Add(fileToDecompress.Name, new List<string>()); // Utilisé pour re-compresser l'ensemble des logs à la fin du traitement

                            // Télécharger & Décompresser le fichier zip en local

                            if (sCheminFichiersZip != null && !Directory.Exists(sCheminFichiersZip))
                                Directory.CreateDirectory(sCheminFichiersZip);
                            if (string.IsNullOrWhiteSpace(sCheminFichiersZip))
                            {
                                throw new InvalidOperationException("CheminReseau:CheminFichiersZip est obligatoire pour traiter les archives.");
                            }
                            using (FileStream fileStream = System.IO.File.Create(sCheminFichiersZip + "\\" + fileToDecompress.Name))
                            {
                                sftp.DownloadFile(fileToDecompress.FullName, fileStream);
                            }

                            // Initialisation du dossier d'extraction
                            string extractPath = sCheminFichiersZip + "\\Extract\\";
                            try
                            {
                                if (Directory.Exists(extractPath))
                                    Directory.Delete(extractPath, true);
                                Directory.CreateDirectory(extractPath);
                            }
                            catch (Exception e)
                            {
                                _logService.WriteLog("Bef: Init extract Path " + extractPath + " Erreur - " + e, false);
                            }
                            ZipFile.ExtractToDirectory(Path.GetFullPath(sCheminFichiersZip + "\\" + fileToDecompress.Name), Path.GetFullPath(extractPath));
                            Console.WriteLine("Decompressed: {0}", fileToDecompress.Name);

                            // Formatter les fichiers zip interne en xml & Charger les fichiers xml dans le répertoire d'import
                            DirectoryInfo oIoDir = new System.IO.DirectoryInfo(extractPath);
                            if (oIoDir.Exists)
                            {
                                foreach (System.IO.FileInfo DecompressedFile in oIoDir.GetFiles())
                                {
                                    if (DecompressedFile.Extension.ToLower().Equals(".xml") || DecompressedFile.Extension.ToLower().Equals(".zip"))
                                    {
                                        zipFiles[fileToDecompress.Name].Add(DecompressedFile.Name);
                                        using (FileStream fileStream = DecompressedFile.OpenRead())
                                        {
                                            sftp.UploadFile(fileStream, Exp_ChemRep + '/' + DecompressedFile.Name.Replace(".zip", ".xml"));
                                        }
                                        while (!sftp.Exists(Exp_ChemRep + '/' + DecompressedFile.Name.Replace(".zip", ".xml"))) ;
                                        Console.WriteLine("Fichier extrait: {0}", DecompressedFile.Name.Replace(".zip", ".xml"));
                                    }
                                }
                            }
                            else
                            {
                                _logService.WriteLog("Le répertoire " + extractPath + "n'existe pas (aucun fichier dans le zip " + fileToDecompress.Name + ")", false);
                            }

                            // On archive le fichier zip décompresse
                            string sCheminFTPDestinationArchivage = Exp_ChemRep + "/"
                                        + DateTime.Today.Year.ToString()
                                        + DateTime.Today.Month.ToString("00")
                                        + DateTime.Today.Day.ToString("00") + "/";

                            if (!sftp.Exists(sCheminFTPDestinationArchivage))
                                sftp.CreateDirectory(sCheminFTPDestinationArchivage);
                            sftp.MoveFile(fileToDecompress.FullName, sCheminFTPDestinationArchivage + fileToDecompress.Name);


                            // On recharge la liste des fichiers pour intégrer les xml extraits
                            fichiers = sftp.ListDirectory(Exp_ChemRep).Where(e => !e.IsDirectory).ToList();
                        }

                        // Supprime le répertoire local des fichiers décompressés
                        if (bExistZip && !string.IsNullOrWhiteSpace(sCheminFichiersZip))
                        {
                            try
                            {
                                Directory.Delete(sCheminFichiersZip, true);
                            }
                            catch (Exception e)
                            {
                                _logService.WriteLog("Bef: Path " + sCheminFichiersZip + " Erreur - " + e, false);
                            }
                        }

                        // Boucle sur les fichiers du répertoire actif
                        foreach (var sFileFTP in fichiers.Where(x => !x.Name.Contains("Etablissement_Groupe_")
                        && x.Name.Contains("998823504_ADECCO_Dossier_Cpi_20260624102135_3.xml")))
                        {                            
                            string sFileNameFTP = sFileFTP.Name;
                            if (!File.Exists(_config.GetValue<string>("CheminReseau:CheminFichiersOfInactif") + "\\" + sFileNameFTP.ToLower().Replace("xml", "txt")))
                            {
                                if (sFileNameFTP.EndsWith(".xml"))
                                {
                                    string? filePath = Exp_ChemRep;

                                    if (filePath != null && !filePath.EndsWith("/"))
                                    {
                                        filePath += "/";
                                    }
                                    filePath += sFileNameFTP;
                                    //vérifie si le fichier a été déjà traité 



                                    if (!((nomEtape == NomEtapeEnum.ImportDossier
                                        && _contextImportEDI.LogEdiImportFichiers
                                            .Join(
                                                _contextImportEDI.LogEdiImportEtapes,
                                                fich => fich.Id,
                                                etp => etp.IdImportFichier,
                                                (fich, etp) => new { fich, etp }
                                            )
                                            .Any(x => x.etp.NomEtape == NomEtapeEnum.ImportDossier.ToString()
                                                      && x.etp.StatutEtape == StatutEtapeEnum.Completed.ToString()
                                                      && x.fich.NomFichier == filePath))
                                         || (nomEtape == NomEtapeEnum.ImportDR
                                        && _contextImportEDI.EdiDossiers
                                            .Where(x => x.NomFichier == filePath)
                                            .All(x => !string.IsNullOrEmpty(x.UidCodeDr)))))
                                    {
                                        bErreur = false;
                                        _logService.WriteLog("Analyse du fichier : " + sFileNameFTP);

                                        if (nomEtape == NomEtapeEnum.ImportDossier)
                                        {
                                            if(!_contextImportEDI.LogEdiImportFichiers.Any(x => x.NomFichier == filePath))
                                            {
                                                if (!_xmlValidationService.ValidateXmlFTP(sftp, filePath, sFileNameFTP, "Reception"))
                                                {
                                                    bErreur = true;
                                                }
                                                lOG_EDI_IMPORT_FICHIER = new LogEdiImportFichier
                                                {
                                                    NomFichier = filePath,
                                                    DateCreation = DateTime.Now,
                                                    IndFichierValide = !bErreur
                                                };
                                                lOG_EDI_IMPORT_FICHIER.LogEdiImportEtapes.Add(new LogEdiImportEtape
                                                {
                                                    NomEtape = NomEtapeEnum.ValidationFichier.ToString(),
                                                    DateCreation = DateTime.Now,
                                                    StatutEtape = bErreur ? StatutEtapeEnum.Failed.ToString() : StatutEtapeEnum.Completed.ToString()
                                                });
                                                _contextImportEDI.Add(lOG_EDI_IMPORT_FICHIER);
                                                _contextImportEDI.SaveChanges();
                                            }
                                            else
                                            {
                                                lOG_EDI_IMPORT_FICHIER = _contextImportEDI.LogEdiImportFichiers.FirstOrDefault(x => x.NomFichier == filePath);
                                            }
                                        }
                                        else
                                        {
                                            lOG_EDI_IMPORT_FICHIER = _contextImportEDI.LogEdiImportFichiers.FirstOrDefault(x => x.NomFichier == filePath);
                                        }
                                        // Lit le fichier XML et l'intègre dans Sor
                                        if (nomEtape == NomEtapeEnum.ImportDossier || _contextImportEDI.EdiDossiers.Any(x => x.NomFichier == filePath))
                                        {
                                            this.ReadXmlEnregistrementFTP(nomEtape, filePath, sFileNameFTP, Exp_Ett, bErreur, "log", lOG_EDI_IMPORT_FICHIER);
                                        }
                                        bAuMoinsUnFichierTraite = true;
                                    }                                   
                                }
                            }                            
                        }
                        if (bExistZip)
                        {
                            // Initialisation du répertoire local de travail
                            string zipPathTmp = sCheminFichiersZip;
                            if (!Directory.Exists(zipPathTmp))
                                Directory.CreateDirectory(zipPathTmp);

                            foreach (KeyValuePair<string, List<string>> zip in zipFiles)
                            {
                                //Créer un zip local contenant l'ensemble des retours des fichiers xml inclue dans le zip initial
                                using (ZipArchive s = ZipFile.Open(zipPathTmp + "\\LOG_" + zip.Key, ZipArchiveMode.Create))
                                {
                                    List<Core.Models.SftpFileEntry> returnList = sftp.ListDirectory(Exp_ChemRepRetour).Where(e => !e.IsDirectory).ToList();

                                    foreach (string file in returnList.Select(e => e.FullName))
                                    {
                                        // S'il existe un fichier de log correspondant à un fichier dézippé
                                        if (zip.Value.Exists(e => e.Contains(Path.GetFileNameWithoutExtension(file))))
                                        {
                                            // Ajout du fichier de log à l'archive
                                            ZipArchiveEntry entry = s.CreateEntry(Path.GetFileName(file), CompressionLevel.Fastest);

                                            using (Stream stream = entry.Open())
                                            {
                                                using (Stream fs = sftp.OpenRead(file))
                                                {
                                                    fs.CopyTo(stream);
                                                }
                                            }
                                            // Suppression du fichier de log du répertoire de sortie
                                            sftp.DeleteFile(file);
                                        }
                                    }
                                    s.Dispose();

                                    // Déposer l'archive dans le répertoire de sortie
                                    using (FileStream fileStream = new FileStream(zipPathTmp + "\\LOG_" + zip.Key, FileMode.Open))
                                    {
                                        sftp.UploadFile(fileStream, Exp_ChemRepRetour + '/' + "LOG_" + zip.Key);
                                    }
                                    while (!sftp.Exists(Exp_ChemRepRetour + '/' + "LOG_" + zip.Key)) ;
                                    Console.WriteLine("Fichier zip {0} créé et déposé dans le répertoire de sortie", "LOG_" + zip.Key);
                                }
                            }

                            // On supprime le dossier temporaire contenant les Zips
                            try
                            {
                                Directory.Delete(zipPathTmp, true);
                            }
                            catch (Exception e)
                            {
                                _logService.WriteLog("Bef: Path " + zipPathTmp + " Erreur - " + e, false);
                            }
                        }

                      
                    }
                    sftp.Disconnect();
                    if (!bAuMoinsUnFichierTraite)
                    {
                        _logService.WriteLog("Aucun fichier à traiter", false);
                    }
                }

                if (!bExistRepertoireTraite)
                {
                    _logService.WriteLog("Aucun répertoire à traiter", false);
                }
            }
            catch (Exception exc)
            {
                _logService.WriteLog("KO" + " : " + exc.Message + ((null != exc.StackTrace) ? ("\n" + exc.StackTrace) : ""), false);
                return false;
            }
            finally
            {
                _sftpSession = null;
                sftp.Dispose();
            }
            return true;

        }
        /// <summary>
        /// Lit le fichier
        /// </summary>
        /// <param name="sFileFullName">Chemin complet du fichier</param>
        /// <param name="sFileName">Nom du fichier</param>
        public bool ReadXmlEnregistrementFTP(NomEtapeEnum nomEtape, string sCheminFTP, string sFileName, string adherent, bool bErreur, string extentionFichierRetour, LogEdiImportFichier? lOG_EDI_IMPORT_FICHIER)
        {
            bool bContinuerTraitement = true;
            string siretEtabPpal = "";
            string sirenEmetteur = "";
            SiretEtablissementDto? siretAdhDto = null, siretOfDto = null;
          
            var sftp = _sftpSession;
            if (sftp is null)
            {
                _logService.WriteLog("Aucune session SFTP active pour lire le fichier.");
                return false;
            }

            var txtTmp = sftp.OpenText(sCheminFTP);

            XmlTextReader LireXml = new XmlTextReader(txtTmp);
            XmlElement? Contenu = null;
            XmlDocument XdocOutput = new XmlDocument();
            XmlDocument XdocInput = new XmlDocument();
            XmlNode? Xnode = null, nodeSirenEmetteur = null;
            XmlNodeList? XNodeObjets = null;
            string msFichierGenere = "";
            string cheminRepRetourFTP = _config.GetValue<string>("CheminReseau:cheminRepRetourFTP") ?? "";

            try
            {
                if (nomEtape == NomEtapeEnum.ImportDossier)
                {

                    if(lOG_EDI_IMPORT_FICHIER != null)
                    {
                        LogEdiImportEtape lOG_EDI_IMPORT_ETAPE = new LogEdiImportEtape
                        {
                            DateCreation = DateTime.Now,
                            NomEtape = NomEtapeEnum.CreationLogRetour.ToString()
                        };
                        // Création du fichier XML de retour
                        if (!_xmlDocumentFactory.CreateXmlReturn(XdocOutput, ref Contenu, sFileName, ref msFichierGenere, cheminRepRetourFTP,
                            extentionFichierRetour, false))
                        {
                            _logService.WriteLog("Problème à la création du fichier XML retour");
                            lOG_EDI_IMPORT_ETAPE.StatutEtape = StatutEtapeEnum.Failed.ToString();
                        }
                        else
                        {
                            lOG_EDI_IMPORT_ETAPE.StatutEtape = StatutEtapeEnum.Completed.ToString();
                        }
                        lOG_EDI_IMPORT_FICHIER.LogEdiImportEtapes.Add(lOG_EDI_IMPORT_ETAPE);
                        _contextImportEDI.SaveChanges();
                    }
                   

                    XmlElement ErreurImport = XdocOutput.CreateElement(LoggingTags.ErreurImport);
                    string sVal = "";
                    if (bErreur)
                    {
                        sVal = "Le fichier " + sFileName + " n'a pas été validé";
                        _logService.WriteLog(sVal);

                        // Crée la balise erreur
                        if (Contenu is null || !_xmlDocumentFactory.CreerElementXML(XdocOutput, Contenu, ErreurImport, false, sVal))
                        {
                            _logService.WriteLog("Erreur à l'ajout dans le fichier XML");
                        }
                        XdocOutput.Save(msFichierGenere);
                        _sftpTransferService.UploadFile(msFichierGenere, sCheminFTP);
                        /* Gestion du fichier lu */
                        // Archivage du fichier lu
                        LireXml.Close();
                        _xmlArchivingService.ArchiverFichierCourant(sCheminFTP);
                        bContinuerTraitement = false;
                    }
                    else
                    {
                        if (Contenu is null || !_xmlDocumentFactory.CreerElementXML(XdocOutput, Contenu, ErreurImport, false, sVal))
                        {
                            _logService.WriteLog("Erreur à l'ajout dans le fichier XML");
                        }
                    }
                }
                _logService.WriteLog("Importation du fichier : " + sFileName);
                XdocInput.Load(LireXml);
                Xnode = XdocInput.DocumentElement;
                if (Xnode is null)
                {
                    throw new InvalidDataException($"Le fichier {sFileName} ne contient pas d'élément XML racine.");
                }

                nodeSirenEmetteur = Xnode.SelectSingleNode("//" + EnvelopeXmlTag.Emetteur.ToTagName());
                XNodeObjets = Xnode.SelectNodes("//" + FileTypeTag.Objet.ToTagName());               
               
                if (nomEtape == NomEtapeEnum.ImportDossier)
                {
                    sirenEmetteur = nodeSirenEmetteur != null ? nodeSirenEmetteur.InnerText : "";
                    var adherentNodes = Xnode.SelectNodes("//.//Adherent");
                    var siretAdherentNodes = Xnode.SelectNodes("//.//Adherent//SiretEtt");
                    if (adherentNodes != null
                        && adherentNodes.Count > 0 /*&& (Xnode.SelectNodes("//.//Adherent//Adresse") == null
                                                             || Xnode.SelectNodes("//.//Adherent//Adresse").Count == 0)*/
                                                             && siretAdherentNodes != null)

                    {
                        siretAdhDto = GetSiretEtablissementDto(siretAdherentNodes.Cast<XmlNode>().Select(node => node.InnerText).Distinct().ToList(), NatureEtablissementEnum.Adherent);
                        if (siretAdhDto != null && siretAdhDto.AdressesNouveauxSirets!=null && siretAdhDto.AdressesNouveauxSirets.Any(x => x.Value == null))
                        {
                            siretEtabPpal = (from adh in _contextSorAkto.AdhEtablissements
                                             join ent in _contextSorAkto.AdhEntreprises on adh.IdEntreprise equals ent.Id
                                             where ent.Siren == sirenEmetteur && adh.Principal
                                             select ent.Siren + adh.Nic).FirstOrDefault() ?? "";
                        }
                    }
                    var prestataireNodes = Xnode.SelectNodes("//.//Prestataire");
                    var siretPrestataireNodes = Xnode.SelectNodes("//.//Prestataire//SiretPrestataire");
                    if (prestataireNodes != null && prestataireNodes.Count > 0
                                                             && siretPrestataireNodes != null)

                    {
                        siretOfDto = GetSiretEtablissementDto(siretPrestataireNodes.Cast<XmlNode>().Select(node => node.InnerText).Distinct().ToList(), NatureEtablissementEnum.OF);
                      
                        var siretInactifsKnown = _contextImportEDI.TranscodageOfInactifs
                        .Select(x => x.OfInactif)
                        .ToList();

                        if (siretOfDto.InactifEtablissements.Any(x => !x.StartsWith("509432902") && !siretInactifsKnown.Contains(x)))
                        {
                            bContinuerTraitement = false;
                            string filePath = _config.GetValue<string>("CheminReseau:CheminFichiersOfInactif") ?? string.Empty;
                            System.IO.File.WriteAllLines(filePath + "\\" + sFileName.Replace("xml", "txt"), siretOfDto.InactifEtablissements);
                        }                       
                    }
                }

                if (bContinuerTraitement)
                {
                    if (Xnode != null && Xnode.HasChildNodes)
                    {


                        if (null != XNodeObjets && XNodeObjets.Count > 0)
                        {
                            //	ETAPE 1 
                            foreach (XmlNode nodeObjet in XNodeObjets)
                            {
                                XmlNode? xmlNodeImport = nodeObjet.SelectSingleNode(".//" + FileTypeTag.ObjetImport.ToTagName());

                                //	ETAPE 2s
                                XmlNodeList? xmlNodeDossier = null;
                                string sTypeDossier = xmlNodeImport != null ? xmlNodeImport.InnerText : "";

                                if (null != sTypeDossier)
                                {
                                    switch (sTypeDossier)
                                    {
                                        case var __caseTag when __caseTag == FileTypeTag.DossierPlan.ToTagName(): xmlNodeDossier = nodeObjet.SelectNodes(".//" + FileTypeTag.DossierPlan.ToTagName()); break;
                                        case var __caseTag when __caseTag == FileTypeTag.DossierFpe.ToTagName(): xmlNodeDossier = nodeObjet.SelectNodes(".//" + FileTypeTag.DossierFpe.ToTagName()); break;
                                        case var __caseTag when __caseTag == FileTypeTag.DossierFspiCdii.ToTagName(): xmlNodeDossier = nodeObjet.SelectNodes(".//" + FileTypeTag.DossierFspiCdii.ToTagName()); break;
                                        case var __caseTag when __caseTag == FileTypeTag.DossierPro.ToTagName(): xmlNodeDossier = nodeObjet.SelectNodes(".//" + FileTypeTag.DossierPro.ToTagName()); break;
                                        case var __caseTag when __caseTag == FileTypeTag.DossierCdpi.ToTagName(): xmlNodeDossier = nodeObjet.SelectNodes(".//" + FileTypeTag.DossierCdpi.ToTagName()); break;
                                        case var __caseTag when __caseTag == FileTypeTag.DossierCipi.ToTagName(): xmlNodeDossier = nodeObjet.SelectNodes(".//" + FileTypeTag.DossierCipi.ToTagName()); break;
                                        default: xmlNodeDossier = nodeObjet.SelectNodes(".//" + sTypeDossier); break;
                                    }
                                    if (xmlNodeDossier != null)
                                    {
                                        foreach (XmlNode doss in xmlNodeDossier)
                                        {
                                            if (nomEtape == NomEtapeEnum.ImportDossier)
                                            {
                                                if (sTypeDossier == FileTypeTag.DossierPlan.ToTagName() || sTypeDossier == FileTypeTag.DossierFpe.ToTagName() || sTypeDossier == FileTypeTag.DossierFspiCdii.ToTagName())
                                                {                                                   
                                                    if (!this.LireEtIntegrerAF(doss, siretAdhDto, siretEtabPpal, sTypeDossier, adherent, sFileName, sCheminFTP, ref sirenEmetteur))
                                                    {
                                                        _logService.WriteLog("KO : LireEtIntegrerAF");
                                                    }
                                                }
                                                else if (sTypeDossier == FileTypeTag.DossierPro.ToTagName() || sTypeDossier == FileTypeTag.DossierCipi.ToTagName() || sTypeDossier == FileTypeTag.DossierCdpi.ToTagName())
                                                {
                                                    if (!this.LireEtIntegrerATP(doss, sTypeDossier, sCheminFTP, ref sirenEmetteur))
                                                    {
                                                        _logService.WriteLog("KO : LireEtIntegrerATP");
                                                    }
                                                }
                                                else //cas où le type du dossier n'est pas éligible
                                                {
                                                    if (!this.GererFichierEnAnomalie(doss, sTypeDossier, sCheminFTP, XdocInput, ref sirenEmetteur))
                                                    {
                                                        _logService.WriteLog("KO : LireEtIntegrerATP");
                                                    }

                                                }
                                            }
                                            else if (nomEtape == NomEtapeEnum.ImportDR &&
                                                (sTypeDossier == FileTypeTag.DossierPlan.ToTagName() || sTypeDossier == FileTypeTag.DossierFpe.ToTagName() || sTypeDossier == FileTypeTag.DossierFspiCdii.ToTagName()))
                                            {
                                                if (!this.LireEtIntegrerDR(doss, sTypeDossier, sFileName, sCheminFTP))
                                                {
                                                    _logService.WriteLog("KO : LireEtIntegrerDR");
                                                }
                                            }
                                            Thread.Sleep(4000);
                                        }
                                    }
                                }

                            }
                        }
                        if (bContinuerTraitement)
                        {
                            if (nomEtape == NomEtapeEnum.ImportDossier && lOG_EDI_IMPORT_FICHIER !=null )
                            {
                                lOG_EDI_IMPORT_FICHIER.LogEdiImportEtapes.Add
                                (new LogEdiImportEtape
                                {
                                    DateCreation = DateTime.Now,
                                    NomEtape = NomEtapeEnum.ImportDossier.ToString(),
                                    StatutEtape = StatutEtapeEnum.Completed.ToString()
                                });
                                //Ecrire le schéma Xml
                                if (null != XdocOutput)
                                {
                                    XmlNode? nodeEmetteur = XdocOutput.SelectSingleNode("//" + EnvelopeXmlTag.Emetteur.ToTagName());

                                    if (null != nodeEmetteur)
                                        nodeEmetteur.InnerText = sirenEmetteur;

                                    XdocOutput.Save(msFichierGenere);
                                    _fileArchiveService.BackupFile(msFichierGenere, _config.GetValue<string>("CheminReseau:CheminFichiersXMLArchive"));
                                    _logService.WriteLog("Fichier de retour créé pour : " + sFileName);
                                }
                                LireXml.Close();
                            }
                            else if (nomEtape == NomEtapeEnum.ImportDR && lOG_EDI_IMPORT_FICHIER != null)
                            {
                                lOG_EDI_IMPORT_FICHIER.LogEdiImportEtapes.Add
                                (new LogEdiImportEtape
                                {
                                    DateCreation = DateTime.Now,
                                    NomEtape = NomEtapeEnum.ImportDR.ToString(),
                                    StatutEtape = StatutEtapeEnum.Completed.ToString()
                                });
                            }
                            if (lOG_EDI_IMPORT_FICHIER != null)
                            {
                                _contextImportEDI.Update(lOG_EDI_IMPORT_FICHIER);
                                _contextImportEDI.SaveChanges();

                            }

                        }
                    }
                }
            }
            catch (Exception exc)
            {
                _logService.WriteLog("KO" + " : " + exc.Message + ((null != exc.StackTrace) ? ("\n" + exc.StackTrace) : ""), false);
                bContinuerTraitement = false;
            }
            finally
            {
                txtTmp.Dispose();
                LireXml.Close();
            }
            return bContinuerTraitement;
        }


        /// <summary>
        /// Lit et intègre unitairement un dossier 
        /// </summary>
        /// <param name="dossierSor"></param>
        private bool LireEtIntegrerAF(XmlNode nodePec, SiretEtablissementDto? siretAdhDto, string siretEtabPpal, string typeDossier, string adherent, string sFileName, string sftpChemin, ref string sirenEmetteur)
        {
            try
            {
                ActionFormationDto actionFormation;
                Employeur? employeur = null;
                string? sMessage;
                string typeDossierStagiaire = "";
                string sRefEtt = "";
                string? uid = null;

                XmlNode? XNodeReferenceEtt = nodePec.SelectSingleNode(DossierXmlTag.ReferenceEtt.ToTagName());               
                if (XNodeReferenceEtt is null)
                {
                    _logService.WriteLog($"Référence ETT absente dans le dossier {sFileName}.");
                    return false;
                }

                if (_contextImportEDI.EdiDossiers.Any(x => x.RefDossierEtt == XNodeReferenceEtt.InnerText
                                                    && x.TypeDossier == typeDossier && x.NomFichier != null && x.NomFichier.Contains(sFileName)
                                                    && !string.IsNullOrEmpty(x.UidCode)))
                {
                    return true;
                }
                #region Récupèration des valeurs par transmition

                // Récupération des valeurs via Xpath
                #region MetierAF
                XmlNode?
                    XNodeDuree = nodePec.SelectSingleNode(DossierXmlTag.DureeD.ToTagName()),
                    XNodeTypFormation = nodePec.SelectSingleNode(DossierXmlTag.TypFormation.ToTagName()),
                    XNodeDateDebut = nodePec.SelectSingleNode(DossierXmlTag.DateDebut.ToTagName()),
                    XNodeDateFin = nodePec.SelectSingleNode(DossierXmlTag.DateFin.ToTagName()),
                    XNodeIntitForm = nodePec.SelectSingleNode(DossierXmlTag.IntituleFormation.ToTagName()),
                    XNodeIndFacDir = nodePec.SelectSingleNode(DossierXmlTag.IndFactureDirecte.ToTagName()),
                    XNodeRegimeTVA = nodePec.SelectSingleNode(DossierXmlTag.RegimeTvaOf.ToTagName()),
                    XNodeMtCpFormD = nodePec.SelectSingleNode(DossierXmlTag.MtCpFormationD.ToTagName()),
                    XNodeMtFraisFormD = nodePec.SelectSingleNode(DossierXmlTag.MtFraisFormateurD.ToTagName()),
                    XNodeMtFraisDiversD = nodePec.SelectSingleNode(DossierXmlTag.MtFraisDiversD.ToTagName()),
                    XNodeMtSalaireFormateur = nodePec.SelectSingleNode(DossierXmlTag.MtSalaireFormateurD.ToTagName()),
                    XNodeCommentaireD = nodePec.SelectSingleNode(DossierXmlTag.CommentaireD.ToTagName()),
                    XNodeModalitePedagogique = nodePec.SelectSingleNode(DossierXmlTag.ModalitePedagogique.ToTagName()),
                    XNodeTypeFormation = nodePec.SelectSingleNode(DossierXmlTag.TypeFormation.ToTagName()),
                    XNodeDureeFOAD = nodePec.SelectSingleNode(DossierXmlTag.DureeFOAD.ToTagName()),
                    XNodeQualificationVisee = nodePec.SelectSingleNode(DossierXmlTag.QualificationVisee.ToTagName()),
                    XNodeCertifiant = nodePec.SelectSingleNode(DossierXmlTag.Certifiant.ToTagName()),
                    XNodeRNCP = nodePec.SelectSingleNode(DossierXmlTag.RNCP.ToTagName()),
                    XNodeFormacode = nodePec.SelectSingleNode(DossierXmlTag.Formacode.ToTagName()),
                    XNodeDomaine = nodePec.SelectSingleNode(DossierXmlTag.Domaine.ToTagName()),
                    XNodeNiveauVise = nodePec.SelectSingleNode(DossierXmlTag.NiveauVise.ToTagName()),
                    XNodeObjectifOf = nodePec.SelectSingleNode(DossierXmlTag.ObjectifOf.ToTagName()),
                    XNodeObjectifFormation = nodePec.SelectSingleNode(DossierXmlTag.ObjectifFormation.ToTagName());
                #endregion MetierAF

                #region Adresse Lieu de formation
                XmlNode? XNodeAdresseLF = nodePec.SelectSingleNode(PrestataireXmlTag.AdresseLieuFormation.ToTagName());
                XmlNode? XNodeCplAdr1LF = XNodeAdresseLF?.SelectSingleNode(AdresseXmlTag.CplAdr1.ToTagName()),
                    XNodeCplAdr2LF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(AdresseXmlTag.CplAdr2.ToTagName()) : null,
                    XNodeNumVoieLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(AdresseXmlTag.NumVoie.ToTagName()) : null,
                    XNodeBisTerLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(AdresseXmlTag.BisTer.ToTagName()) : null,
                    XNodeTypeVoieLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(AdresseXmlTag.TypVoie.ToTagName()) : null,
                    XNodeNomVoieLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(AdresseXmlTag.NomVoie.ToTagName()) : null,
                    XNodeCPLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(AdresseXmlTag.CP.ToTagName()) : null,
                    XNodeVilleLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(AdresseXmlTag.Ville.ToTagName()) : null,
                    XNodePaysLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(AdresseXmlTag.Pays.ToTagName()) : null,
                    XNodeMentionPartLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(AdresseXmlTag.MentionPart.ToTagName()) : null,
                    XNodeLocalisationLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(AdresseXmlTag.Localisation.ToTagName()) : null,
                    XNodeCommentaireLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(AdresseXmlTag.CommentaireA.ToTagName()) : null;
                #endregion Adresse (Prestataire)

                #region Adhérent
                XmlNode? XNodeAdherent = nodePec.SelectSingleNode(DossierXmlTag.Adherent.ToTagName());
                if (XNodeAdherent == null)
                    _logService.WriteLog("KO : La balise Adhérent est absente dans le fichier " + sFileName);
                XmlNode? XNodeSiretA = (null != XNodeAdherent) ? XNodeAdherent.SelectSingleNode(AdherentXmlTag.SiretA.ToTagName()) : null;
                #endregion Adhérent                

                #region Contact
                XmlNode? XNodeContact = nodePec.SelectSingleNode(DossierXmlTag.Contact.ToTagName());
                XmlNode? XNodeNomC = (null != XNodeContact) ? XNodeContact.SelectSingleNode(ContactXmlTag.NomC.ToTagName()) : null;
                XmlNode? XNodePrenomC = (null != XNodeContact) ? XNodeContact.SelectSingleNode(ContactXmlTag.PrenomC.ToTagName()) : null;
                XmlNode? XNodeMail = (null != XNodeContact) ? XNodeContact.SelectSingleNode(ContactXmlTag.Mail.ToTagName()) : null;
                XmlNode? XNodeCiviliteC = (null != XNodeContact) ? XNodeContact.SelectSingleNode(ContactXmlTag.CiviliteC.ToTagName()) : null;
                #endregion Contact

                #region Adresse (ETT)
                XmlNode? XNodeAdresseA = (null != XNodeAdherent) ? XNodeAdherent.SelectSingleNode(AdherentXmlTag.AdresseA.ToTagName()) : null;
                XmlNode? XNodeCplAdr1E = null,
                    XNodeCplAdr2E = null,
                    XNodeNumVoieE = null,
                    XNodeBisTerE = null,
                    XNodeTypeVoieE = null,
                    XNodeNomVoieE = null,
                    XNodeCPE = null,
                    XNodeVilleE = null,
                    XNodePaysE = null,
                    XNodeMentionPartE = null,
                    XNodeLocalisationE = null,
                    XNodeCommentaireAE = null;
                if (XNodeAdresseA != null)
                {
                    XNodeCplAdr1E = XNodeAdresseA.SelectSingleNode(AdresseXmlTag.CplAdr1.ToTagName());
                    XNodeCplAdr2E = XNodeAdresseA.SelectSingleNode(AdresseXmlTag.CplAdr2.ToTagName());
                    XNodeNumVoieE = XNodeAdresseA.SelectSingleNode(AdresseXmlTag.NumVoie.ToTagName());
                    XNodeBisTerE = XNodeAdresseA.SelectSingleNode(AdresseXmlTag.BisTer.ToTagName());
                    XNodeTypeVoieE = XNodeAdresseA.SelectSingleNode(AdresseXmlTag.TypVoie.ToTagName());
                    XNodeNomVoieE = XNodeAdresseA.SelectSingleNode(AdresseXmlTag.NomVoie.ToTagName());
                    XNodeCPE = XNodeAdresseA.SelectSingleNode(AdresseXmlTag.CP.ToTagName());
                    XNodeVilleE = XNodeAdresseA.SelectSingleNode(AdresseXmlTag.Ville.ToTagName());
                    XNodePaysE = XNodeAdresseA.SelectSingleNode(AdresseXmlTag.Pays.ToTagName());
                    XNodeMentionPartE = XNodeAdresseA.SelectSingleNode(AdresseXmlTag.MentionPart.ToTagName());
                    XNodeLocalisationE = XNodeAdresseA.SelectSingleNode(AdresseXmlTag.Localisation.ToTagName());
                    XNodeCommentaireAE = XNodeAdresseA.SelectSingleNode(AdresseXmlTag.CommentaireA.ToTagName());
                }
                #endregion Adresse (ETT)

                #region Prestataire
                XmlNode? XNodePrestataire = nodePec.SelectSingleNode(DossierXmlTag.Prestataire.ToTagName());
                XmlNode? XNodeSiretP = XNodePrestataire?.SelectSingleNode(PrestataireXmlTag.SiretP.ToTagName());
                XmlNode? XNodeLibLong = XNodePrestataire?.SelectSingleNode(PrestataireXmlTag.LibLong.ToTagName());
                XmlNode? XNodeNomCommercial = XNodePrestataire?.SelectSingleNode(PrestataireXmlTag.NomCommercial.ToTagName());
                XmlNode? XNodeNumeroActivite = XNodePrestataire?.SelectSingleNode(PrestataireXmlTag.NumeroActivite.ToTagName());
                XmlNode? XNodeCommentaireP = XNodePrestataire?.SelectSingleNode(PrestataireXmlTag.CommentaireP.ToTagName());

                #endregion Prestataire

                #region Adresse (Prestataire)
                XmlNode? XNodeAdresseP = XNodePrestataire?.SelectSingleNode(PrestataireXmlTag.AdresseP.ToTagName());
                XmlNode? XNodeCplAdr1P = XNodeAdresseP?.SelectSingleNode(AdresseXmlTag.CplAdr1.ToTagName()),
                    XNodeCplAdr2P = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(AdresseXmlTag.CplAdr2.ToTagName()) : null,
                    XNodeNumVoieP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(AdresseXmlTag.NumVoie.ToTagName()) : null,
                    XNodeBisTerP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(AdresseXmlTag.BisTer.ToTagName()) : null,
                    XNodeTypeVoieP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(AdresseXmlTag.TypVoie.ToTagName()) : null,
                    XNodeNomVoieP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(AdresseXmlTag.NomVoie.ToTagName()) : null,
                    XNodeCPP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(AdresseXmlTag.CP.ToTagName()) : null,
                    XNodeVilleP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(AdresseXmlTag.Ville.ToTagName()) : null,
                    XNodePaysP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(AdresseXmlTag.Pays.ToTagName()) : null,
                    XNodeMentionPartP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(AdresseXmlTag.MentionPart.ToTagName()) : null,
                    XNodeLocalisationP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(AdresseXmlTag.Localisation.ToTagName()) : null,
                    XNodeCommentaireAP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(AdresseXmlTag.CommentaireA.ToTagName()) : null;
                #endregion Adresse (Prestataire)

                #region Stagiaire
                XmlNode? XNodeStagiaire = null;
                switch (typeDossier)
                {
                    case var __caseTag when __caseTag == FileTypeTag.DossierPlan.ToTagName():
                        XNodeStagiaire = nodePec.SelectSingleNode(DossierXmlTag.StagiairePec.ToTagName());
                        typeDossierStagiaire = DossierXmlTag.StagiairePec.ToTagName();
                        break;
                    case var __caseTag when __caseTag == FileTypeTag.DossierFpe.ToTagName():
                        XNodeStagiaire = nodePec.SelectSingleNode(DossierXmlTag.StagiaireFpe.ToTagName());
                        typeDossierStagiaire = DossierXmlTag.StagiaireFpe.ToTagName();
                        break;
                    case var __caseTag when __caseTag == FileTypeTag.DossierFspiCdii.ToTagName():
                        XNodeStagiaire = nodePec.SelectSingleNode(DossierXmlTag.StagiaireFspiCDII.ToTagName());
                        typeDossierStagiaire = DossierXmlTag.StagiaireFspiCDII.ToTagName();
                        break;
                    default: break;
                }
                if (XNodeStagiaire == null)
                {
                    _logService.WriteLog("KO : La balise Stagiaire est absente dans le fichier " + sFileName);
                    sRefEtt = XNodeReferenceEtt != null ? XNodeReferenceEtt.InnerText : "";
                    sMessage = "La balise Stagiaire est absente";
                }
                #endregion Stagiaire               

                // Alimentation des classes               

                #region stagiaires
                TypePublicEnum typePublic = TypePublicEnum.Interimaire;
                decimal dureeFormation = XNodeDuree != null ? decimal.Parse(XNodeDuree.InnerText.Replace(".", ",")) : 0;
                DateTime? dateDebut = XNodeDateDebut != null ? Convert.ToDateTime(XNodeDateDebut.InnerText) : null;
                DateTime? dateFin = XNodeDateFin != null ? Convert.ToDateTime(XNodeDateFin.InnerText) : null;
                List<Salarie> salaries = _salarieXmlMapper.GetListeStagiairesFromBalise(XNodeStagiaire, typeDossierStagiaire, dureeFormation, dateDebut ?? new DateTime(), dateFin ?? new DateTime(), ref typePublic, tRANSCODAGE_CSPs, tRANSCODAGE_NATURECONTRATs, tRANSCODAGE_NIVEAUCERTIFICATIONs);

                #region Frais salaries
                List<Frais> fraisPedagogiquesTousSalaries = salaries.SelectMany(x => x.FraisPedagogiques, (x, frais) => new { x, frais }).Select(x => x.frais).ToList();
                // si pas de CP dans les balises stagiaires, chercher au niveau du dossier
                if (fraisPedagogiquesTousSalaries.Sum(x => x.Montant) == 0)
                {
                    var montantCPDossier = XNodeMtCpFormD != null && XNodeMtCpFormD.InnerText != "" ? decimal.Parse(XNodeMtCpFormD.InnerText.Replace(".", ",")) : 0;
                    montantCPDossier += XNodeMtFraisFormD != null && XNodeMtFraisFormD.InnerText != "" ? decimal.Parse(XNodeMtFraisFormD.InnerText.Replace(".", ",")) : 0;
                    montantCPDossier += XNodeMtSalaireFormateur != null && XNodeMtSalaireFormateur.InnerText != "" ? decimal.Parse(XNodeMtSalaireFormateur.InnerText.Replace(".", ",")) : 0;
                    if (montantCPDossier > 0)
                    {
                        foreach (Salarie salarie in salaries)
                        {
                            if (salarie.FraisPedagogiques.Any())
                            {
                                salarie.FraisPedagogiques.First().Montant = montantCPDossier / salaries.Count();
                            }
                            else
                            {
                                salarie.FraisPedagogiques.Add(
                                    new Frais
                                    {
                                        ModeE = ModeFraisNatureEnum.Pedagogique,
                                        BaseCalculE = BaseCalculEnum.Montant,
                                        Montant = montantCPDossier / salaries.Count(),
                                        Quantite = 1,
                                        NatureE = NatureFraisEnum.Pedagogique
                                    });
                            }
                        }
                        fraisPedagogiquesTousSalaries = salaries.SelectMany(x => x.FraisPedagogiques, (x, frais) => new { x, frais }).Select(x => x.frais).ToList();
                    }
                }
                if (!salaries.Select(x => x.FraisAnnexesSalarie.Where(y => y.Montant > 0 && y.NatureE == NatureFraisEnum.Divers)).Any()
                    && XNodeMtFraisDiversD != null && !string.IsNullOrEmpty(XNodeMtFraisDiversD.InnerXml))
                {
                    var montantDiversDossier = decimal.Parse(XNodeMtFraisDiversD.InnerXml.Replace(".", ","));
                    if (montantDiversDossier > 0)
                    {
                        foreach (Salarie salarie in salaries)
                        {
                            if (salarie.FraisAnnexesSalarie.Any(x => x.NatureE == NatureFraisEnum.Divers))
                            {
                                salarie.FraisAnnexesSalarie.First(x => x.NatureE == NatureFraisEnum.Divers).Montant = montantDiversDossier / salaries.Count();
                            }
                            else
                            {
                                salarie.FraisAnnexesSalarie.Add(
                                    new Frais
                                    {
                                        ModeE = ModeFraisNatureEnum.Annexe,
                                        BaseCalculE = BaseCalculEnum.Montant,
                                        Montant = montantDiversDossier / salaries.Count(),
                                        Quantite = 1,
                                        NatureE = NatureFraisEnum.Divers
                                    });
                            }
                        }
                    }
                }
                List<Frais> fraisAnnexesTousSalaries = salaries.SelectMany(x => x.FraisAnnexesSalarie, (x, frais) => new { x, frais }).Select(x => x.frais).ToList();                
                #endregion Frais

                if (dureeFormation == 0)
                {
                    dureeFormation = salaries.Max(x => x.Duree ?? 0);
                }
                #endregion

                #region Adhérent
                if (XNodeSiretA != null)
                {                    
                    Adresse? adresseAdh = null;
                    EtablissementAdherent etablissementAdh;
                    Contact contact = new Contact
                    {
                        Nom = (XNodeNomC != null ? XNodeNomC.InnerText : "") + " ",
                        Prenom = (XNodePrenomC != null ? XNodePrenomC.InnerText : "") + " ",
                        Email = (XNodeMail != null ? XNodeMail.InnerText : "") + " "
                    };
                    if (XNodeAdresseA != null)
                    {
                        adresseAdh = new Adresse
                        {
                            Voie = (XNodeNumVoieE != null ? XNodeNumVoieE.InnerText : "") + " " +
                       (XNodeBisTerE != null ? XNodeBisTerE.InnerText : "") + " " +
                       (XNodeTypeVoieE != null ? XNodeTypeVoieE.InnerText : "") + " " +
                       (XNodeNomVoieE != null ? XNodeNomVoieE.InnerText : ""),
                            Complement = (XNodeCplAdr1E != null ? XNodeCplAdr1E.InnerText : "") + " " +
                       (XNodeCplAdr2E != null ? XNodeCplAdr2E.InnerText : ""),
                            MentionsSpeciales = XNodeMentionPartE != null ? XNodeMentionPartE.InnerText : null,
                            CodePostal = XNodeCPE != null ? XNodeCPE.InnerText : null,
                            Commune = XNodeVilleE != null ? XNodeVilleE.InnerText : null
                        };
                    }
                    else if (siretAdhDto!=null && siretAdhDto.AdressesNouveauxSirets != null && siretAdhDto.AdressesNouveauxSirets.Any())
                    {
                        siretAdhDto.AdressesNouveauxSirets.TryGetValue(XNodeSiretA.InnerText, out adresseAdh);
                    }
                    
                    if (adresseAdh != null)
                    {
                        etablissementAdh = new EtablissementAdherent
                        {
                            Siret = new Siret(XNodeSiretA.InnerText),
                            Adresse = adresseAdh,
                            Denomination = adherent,
                            Idcc = new Idcc("2378", null),
                            Naf = new Naf("7820Z", null)
                        };
                    }
                    else
                    {
                        etablissementAdh = new EtablissementAdherent
                        {
                            Siret = new Siret((siretAdhDto!=null && siretAdhDto.AdressesNouveauxSirets != null 
                                            && siretAdhDto.AdressesNouveauxSirets.ContainsKey(XNodeSiretA.InnerText)) ? siretEtabPpal : XNodeSiretA.InnerText),
                            Adresse = new Adresse(),
                            Denomination = adherent
                        };
                    }
                    etablissementAdh.EstInactif = (siretAdhDto != null && siretAdhDto.InactifEtablissements != null && siretAdhDto.InactifEtablissements.Contains(XNodeSiretA.InnerText));
                    
                    employeur = new Employeur
                    {
                        Etablissement = etablissementAdh,
                        Contact = contact
                    };
                }
                #endregion Adhérent

                if (employeur is null)
                {
                    _logService.WriteLog($"Adhérent manquant dans le dossier {sFileName}.");
                    return false;
                }

                #region MetierAF


                actionFormation = new ActionFormationDto
                {
                    DispositifE = Model.Enums.DispositifEnum.AF,
                    SousDispositifE = typeDossier == FileTypeTag.DossierPlan.ToTagName() ? Model.Af.Enums.SousDispositifEnum.ActionStandard : Model.Af.Enums.SousDispositifEnum.AfFpe,
                    Employeur = employeur,
                    TypeDemandeE = Model.Enums.TypeDemandeEnum.DossierFormation,
                    TypePublicE = typePublic,
                    NiveauPermissionE = Model.Enums.NiveauPermissionEnum.Ecriture,
                    Intitule = (XNodeIntitForm != null) ? XNodeIntitForm.InnerText : "",
                    StatutE = Model.Enums.StatutEnum.EnCoursDeTransmission,
                    Commentaire = (XNodeCommentaireD != null) ? XNodeCommentaireD.InnerText : "",
                    Salaries = salaries,
                    AvecSimplificationAdministrative = "Fichier"
                };

                Financement financement = new Financement();
                if (typeDossier == FileTypeTag.DossierPlan.ToTagName())
                    financement.ModePriseEnChargeResteE = ResteChargeContributionEnum.Investissement;
                else if (typeDossier == FileTypeTag.DossierFpe.ToTagName())
                    financement.ModePriseEnChargeResteE = ResteChargeContributionEnum.FPE;
                if (typeDossier == FileTypeTag.DossierFspiCdii.ToTagName())
                    financement.ModePriseEnChargeResteE = ResteChargeContributionEnum.FPE10PourcentCDII;
                actionFormation.Financement = financement;

                #endregion MetierAF 

                #region Module


                #region Metier OF
                Adresse adresseOF = new Adresse
                {
                    Voie = (XNodeNumVoieP != null ? XNodeNumVoieP.InnerText : "") + " " +
                   (XNodeBisTerP != null ? XNodeBisTerP.InnerText : "") + " " +
                   (XNodeTypeVoieP != null ? XNodeTypeVoieP.InnerText : "") + " " +
                   (XNodeNomVoieP != null ? XNodeNomVoieP.InnerText : ""),
                    Complement = (XNodeCplAdr1P != null ? XNodeCplAdr1P.InnerText : "") + " " +
                   (XNodeCplAdr2P != null ? XNodeCplAdr2P.InnerText : ""),
                    MentionsSpeciales = XNodeMentionPartP != null ? XNodeMentionPartP.InnerText : null,
                    CodePostal = XNodeCPP != null ? XNodeCPP.InnerText : null,
                    Commune = XNodeVilleP != null ? XNodeVilleP.InnerText : null
                };
                // Charger uniquement les données nécessaires
                if (XNodeSiretP is null)
                {
                    _logService.WriteLog($"SIRET prestataire absent dans le dossier {sFileName}.");
                    return false;
                }

                var siretFromXml = XNodeSiretP.InnerText;
                var siretFinal = _contextImportEDI.TranscodageOfInactifs
                    .Where(t => t.OfInactif == siretFromXml)
                    .Select(t => t.OfRemplacement)
                    .FirstOrDefault() ?? siretFromXml;

                if (siretFinal.StartsWith("509432902"))
                {
                    siretFinal = "50943290200625";
                }

                EtablissementPrestataire etablissementOF = new EtablissementPrestataire
                {
                    Siret = new Siret(siretFinal),
                    Adresse = adresseOF,
                    Denomination = XNodeNomCommercial != null ? XNodeNomCommercial.InnerText : ( XNodeLibLong != null ? XNodeLibLong.InnerText : "")
                };              
                #endregion Metier OF  

                Adresse adresseLF;
                if (XNodeAdresseLF != null)
                {
                    adresseLF = new Adresse
                    {
                        Voie = (XNodeNumVoieLF != null ? XNodeNumVoieLF.InnerText : "") + " " +
                       (XNodeBisTerLF != null ? XNodeBisTerLF.InnerText : "") + " " +
                       (XNodeTypeVoieLF != null ? XNodeTypeVoieLF.InnerText : "") + " " +
                       (XNodeNomVoieLF != null ? XNodeNomVoieLF.InnerText : ""),
                        Complement = (XNodeCplAdr1LF != null ? XNodeCplAdr1LF.InnerText : "") + " " +
                       (XNodeCplAdr2LF != null ? XNodeCplAdr2LF.InnerText : ""),
                        MentionsSpeciales = XNodeMentionPartLF != null ? XNodeMentionPartLF.InnerText : null,
                        CodePostal = XNodeCPLF != null ? XNodeCPLF.InnerText : null,
                        Commune = XNodeVilleLF != null ? XNodeVilleLF.InnerText : null
                    };
                }
                else
                {
                    adresseLF = adresseOF;
                }

                Model.Af.Models.Module module = new Model.Af.Models.Module
                {
                    TypeModuleE = XNodeTypFormation != null && XNodeTypFormation.InnerText == "1" ? TypeModuleEnum.Interne : TypeModuleEnum.Externe,
                    DateDebut = dateDebut!=null?DateOnly.FromDateTime(dateDebut ?? new DateTime()):null,
                    DateFin = dateFin != null ? DateOnly.FromDateTime(dateFin ?? new DateTime()) : null,
                    AvecSubrogation = XNodeIndFacDir != null && XNodeIndFacDir.InnerText == "1",
                    Certifiant = XNodeCertifiant != null && XNodeCertifiant.InnerText == "1",                    
                    Duree = dureeFormation,
                    FraisAnnexesSalarie = _financialImportService.GetFraisByModule(fraisAnnexesTousSalaries),
                    FraisPedagogiques = _financialImportService.GetFraisByModule(fraisPedagogiquesTousSalaries),
                    Intitule = (XNodeIntitForm != null) ? XNodeIntitForm.InnerText : "",
                    Etablissement = etablissementOF,
                    LieuFormation = adresseLF,
                    DureeFoad = XNodeDureeFOAD != null ? decimal.Parse(XNodeDureeFOAD.InnerText.Replace(".", ",")) : 0

                };
                if (XNodeRNCP != null && !string.IsNullOrEmpty(XNodeRNCP.InnerText))
                {
                    Rncp rncp = new Rncp(XNodeRNCP.InnerText, null);
                    module.Rncp = rncp;
                }
                if (XNodeFormacode != null && !string.IsNullOrEmpty(XNodeFormacode.InnerText))
                {
                    Formacode formacode = new Formacode(XNodeFormacode.InnerText, null);
                    if (XNodeDomaine != null && !string.IsNullOrEmpty(XNodeDomaine.InnerText))
                    {
                        formacode.Domaine = XNodeDomaine.InnerText;
                    }
                    module.Formacode = formacode;
                }
                var transcodageModalite = XNodeModalitePedagogique is null
                    ? null
                    : tRANSCODAGE_MODALITEPEDAGOGIQUEs.FirstOrDefault(x => x.IdTt.ToString() == XNodeModalitePedagogique.InnerText);
                if (transcodageModalite?.IdEnum is int modaliteId)
                {
                    module.ModalitePedagogiqueE = (ModalitePedagogiqueEnum)modaliteId;
                }
                else
                {
                    module.ModalitePedagogiqueE = ModalitePedagogiqueEnum.Presentielle;
                }

                var transcodageQualification = XNodeQualificationVisee is null
                    ? null
                    : transcodageTypeQualifications.FirstOrDefault(x => x.IdTt.ToString() == XNodeQualificationVisee.InnerText);
                if (transcodageQualification?.IdEnum is int qualificationId)
                {
                    module.TypeFormationE = (TypeFormationEnum)qualificationId;
                }
                else
                {
                    module.TypeQualificationE = TypeSanctionEnum.AttestationStage;
                }

                var transcodageTypeFormation = XNodeTypeFormation is null
                    ? null
                    : tRANSCODAGE_TYPEFORMATIONS.FirstOrDefault(x => x.IdTt.ToString() == XNodeTypeFormation.InnerText);
                if (transcodageTypeFormation?.IdEnum is int typeFormationId)
                {
                    module.TypeFormationE = (TypeFormationEnum)typeFormationId;
                }

                var transcodageObjectif = XNodeObjectifOf is null
                    ? null
                    : tRANSCODAGE_OBJECTIFOFs.FirstOrDefault(x => x.IdTt.ToString() == XNodeObjectifOf.InnerText);
                if (transcodageObjectif?.IdEnum is int objectifId)
                {
                    module.ObjectifPrestataireE = (ObjectifPrestataireEnum)objectifId;
                }

                var transcodageNiveau = XNodeNiveauVise is null
                    ? null
                    : tRANSCODAGE_NIVEAUCERTIFICATIONs.FirstOrDefault(x => x.IdTt.ToString() == XNodeNiveauVise.InnerText);
                if (transcodageNiveau?.IdEnum is int niveauId)
                {
                    module.NiveauCertificationViseeE = (NiveauDiplomeEnum)niveauId;
                }

                #region Formation
                Formation formation = new Formation
                {
                    Modules = new List<Model.Af.Models.Module> { module },
                    ReferenceFormationInterneEntreprise = (XNodeReferenceEtt != null) ? XNodeReferenceEtt.InnerText : ""
                };
                if (XNodeObjectifFormation != null && XNodeObjectifFormation.InnerText != ""
                   && tRANSCODAGE_OBJECTIFFORMATIONs.Any(x => x.IdTt.ToString() == XNodeObjectifFormation.InnerText && x.IdEnum.HasValue))
                {
                   formation.ObjectifFormationE = (ObjectifFormationEnum)tRANSCODAGE_OBJECTIFFORMATIONs.First(x => x.IdTt.ToString() == XNodeObjectifFormation.InnerText && x.IdEnum.HasValue).IdEnum.GetValueOrDefault();
                }
                #endregion

                actionFormation.Formation = formation;

                #endregion

                #endregion Récupération des valeurs par transmition

                sRefEtt = "";
                sMessage = "";

                #region Enregistrement dans Sor
                EdiDossier eDI_DOSSIER;
                if (_contextImportEDI.EdiDossiers.Any(x => x.NomFichier == sftpChemin
                    && x.RefDossierEtt == ((XNodeReferenceEtt != null) ? XNodeReferenceEtt.InnerText : "")
                    && x.TypeDossier == typeDossier
                    && string.IsNullOrEmpty(x.UidCode)))
                {
                    eDI_DOSSIER = _contextImportEDI.EdiDossiers.Include(x => x.EdiStagiaires
                    ).First(x => x.NomFichier == sftpChemin
                    && x.RefDossierEtt == ((XNodeReferenceEtt != null) ? XNodeReferenceEtt.InnerText : "")
                    && x.TypeDossier == typeDossier
                    && string.IsNullOrEmpty(x.UidCode));
                    eDI_DOSSIER.Anomalie = null;
                    _contextImportEDI.Update(eDI_DOSSIER);
                }
                else
                {
                    eDI_DOSSIER = new EdiDossier
                    {
                        RefDossierEtt = (XNodeReferenceEtt != null) ? XNodeReferenceEtt.InnerText : "",
                        TypeDossier = typeDossier,
                        NomFichier = sftpChemin,
                        DateCreation = DateTime.Now
                    };
                    List<EdiStagiaire> eDI_STAGIAIREs = new List<EdiStagiaire>();
                    foreach (Salarie salarie in actionFormation.Salaries)
                    {
                        eDI_STAGIAIREs.Add(new EdiStagiaire { RefStagiaireEtt = salarie.Matricule });
                    }
                    eDI_DOSSIER.EdiStagiaires = eDI_STAGIAIREs;
                    _contextImportEDI.Add(eDI_DOSSIER);
                }
                _contextImportEDI.SaveChanges();

                if (actionFormation.VerifierChampsObligatoires(out sMessage))
                {
                    actionFormation.Id = eDI_DOSSIER.Id.ToString();
                    var jSonDossier = JsonConvert.SerializeObject(actionFormation);
                    var retour = _apiMessage.CallAsync(jSonDossier, Core.Models.MessageApiEndpoint.Formation, Core.Models.MessageApiMethod.Post).GetAwaiter().GetResult();
                    eDI_DOSSIER.JsonDossierEnvoye = jSonDossier;
                    uid = retour.Uid;
                    sMessage = retour.Message;
                    eDI_DOSSIER.DateEnvoi = DateTime.Now;
                    if (!string.IsNullOrEmpty(uid))
                        eDI_DOSSIER.UidCode = uid;
                    else
                        eDI_DOSSIER.Anomalie = sMessage;
                }
                else
                {
                    eDI_DOSSIER.Anomalie = sMessage;
                }
                _contextImportEDI.Update(eDI_DOSSIER);
                _contextImportEDI.SaveChanges();
                #endregion
            }
            catch (Exception)
            {
                _logService.WriteLog("Erreur lors du traitement du fichier : " + sftpChemin);              
                return false;
            }
            return true;
        }
       
    
        private bool LireEtIntegrerDR(XmlNode nodePec, string typeDossier, string sFileName, string sftpChemin)
        {
            try
            {
                var xmlData = ExtraireDataXml(nodePec, typeDossier);

                var dossierEdi = RechercherDossierEdi(xmlData.RefEtt, sftpChemin);
                if (dossierEdi == null)
                    return true;

                if (!TraiterAnomalieDossier(dossierEdi))
                    return true;

                var disDossier = RechercherDisDossier(dossierEdi);
                if (disDossier == null)
                    return false;

                if (disDossier.DisDossierDemandeRemboursementFrais.Any())
                    return true;

                var tauxTva = ObtenerTauxTva(disDossier);
                var listFraisDR = TraiterFraisDR(nodePec, xmlData, disDossier, dossierEdi, tauxTva, typeDossier, out var attestationDRs);

                var demandeRemboursement = ConstruireDemandeRemboursement(disDossier, dossierEdi, xmlData, listFraisDR, attestationDRs, typeDossier);

                return EnvoyerDemandeRemboursement(demandeRemboursement, dossierEdi);
            }
            catch (Exception exc)
            {
                _logService.WriteLog($"Erreur lors du traitement du dossier : {exc.Message}");
                return false;
            }
        }
       
        private XmlData ExtraireDataXml(XmlNode nodePec, string typeDossier)
        {
            var refEtt = nodePec.SelectSingleNode(DossierXmlTag.ReferenceEtt.ToTagName())?.InnerText ?? "";
            var stagiaireNode = ObtenirNoeudStagiaire(nodePec, typeDossier);
            var indFacDir = nodePec.SelectSingleNode(DossierXmlTag.IndFactureDirecte.ToTagName());
            var regimeTva = nodePec.SelectSingleNode(DossierXmlTag.RegimeTvaOf.ToTagName());
            var mtCpForm = nodePec.SelectSingleNode(DossierXmlTag.MtCpFormationD.ToTagName());
            var dateDebut = TryParseDate(nodePec.SelectSingleNode(DossierXmlTag.DateDebut.ToTagName()));
            var dateFin = TryParseDate(nodePec.SelectSingleNode(DossierXmlTag.DateFin.ToTagName()));
            var duree = TryParseDecimal(nodePec.SelectSingleNode(DossierXmlTag.DureeD.ToTagName()));
            return new XmlData(
                   refEtt,
                   stagiaireNode,
                   indFacDir,
                   regimeTva,
                   mtCpForm,
                   dateDebut,
                   dateFin,
                   duree
               );           
        }

        private XmlNodeList? ObtenirNoeudStagiaire(XmlNode nodePec, string typeDossier)
        {
            string? stagiaireXPath;
            if (typeDossier == FileTypeTag.DossierPlan.ToTagName())
                stagiaireXPath = DossierXmlTag.StagiairePec.ToTagName();
            else if (typeDossier == FileTypeTag.DossierFpe.ToTagName())
                stagiaireXPath = DossierXmlTag.StagiaireFpe.ToTagName();
            else if (typeDossier == FileTypeTag.DossierFspiCdii.ToTagName())
                stagiaireXPath = DossierXmlTag.StagiaireFspiCDII.ToTagName();
            else
                stagiaireXPath = null;
            return stagiaireXPath != null ? nodePec.SelectNodes(stagiaireXPath) : null;
        }

        private EdiDossier? RechercherDossierEdi(string refEtt, string sftpChemin)
        {
            return _contextImportEDI.EdiDossiers
                .Include(x => x.EdiStagiaires)
                .Where(x => (!x.IndTraiteDr.HasValue || !x.IndTraiteDr.Value)
                    && (x.TypeDossier == FileTypeTag.DossierPlan.ToTagName() || x.TypeDossier == FileTypeTag.DossierFpe.ToTagName() || x.TypeDossier == FileTypeTag.DossierFspiCdii.ToTagName())
                    && string.IsNullOrEmpty(x.UidCodeDr)
                    && x.RefDossierEtt == refEtt
                    && x.NomFichier == sftpChemin)
                .FirstOrDefault();
        }

        private bool TraiterAnomalieDossier(EdiDossier dossierEdi)
        {
            if (!string.IsNullOrEmpty(dossierEdi.Anomalie) && !dossierEdi.IndTraite.HasValue)
            {
                dossierEdi.IndTraite = true;
                _contextImportEDI.Update(dossierEdi);
                _contextImportEDI.SaveChanges();
                return false;
            }            
            return true;
        }

        private DisDossier? RechercherDisDossier(EdiDossier dossierEdi)
        {
            // Récupération du CodeDossierSor
            if (string.IsNullOrEmpty(dossierEdi.CodeDossierSor))
            {
                _recupUidService.RecuperationResultatsEnvoiDossier(dossierEdi, out _);

                if (string.IsNullOrEmpty(dossierEdi.CodeDossierSor))
                {
                    dossierEdi.CodeDossierSor = _contextSorAkto.DisDossiers
                        .FirstOrDefault(x => x.IdWeb == $"EDI-{dossierEdi.Id}")?.IdExterne;
                }
            }

            if (string.IsNullOrEmpty(dossierEdi.CodeDossierSor))
                return null;

            return _contextSorAkto.DisDossiers
                .Where(x => x.IdExterne == dossierEdi.CodeDossierSor)
                .Include(x => x.DisDossierStagiaires)
                .Include(x => x.DisDossierModules)
                .Include(x => x.DisDossierDemandeRemboursementFrais)
                .FirstOrDefault();
        }

        private decimal ObtenerTauxTva(DisDossier disDossier)
        {
            var taux = RechercherTauxTva(disDossier.IdAdhEtablissementDossier);

            if (taux == 0)
                taux = RechercherTauxTva(disDossier.IdAdhEtablissementPrincipal);

            return taux;
        }

        private decimal RechercherTauxTva(int? idEtablissement)
        {
            if (!idEtablissement.HasValue)
                return 0;

            return (from adh in _contextSorAkto.AdhEtablissements
                    join tva in _contextSorAkto.RefTauxTvas on adh.IdTauxTva equals tva.Id
                    where adh.Id == idEtablissement
                    select (tva.Taux ?? 0) / 100m)
                .FirstOrDefault();
        }

        private List<FraisDR> TraiterFraisDR(XmlNode nodePec, XmlData xmlData, DisDossier disDossier, EdiDossier dossierEdi, decimal tauxTva, string typeDossier, out List<AttestationDR> attestationDRs)
        {
            int idModule = Convert.ToInt32(disDossier.DisDossierModules.FirstOrDefault()?.Id ?? 0);
            var listFraisDR = _financialImportService.GetListeFraisDRFromBaliseStagiaire(xmlData.StagiaireNode, tauxTva, typeDossier, disDossier, idModule, dossierEdi.EdiStagiaires.ToList(), out attestationDRs);

            _financialImportService.TraiterMontantCp(nodePec, listFraisDR, disDossier, tauxTva, idModule);
            _financialImportService.RemplirDatesAttestation(attestationDRs, xmlData);

            return listFraisDR;
        }

        private void _financialImportService.TraiterMontantCp(XmlNode nodePec, List<FraisDR> listFraisDR, DisDossier disDossier, decimal tauxTva, int idModule)
        {
            var hasCPParStagiaire = listFraisDR.Any(x => x.SousNatureFraisE == SousNatureFraisEnum.MontantCp);
            var totalCPDemande = listFraisDR.Where(x => x.SousNatureFraisE == SousNatureFraisEnum.MontantCp).Sum(x => x.MontantDemande);

            if (!hasCPParStagiaire || totalCPDemande == 0)
            {
                var montantCPDossier = TryParseDecimal(nodePec.SelectSingleNode(DossierXmlTag.MtCpFormationD.ToTagName())) ?? 0;

                if (montantCPDossier > 0 && disDossier.DisDossierStagiaires.Any())
                {
                    RepartirMontantCp(listFraisDR, disDossier, montantCPDossier, tauxTva, idModule);
                    CorrigerArrondis(listFraisDR, montantCPDossier);
                }
            }
        }

        private void RepartirMontantCp(List<FraisDR> listFraisDR, DisDossier disDossier, decimal montantCPDossier, decimal tauxTva, int idModule)
        {
            decimal montantParStagiaire = Math.Round(montantCPDossier / disDossier.DisDossierStagiaires.Count(), 2);

            foreach (var stagiaire in disDossier.DisDossierStagiaires)
            {
                var fraisCP = listFraisDR.FirstOrDefault(x => x.SousNatureFraisE == SousNatureFraisEnum.MontantCp && x.IdSalarie == stagiaire.IdIndividuAdhEtablissement);

                if (fraisCP != null)
                {
                    fraisCP.MontantDemande = montantParStagiaire;
                    fraisCP.MontantDemandeRemboursement = montantParStagiaire;
                }
                else
                {
                    listFraisDR.Add(new FraisDR
                    {
                        IdModule = idModule,
                        IdSalarie = stagiaire.IdIndividuAdhEtablissement,
                        MontantDemande = montantParStagiaire,
                        MontantDemandeRemboursement = montantParStagiaire,
                        SousNatureFraisE = SousNatureFraisEnum.MontantCp,
                        NatureFrais = "Pedagogique",
                        TauxTva = tauxTva
                    });
                }
            }
        }

        private void CorrigerArrondis(List<FraisDR> listFraisDR, decimal montantCPDossier)
        {
            var totalMontant = listFraisDR.Where(x => x.SousNatureFraisE == SousNatureFraisEnum.MontantCp).Sum(x => x.MontantDemande);

            if (montantCPDossier != totalMontant)
            {
                var lastFrais = listFraisDR.Last(x => x.SousNatureFraisE == SousNatureFraisEnum.MontantCp);
                lastFrais.MontantDemande += (montantCPDossier - totalMontant);
            }
        }

        private void _financialImportService.RemplirDatesAttestation(List<AttestationDR> attestationDRs, XmlData xmlData)
        {
            foreach (var atp in attestationDRs)
            {
                atp.DateDebut ??= xmlData.DateDebut;
                atp.DateFin ??= xmlData.DateFin;

                if (!atp.Duree.HasValue || atp.Duree.Value == 0)
                    atp.Duree = xmlData.Duree ?? 0;
            }
        }

        private DemandeRemboursement ConstruireDemandeRemboursement(DisDossier disDossier, EdiDossier dossierEdi, XmlData xmlData, List<FraisDR> listFraisDR, List<AttestationDR> attestationDRs, string typeDossier)
        {
            var siret = ObtenerSiretEtablissement(disDossier);

            return new DemandeRemboursement
            {
                EtablissementPrincipal = new EtablissementDR
                {
                    IdEtablissement = disDossier.IdAdhEtablissementDossier ?? 0,
                    Siret = siret
                },
                Attestations = attestationDRs,
                IdDossier = disDossier.Id,
                Id = dossierEdi.Id.ToString(),
                Frais = listFraisDR,
                Code = dossierEdi.CodeDossierSor,
                Reference = xmlData.RefEtt,
                DispositifE = DispositifEnum.AF,
                IdGuhDossier = typeDossier == FileTypeTag.DossierPlan.ToTagName() ? disDossier.IdOrgSiteAffecte : 587,
                AvecSimplificationAdministrative = "Fichier"
            };
        }

        private string ObtenerSiretEtablissement(DisDossier disDossier)
        {
            return _contextSorAkto.AdhEtablissements
                .Include(a => a.IdEntrepriseNavigation)
                .Where(a => a.Id == disDossier.IdAdhEtablissementDossier)
                .Select(a => a.IdEntrepriseNavigation.Siren + a.Nic)
                .FirstOrDefault() ?? "";
        }

        private bool EnvoyerDemandeRemboursement(DemandeRemboursement demandeRemboursement, EdiDossier dossierEdi)
        {
            if (!demandeRemboursement.VerifierChampsObligatoires(out var sMessage))
            {
                dossierEdi.Anomalie = sMessage;
                dossierEdi.IndTraite = true;
                _contextImportEDI.Update(dossierEdi);
                _contextImportEDI.SaveChanges();
                return true;
            }

            var jSonDR = JsonConvert.SerializeObject(demandeRemboursement);
            var retour = _apiMessage.CallAsync(jSonDR, Core.Models.MessageApiEndpoint.Remboursement, Core.Models.MessageApiMethod.Post).GetAwaiter().GetResult();

            dossierEdi.JsonDrenvoye = jSonDR;
            dossierEdi.DateEnvoiDr = DateTime.Now;
            dossierEdi.IndTraite = true;

            if (!string.IsNullOrEmpty(retour.Uid))
                dossierEdi.UidCodeDr = retour.Uid;
            else if (!string.IsNullOrEmpty(retour.Message))
                dossierEdi.Anomalie = retour.Message;

            _contextImportEDI.Update(dossierEdi);
            _contextImportEDI.SaveChanges();

            return true;
        }

        private DateOnly? TryParseDate(XmlNode? node)
        {
            if (node == null || string.IsNullOrEmpty(node.InnerText))
                return null;

            return DateTime.TryParse(node.InnerText, out var result) ? DateOnly.FromDateTime(result) : null;
        }

        private decimal? TryParseDecimal(XmlNode? node)
        {
            if (node == null || string.IsNullOrEmpty(node.InnerText))
                return null;

            return decimal.TryParse(node.InnerText.Replace(".", ","), out var result) ? result : null;
        }

        /// <summary>
        /// Lit et intègre unitairement un dossier 
        /// </summary>
        /// <param name="dossierSor"></param>
        private bool LireEtIntegrerATP(XmlNode nodeATP, string typeDossier, string sftpChemin, ref string sirenEmetteur)
        {

            try
            {

                string? sMessage;
                string nom, prenom;
                DateTime? datenaissance;
                string? uid = null;
                long id_of, id_moduleFExt = 0, id_moduleBilanPos = 0, id_module_ppal = 0, id_salarie = 0;
                decimal tauxcproFExt = 0, tauxcproBilan = 0;
                bool indErreurSaisieTypeCout, indRAC = false;
                DispositifEnum dispositif = (typeDossier == FileTypeTag.DossierPro.ToTagName() ? DispositifEnum.CPRO : DispositifEnum.CXPI);
                var typeCoutMdlExterne = new[] { 9, 153/*, 64, 182*/ };
                var typeCoutMdlBilan = new[] { 150, 175 };
                #region Récupèration des valeurs par transmition

                // Récupération des valeurs via Xpath

                #region MetierPro

                XmlNode? XNodeReferenceAtp = nodeATP.SelectSingleNode(AtpXmlTag.ReferenceAtp.ToTagName()),
                    XNodeCommentaireAtp = nodeATP.SelectSingleNode(AtpXmlTag.CommentairesAtp.ToTagName());

                #endregion MetierPro

                #region Atp contrat

                XmlNode? XNodeAtpContrat = nodeATP.SelectSingleNode(AtpXmlTag.AtpContrat.ToTagName());

                while (XNodeAtpContrat != null)
                {
                    indErreurSaisieTypeCout = false;
                    #region Récupération des valeurs via Xpath                   

                    XmlNode? XNodeReferenceStagiaire = XNodeAtpContrat.SelectSingleNode(AtpXmlTag.ReferenceStagiaireAtp.ToTagName()),
                        XNodeReferenceContratAtp = XNodeAtpContrat.SelectSingleNode(AtpXmlTag.ReferenceContratAtp.ToTagName()),
                        XNodeReferenceEttAtp = XNodeAtpContrat.SelectSingleNode(AtpXmlTag.ReferenceEttAtp.ToTagName()),
                        XNodeReferenceFafttAtp = XNodeAtpContrat.SelectSingleNode(AtpXmlTag.ReferenceFafttAtp.ToTagName()),
                        XNodeNomStagiaireAtp = XNodeAtpContrat.SelectSingleNode(AtpXmlTag.NomStagiaireAtp.ToTagName()),
                        XNodePrenomStagiaireAtp = XNodeAtpContrat.SelectSingleNode(AtpXmlTag.PrenomStagiaireAtp.ToTagName()),
                        XNodeDateNaissAtp = XNodeAtpContrat.SelectSingleNode(AtpXmlTag.DateNaissAtp.ToTagName()),
                        XNodeDetailAtpPro = XNodeAtpContrat.SelectSingleNode(AtpXmlTag.DetailAtpPro.ToTagName()),
                        XNodeDetailCoutsReels = XNodeAtpContrat.SelectSingleNode(AtpXmlTag.DetailCoutsReels.ToTagName());

                    #endregion Récupération des valeurs via Xpath

                    #region Alimentation des classes
                   

                    var refDossier = (null != XNodeReferenceFafttAtp) ? XNodeReferenceFafttAtp.InnerText : null;
                    if (!string.IsNullOrEmpty(refDossier) && int.TryParse(refDossier, out int value))
                        refDossier += "TT";

                    if (XNodeReferenceAtp is null)
                    {
                        _logService.WriteLog("Référence ATP absente dans le dossier.");
                        return false;
                    }

                    EdiDossier? dossierEdi = _contextImportEDI.EdiDossiers
                  .Include(x => x.EdiStagiaires)
                  .Where(x => (x.TypeDossier == FileTypeTag.DossierPro.ToTagName()|| x.TypeDossier == FileTypeTag.DossierCdpi.ToTagName()|| x.TypeDossier == FileTypeTag.DossierCipi.ToTagName())
                  && refDossier == x.CodeDossierSor
                  && XNodeReferenceAtp.InnerText == x.RefDossierEtt && sftpChemin == x.NomFichier).FirstOrDefault();

                    if (dossierEdi != null) return false;


                    if (!string.IsNullOrEmpty(refDossier))
                    {
                        EdiDossier eDI_DOSSIER = new EdiDossier
                        {
                            RefDossierEtt = (XNodeReferenceAtp != null) ? XNodeReferenceAtp.InnerText : "",
                            TypeDossier = typeDossier,
                            NomFichier = sftpChemin,
                            DateCreation = DateTime.Now
                        };
                        EdiStagiaire eDI_STAGIAIRE = new EdiStagiaire
                        {
                            RefStagiaireEtt = XNodeReferenceStagiaire != null && XNodeReferenceStagiaire.InnerText != null ? XNodeReferenceStagiaire.InnerText : "",
                        };
                        eDI_DOSSIER.EdiStagiaires = new List<EdiStagiaire> { eDI_STAGIAIRE };                       
                        var disDossier = _contextSorAkto.DisDossiers.Where(x => x.IdExterne == refDossier)
                            .Include(x => x.DisDossierStagiaires)
                            .Include(x => x.DisDossierModules)
                            .ThenInclude(x => x.DisDossierChiffrageDurees)
                            .Include(x=>x.DisDossierModules)
                            .ThenInclude(x=>x.DisDossierChiffrages).FirstOrDefault();
                        if (disDossier != null)
                        {
                            eDI_DOSSIER.CodeDossierSor = disDossier.IdExterne;
                            nom = XNodeNomStagiaireAtp != null && XNodeNomStagiaireAtp.InnerText != null ? XNodeNomStagiaireAtp.InnerText : "";
                            prenom = XNodePrenomStagiaireAtp != null && XNodePrenomStagiaireAtp.InnerText != null ? XNodePrenomStagiaireAtp.InnerText : "";
                            datenaissance = XNodeDateNaissAtp != null && XNodeDateNaissAtp.InnerText != null ? Convert.ToDateTime(XNodeDateNaissAtp.InnerText) : null;
                            //contrats pro/ cxpi => monostagiaire, on cherche le stagiaire du dossier
                            id_salarie = disDossier.DisDossierStagiaires.Any()
                                ? Convert.ToInt32(disDossier.DisDossierStagiaires.First().IdIndividuAdhEtablissement) : 0;
                            eDI_DOSSIER.EdiStagiaires.First().IdIndividuAdhEtablissement = (int)id_salarie;
                           EtablissementDR etablissementPrincipal = new EtablissementDR
                            {
                                IdEtablissement = disDossier.IdAdhEtablissementDossier ?? 0,
                                Siret = sirenEmetteur
                            };
                            List<AttestationDR> attestationDRs = new List<AttestationDR>();
                            List<FraisDR> fraisDRs = new List<FraisDR>();                            
                            if (XNodeDetailAtpPro == null && XNodeDetailCoutsReels == null)
                            {
                                eDI_DOSSIER.Anomalie = "Il faut renseigner au moins l'une des deux balises DetailAtpPro et DetailCoutsReels.";
                            }
                            else
                            {
                                while (XNodeDetailAtpPro != null)
                                {
                                    #region Récupération des valeurs via Xpath                                

                                    XmlNode? XNodeDatDebDetAtp = XNodeDetailAtpPro.SelectSingleNode(AtpXmlTag.DateDebutDetAtp.ToTagName()),
                                            XNodeDatDebFinAtp = XNodeDetailAtpPro.SelectSingleNode(AtpXmlTag.DateFinDetAtp.ToTagName()),
                                            XNodeDureeFormExtDetAtp = XNodeDetailAtpPro.SelectSingleNode(AtpXmlTag.DureeFormExtDetAtp.ToTagName()),
                                            XNodeDureeFormEntDetAtp = XNodeDetailAtpPro.SelectSingleNode(AtpXmlTag.DureeFormEntDetAtp.ToTagName()),
                                            XNodeDureeBilanDetAtp = XNodeDetailAtpPro.SelectSingleNode(AtpXmlTag.DureeBilanDetAtp.ToTagName()),
                                            XNodeDureeSfiDetAtp = XNodeDetailAtpPro.SelectSingleNode(AtpXmlTag.DureeSfiDetAtp.ToTagName()),
                                            XNodeDureeAccExtDetAtp = XNodeDetailAtpPro.SelectSingleNode(AtpXmlTag.DureeAccExtDetAtp.ToTagName()),
                                            XNodeDureeAccIntDetAtp = XNodeDetailAtpPro.SelectSingleNode(AtpXmlTag.DureeAccIntDetAtp.ToTagName()),
                                            XNodeDureeEvalExtDetAtp = XNodeDetailAtpPro.SelectSingleNode(AtpXmlTag.DureeEvalExtDetAtp.ToTagName()),
                                            XNodeDureeEvalIntDetAtp = XNodeDetailAtpPro.SelectSingleNode(AtpXmlTag.DureeEvalIntDetAtp.ToTagName()),
                                            XNodePrestataireDetAtp = XNodeDetailAtpPro.SelectSingleNode(AtpXmlTag.PrestataireAtp.ToTagName());

                                    XmlNode? XNodeSiretPrestataireDetAtp = (null != XNodePrestataireDetAtp) ? XNodePrestataireDetAtp.SelectSingleNode(AtpXmlTag.SiretPrestataireAtp.ToTagName()) != null
                                        ? XNodePrestataireDetAtp.SelectSingleNode(PrestataireXmlTag.SiretP.ToTagName()) : XNodePrestataireDetAtp.SelectSingleNode(PrestataireXmlTag.Siret.ToTagName()) : null;

                                    #endregion Récupération des valeurs via Xpath
                                    if (XNodeSiretPrestataireDetAtp != null && XNodeSiretPrestataireDetAtp.InnerText != null)
                                    {
                                        id_of = (from of in _contextSorAkto.OfEtablissements
                                                      join ent in _contextSorAkto.OfEntreprises on of.IdEntreprise equals ent.Id
                                                      where ent.Siren + of.Nic == XNodeSiretPrestataireDetAtp.InnerText
                                                      select of.Id).FirstOrDefault();

                                        var moduleFExt = disDossier.DisDossierModules
                                        .FirstOrDefault(x => x.IdOfEtablissement == id_of
                                            && x.DisDossierChiffrages.Any(y => typeCoutMdlExterne.Contains(y.IdTypeCout)
                                                && y.MntDemande.HasValue
                                                && y.MntDemande.Value > 0));

                                        id_moduleFExt = moduleFExt != null ? moduleFExt.Id : 0;

                                        var moduleFBilan = disDossier.DisDossierModules
                                        .FirstOrDefault(x => x.IdOfEtablissement == id_of
                                            && x.DisDossierChiffrages.Any(y => typeCoutMdlBilan.Contains(y.IdTypeCout)
                                                && y.MntDemande.HasValue
                                                && y.MntDemande.Value > 0));

                                        id_moduleBilanPos = moduleFBilan != null ? moduleFBilan.Id : 0;

                                        id_module_ppal = disDossier.DisDossierModules.Any()
                                            ? disDossier.DisDossierModules.OrderByDescending(x => x.DureeHeure).First().Id : 0;
                                        if (id_moduleFExt > 0)
                                        {                                            
                                            tauxcproFExt = disDossier.DisDossierModules.Any(x => x.Id == id_moduleFExt)
                                                && disDossier.DisDossierModules.First(x => x.Id == id_moduleFExt).DisDossierChiffrageDurees.Any() ?
                                                disDossier.DisDossierModules.First(x => x.Id == id_moduleFExt).DisDossierChiffrageDurees.First().TauxCpro ?? 0 : 0;
                                        }
                                        if (id_moduleBilanPos > 0)
                                        {                                           
                                            tauxcproBilan = disDossier.DisDossierModules.Any(x => x.Id == id_moduleBilanPos) && disDossier.DisDossierModules.First(x => x.Id == id_moduleBilanPos).DisDossierChiffrageDurees.Any() ?
                                                disDossier.DisDossierModules.First(x => x.Id == id_moduleBilanPos).DisDossierChiffrageDurees.First().TauxCpro ?? 0 : 0;
                                        }
                                    }
                                    #region Alimentation des classes
                                    decimal dureeForExt = 0, dureeBilanPos = 0;
                                    if (null != XNodeDureeFormExtDetAtp && XNodeDureeFormExtDetAtp.InnerText != null)
                                        dureeForExt = decimal.Parse(XNodeDureeFormExtDetAtp.InnerText.Replace(".",","));
                                    if (null != XNodeDureeBilanDetAtp && XNodeDureeBilanDetAtp.InnerText != null)
                                        dureeBilanPos = decimal.Parse(XNodeDureeBilanDetAtp.InnerText.Replace(".", ","));

                                    if ((null != XNodeDureeFormEntDetAtp && XNodeDureeFormEntDetAtp.InnerText != null && decimal.Parse(XNodeDureeFormEntDetAtp.InnerText) > 0)
                                        || (null != XNodeDureeAccExtDetAtp && XNodeDureeAccExtDetAtp.InnerText != null && decimal.Parse(XNodeDureeAccExtDetAtp.InnerText) > 0)
                                        || (null != XNodeDureeAccIntDetAtp && XNodeDureeAccIntDetAtp.InnerText != null && decimal.Parse(XNodeDureeAccIntDetAtp.InnerText) > 0)
                                        || (null != XNodeDureeEvalExtDetAtp && XNodeDureeEvalExtDetAtp.InnerText != null && decimal.Parse(XNodeDureeEvalExtDetAtp.InnerText) > 0)
                                        || (null != XNodeDureeEvalIntDetAtp && XNodeDureeEvalIntDetAtp.InnerText != null && decimal.Parse(XNodeDureeEvalIntDetAtp.InnerText) > 0)
                                        || (null != XNodeDureeSfiDetAtp && XNodeDureeSfiDetAtp.InnerText != null && decimal.Parse(XNodeDureeSfiDetAtp.InnerText) > 0))
                                    {
                                        indErreurSaisieTypeCout = true;
                                    }
                                    if (indErreurSaisieTypeCout)
                                    {
                                        break;
                                    }
                                    else
                                    {
                                        if (dureeForExt > 0)
                                        {
                                            fraisDRs.Add(new FraisDR
                                            {
                                                SousNatureFraisE = SousNatureFraisEnum.CoutsPedagogiques,
                                                IdModule = (int)id_moduleFExt,
                                                IdSalarie = (int)id_salarie,
                                                MontantDemande = dureeForExt * tauxcproFExt,
                                                MontantDemandeRemboursement = dureeForExt * tauxcproFExt,
                                                NatureFrais = "Pedagogique",
                                                TauxTva = Convert.ToDecimal(0.2)
                                            });
                                            AttestationDR attestationDR = new AttestationDR
                                            {
                                                DateDebut = (null != XNodeDatDebDetAtp) ? DateOnly.FromDateTime(Convert.ToDateTime(XNodeDatDebDetAtp.InnerText)) : null,
                                                DateFin = (null != XNodeDatDebFinAtp) ? DateOnly.FromDateTime(Convert.ToDateTime(XNodeDatDebFinAtp.InnerText)) : null,
                                                Duree = dureeForExt,
                                                Id = new Guid(),
                                                IdModule = (int)id_moduleFExt,
                                                IdSalarie = (int)id_salarie
                                            };
                                            attestationDRs.Add(attestationDR);
                                        }
                                        if (dureeBilanPos > 0)
                                        {
                                            fraisDRs.Add(new FraisDR
                                            {
                                                SousNatureFraisE = dispositif == DispositifEnum.CPRO ? SousNatureFraisEnum.BilanDePositionnement : SousNatureFraisEnum.NbHBilan,
                                                IdModule = id_moduleBilanPos > 0 ? (int)id_moduleBilanPos : (int)id_moduleFExt,
                                                IdSalarie = (int)id_salarie,
                                                MontantDemande = dureeBilanPos * (tauxcproBilan > 0 ? tauxcproBilan : tauxcproFExt),
                                                MontantDemandeRemboursement = dureeBilanPos * (tauxcproBilan > 0 ? tauxcproBilan : tauxcproFExt),
                                                NatureFrais = "Pedagogique",
                                                TauxTva = Convert.ToDecimal(0.2)
                                            });
                                            AttestationDR attestationDR = new AttestationDR
                                            {
                                                DateDebut = (null != XNodeDatDebDetAtp) ? DateOnly.FromDateTime(Convert.ToDateTime(XNodeDatDebDetAtp.InnerText)) : null,
                                                DateFin = (null != XNodeDatDebFinAtp) ? DateOnly.FromDateTime(Convert.ToDateTime(XNodeDatDebFinAtp.InnerText)) : null,
                                                Duree = dureeBilanPos,
                                                Id = new Guid(),
                                                IdModule = id_moduleBilanPos > 0 ? (int)id_moduleBilanPos : (int)id_moduleFExt,
                                                IdSalarie = (int)id_salarie
                                            };
                                            attestationDRs.Add(attestationDR);
                                        }
                                        if (!attestationDRs.Any() && dureeForExt == 0 && dureeBilanPos == 0)
                                        {
                                            attestationDRs.Add(new AttestationDR
                                            {
                                                DateDebut = (null != XNodeDatDebDetAtp) ? DateOnly.FromDateTime(Convert.ToDateTime(XNodeDatDebDetAtp.InnerText)) : null,
                                                DateFin = (null != XNodeDatDebFinAtp) ? DateOnly.FromDateTime(Convert.ToDateTime(XNodeDatDebFinAtp.InnerText)) : null,
                                                Duree = 0,
                                                Id = new Guid(),
                                                IdModule = (int)id_moduleFExt,
                                                IdSalarie = (int)id_salarie
                                            });
                                        }
                                    }

                                    #endregion Alimentation des classes

                                    XNodeDetailAtpPro = XNodeDetailAtpPro.NextSibling;

                                    if (XNodeDetailAtpPro == null || XNodeDetailAtpPro.Name != AtpXmlTag.DetailAtpPro.ToTagName())
                                        XNodeDetailAtpPro = null;
                                }
                                if (indErreurSaisieTypeCout)
                                {
                                    eDI_DOSSIER.Anomalie = "Il ne faut remplir que les durées de la formation externe et du bilan.";
                                }
                                Financement? financement = null;
                                if (XNodeDetailCoutsReels != null)
                                {
                                    
                                    XmlNode? XNodeResteACharge = XNodeDetailCoutsReels.SelectSingleNode(StagiaireXmlTag.ResteACharge.ToTagName());
                                    if (XNodeResteACharge != null && XNodeResteACharge.InnerText != "")
                                    {
                                        financement = new Financement { ModePriseEnChargeResteE = (ResteChargeContributionEnum)int.Parse(XNodeResteACharge.InnerText) };
                                    }
                                    fraisDRs.AddRange(_financialImportService.GetFraisCoutsReelsATP(XNodeDetailCoutsReels, id_module_ppal, id_salarie, dispositif));
                                    indRAC = true;
                                }
                                if(string.IsNullOrEmpty(eDI_DOSSIER.Anomalie))
                                {
                                    var atpGroupees = attestationDRs.GroupBy(x => new { x.IdModule, x.IdSalarie })
                                  .Select(x => new AttestationDR
                                  {
                                      Duree = x.Sum(e => e.Duree),
                                      DateDebut = x.Min(e => e.DateDebut),
                                      DateFin = x.Max(e => e.DateFin),
                                      Id = x.First().Id,
                                      IdSalarie = x.First().IdSalarie,
                                      IdModule = x.First().IdModule
                                  }).ToList();
                                    var fraisGroupes = fraisDRs.GroupBy(x => new { x.IdModule, x.IdSalarie, x.SousNatureFraisE })
                                       .Select(x => new FraisDR
                                       {
                                           MontantDemande = x.Sum(e => e.MontantDemande),
                                           MontantDemandeRemboursement = x.Sum(e => e.MontantDemandeRemboursement),
                                           SousNatureFraisE = x.First().SousNatureFraisE,
                                           NatureFrais = x.First().NatureFrais,
                                           TauxTva = x.First().TauxTva,
                                           IdSalarie = x.First().IdSalarie,
                                           IdModule = x.First().IdModule
                                       }).ToList();
                                    _contextImportEDI.Add(eDI_DOSSIER);
                                    _contextImportEDI.SaveChanges();
                                    DemandeRemboursement demandeRemboursement = new DemandeRemboursement
                                    {
                                        Frais = fraisGroupes,
                                        EtablissementPrincipal = etablissementPrincipal,
                                        Attestations = atpGroupees,
                                        IdDossier = disDossier.Id,
                                        Id = eDI_DOSSIER.Id.ToString(),
                                        Code = disDossier.IdExterne,
                                        Reference = (null != XNodeReferenceAtp) ? XNodeReferenceAtp.InnerText : null,
                                        DispositifE = dispositif,
                                        IdGuhDossier = disDossier.IdOrgSiteAffecte,
                                        Commentaire = (null != XNodeCommentaireAtp) ? XNodeCommentaireAtp.InnerText : null,
                                        AvecSimplificationAdministrative = "Fichier",
                                        IndHaveRAC = indRAC
                                    };
                                    if (financement != null)
                                        demandeRemboursement.Financement = financement;
                                    if (demandeRemboursement.VerifierChampsObligatoires(out sMessage))
                                    {
                                        var jSonEnvoye = JsonConvert.SerializeObject(demandeRemboursement);                                        
                                        var retour = _apiMessage.CallAsync(jSonEnvoye, Core.Models.MessageApiEndpoint.Remboursement, Core.Models.MessageApiMethod.Post).GetAwaiter().GetResult();
                                        eDI_DOSSIER.JsonDrenvoye = jSonEnvoye;
                                        uid = retour.Uid;
                                        sMessage = retour.Message;
                                        eDI_DOSSIER.DateEnvoi = DateTime.Now;
                                        if (!string.IsNullOrEmpty(uid))
                                            eDI_DOSSIER.UidCodeDr = uid;
                                        else
                                            eDI_DOSSIER.Anomalie = sMessage;
                                    }
                                    else
                                    {
                                        eDI_DOSSIER.Anomalie = sMessage;
                                    }
                                }                                
                            }                            
                            #region Enregistrement dans Sor

                            #endregion
                        }
                        else
                        {
                            eDI_DOSSIER.Anomalie = "Le numéro du contrat est introuvable.";
                        }
                        _contextImportEDI.Update(eDI_DOSSIER);
                        _contextImportEDI.SaveChanges();
                    }
                    //}

                    #endregion Alimentation des classes

                    XNodeAtpContrat = XNodeAtpContrat.NextSibling;

                    if (XNodeAtpContrat == null)
                        XNodeAtpContrat = null;
                    else if (XNodeAtpContrat.Name != AtpXmlTag.AtpContrat.ToTagName())
                        XNodeAtpContrat = null;
                }

                #endregion Atp contrat			

                #endregion Récupération des valeurs par transmition                             
            }
            catch (Exception)
            {
                _logService.WriteLog("Erreur lors du traitement du fichier : " + sftpChemin);
                //_logService.WriteLog("KO" + " : " + exc.Message + ((null != exc.StackTrace) ? ("\n" + exc.StackTrace) : ""), false);
                //// Ecriture dans le fichier de retour
                //if (!moElementBalisesXML.AlimenterXML(ref XdocOutput, ref Contenus, "", "", "", "Erreur technique lors de l'intégration : Dossier rejeté", typeDossier))
                //{
                //    _logService.WriteLog("Erreur sur CreateBaliseContenus pour le fichier " + sftpChemin + "\n Appel à moElementBalisesXML.Element_Contenu pour le stagiaire " +
                //        "0");
                //    return false;
                //}
                return false;
            }
            return true;
        }

        /// <summary>
        /// Lit et intègre unitairement un dossier 
        /// </summary>
        /// <param name="dossierSor"></param>
        private bool GererFichierEnAnomalie(XmlNode nodePec, string typeDossier, string sftpChemin, XmlDocument XdocInput, ref string sirenEmetteur)
        {
            try
            {
                string? typeDossierStagiaire = "";
                List<Frais> listFrais = new List<Frais>();
                #region Récupèration des valeurs par transmition

                // Récupération des valeurs via Xpath

                XmlNode? XNodeReferenceEtt = nodePec.SelectSingleNode(DossierXmlTag.ReferenceEtt.ToTagName());

                #region Stagiaire
                XmlNode? XNodeStagiaire = null;
                switch (typeDossier)
                {
                    case var __caseTag when __caseTag == FileTypeTag.DossierFspi.ToTagName():
                        XNodeStagiaire = nodePec.SelectSingleNode(DossierXmlTag.StagiaireFspi.ToTagName());
                        typeDossierStagiaire = DossierXmlTag.StagiaireFspi.ToTagName();
                        break;
                    default: break;
                }
                List<EdiStagiaire> eDI_STAGIAIREs = new List<EdiStagiaire>();
                while (XNodeStagiaire != null)
                {

                    XmlNode? XNodesRefStagiaire = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.RefStagiaire.ToTagName());

                    eDI_STAGIAIREs.Add(new EdiStagiaire { RefStagiaireEtt = XNodesRefStagiaire != null ? XNodesRefStagiaire.InnerText : "" });
                    XNodeStagiaire = XNodeStagiaire.NextSibling;
                    if (XNodeStagiaire == null)
                        XNodeStagiaire = null;
                    else if (XNodeStagiaire.Name != typeDossierStagiaire)
                        XNodeStagiaire = null;
                }
                #endregion Stagiaire               

                #region Autres balises
                XmlNode? XNodeEmetteur = XdocInput.SelectSingleNode("//" + EnvelopeXmlTag.Emetteur.ToTagName());
                sirenEmetteur = XNodeEmetteur?.InnerText ?? string.Empty;
                #endregion

                #endregion Récupération des valeurs par transmition

                #region Enregistrement dans Sor
                EdiDossier eDI_DOSSIER = new EdiDossier
                {
                    RefDossierEtt = (XNodeReferenceEtt != null) ? XNodeReferenceEtt.InnerText : "",
                    TypeDossier = typeDossier,
                    NomFichier = sftpChemin,
                    IndTraite = true,
                    Anomalie = "Il n'est plus possible de rembourser de dossier sur les fonds FSPI"
                };
                eDI_DOSSIER.EdiStagiaires = eDI_STAGIAIREs.ToList();
                _contextImportEDI.Add(eDI_DOSSIER);
                _contextImportEDI.SaveChanges();
                #endregion
            }
            catch (Exception)
            {
                //_logService.WriteLog("Erreur lors du traitement du dossier : Ref ETT : " + (XNodeReferenceEtt != null) ? XNodeReferenceEtt.InnerText : "");
                //_logService.WriteLog("KO" + " : " + exc.Message + ((null != exc.StackTrace) ? ("\n" + exc.StackTrace) : ""), false);
                //// Ecriture dans le fichier de retour
                //if (!moElementBalisesXML.AlimenterXML(ref XdocOutput, ref Contenus, "", "", "", "Erreur technique lors de l'intégration : Dossier rejeté", typeDossier))
                //{
                //    _logService.WriteLog("Erreur sur CreateBaliseContenus pour le fichier " + sftpChemin + "\n Appel à moElementBalisesXML.Element_Contenu pour le stagiaire " +
                //        "0");
                //    return false;
                //}
                return false;
            }
            return true;
        }


        private SiretEtablissementDto GetSiretEtablissementDto(List<string> listSiret, NatureEtablissementEnum natureEtablissementEnum)
        {
            var result = new SiretEtablissementDto();
            List<string> listSiretInSor = new List<string>();
            List<string> listSiretInactif = new List<string>();
            try
            {
                // SIRET déjà présents dans Sor
                if(natureEtablissementEnum == NatureEtablissementEnum.Adherent)
                {
                    listSiretInSor = (from adh in _contextSorAkto.AdhEtablissements
                                      join ent in _contextSorAkto.AdhEntreprises on adh.IdEntreprise equals ent.Id
                                      where listSiret.Contains(ent.Siren + adh.Nic)
                                      select ent.Siren + adh.Nic).ToList();
                    listSiretInactif = (from adh in _contextSorAkto.AdhEtablissements
                        join ent in _contextSorAkto.AdhEntreprises on adh.IdEntreprise equals ent.Id
                        where listSiret.Contains(ent.Siren + adh.Nic)
                              && (adh.Actif == false)
                        select ent.Siren + adh.Nic).ToList();
                }
                else if(natureEtablissementEnum == NatureEtablissementEnum.OF)
                {
                    listSiretInSor = (from of in _contextSorAkto.OfEtablissements
                                      join ent in _contextSorAkto.OfEntreprises on of.IdEntreprise equals ent.Id
                                      where listSiret.Contains(ent.Siren + of.Nic)
                                      select ent.Siren + of.Nic).ToList();
                    listSiretInactif = (from of in _contextSorAkto.OfEtablissements
                                        join ent in _contextSorAkto.OfEntreprises on of.IdEntreprise equals ent.Id
                                        where listSiret.Contains(ent.Siren + of.Nic)
                                              && (of.Actif == false)
                                        select ent.Siren + of.Nic).ToList();                    
                }


                // Conserver seulement les SIRET qui ne sont pas déjà dans Sor
                var remainingSirets = listSiret.Where(x => !listSiretInSor.Contains(x)).ToList();

                // Récupérer les AdhEtablissements inactifs correspondants (dans Sor)
                result.InactifEtablissements = listSiretInactif;

                if (remainingSirets.Any())
                {
                    var listSiretInsee = _contextReferentiel.InseeStockEtablissements
                                                 .Where(x => remainingSirets.Contains(x.EtbIdSiret))
                                                 .ToList();

                    foreach (var x in listSiretInsee)
                    {
                        var voieParts = new[] { x.NumeroVoieEtablissement, x.TypeVoieEtablissement, x.LibelleVoieEtablissement }
                                        .Where(s => !string.IsNullOrWhiteSpace(s));
                        result.AdressesNouveauxSirets.Add(x.EtbIdSiret, new Adresse
                        {
                            CodePostal = x.CodePostalEtablissement,
                            Commune = x.LibelleCommuneEtablissement,
                            Voie = string.Join(" ", voieParts),
                            Complement = x.ComplementAdresseEtablissement
                        });
                    }

                    // Pour les SIRET restants qui n'ont pas d'adresse insee, ajouter null
                    var inseeSirets = listSiretInsee.Select(y => y.EtbIdSiret).ToHashSet();
                    foreach (var siret in remainingSirets.Where(x => !inseeSirets.Contains(x)))
                    {
                        result.AdressesNouveauxSirets.Add(siret, null);
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                _logService.WriteLog(ex.Message);
                return result;
            }
        }
       
        #endregion
        // DTO pour clarifier les données extraites
        private record XmlData(
            string RefEtt,
            XmlNodeList? StagiaireNode,
            XmlNode? IndFacDir,
            XmlNode? RegimeTva,
            XmlNode? MtCpForm,
            DateOnly? DateDebut,
            DateOnly? DateFin,
            decimal? Duree);
    }
}