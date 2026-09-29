using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Models;
using EDIImportSOR.Infrastructure;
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
using EDIImportSOR.Services;
using EDIImportSOR.Utils;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Renci.SshNet;
using Renci.SshNet.Sftp;
using System.Data;
using System.IO.Compression;
using System.Xml;
using System.Xml.Linq;


namespace EDIImportSOR.Service
{
    internal class EDIImportEnvoiDossiersService : IEDIImportEnvoiDossiersService
    {
        #region Declarations
        ImportEdiContext _contextImportEDI;
        ContextSorBackOffice _contextSorAkto;
        ReferentielContext _contextReferentiel;
        private readonly IXmlImportService _xmlElementService;
        private readonly IUtilsService _utilsService;
        private readonly ISftpClientFactory _sftpClientFactory;
        private readonly ISftpClientOperations _sftpClientOperations;
        private readonly IXmlPathsProvider _xmlPathsProvider;
        private readonly IMessageApiClient _apiMessage;
        private readonly ILogService _logService;
        private SftpClient sftp;
        //string? modeImport;
        List<TranscodageCsp>? tRANSCODAGE_CSPs;
        List<TranscodageNaturecontrat>? tRANSCODAGE_NATURECONTRATs;
        List<TranscodageModalitepedagogique>? tRANSCODAGE_MODALITEPEDAGOGIQUEs;
        List<TranscodageTypeformation>? tRANSCODAGE_TYPEFORMATIONS;
        List<TranscodageObjectifof>? tRANSCODAGE_OBJECTIFOFs;
        List<TranscodageObjectifformation>? tRANSCODAGE_OBJECTIFFORMATIONs;
        List<TranscodageNiveaucertification>? tRANSCODAGE_NIVEAUCERTIFICATIONs;
        List<TranscodageTypeQualification>? transcodageTypeQualifications;
        List<TranscodageOfInactif>? transcodageOfInactifs;
        private readonly IEDIImportRecupUidService _manageRecupUid;
        #endregion

        #region Constructeur
        public EDIImportEnvoiDossiersService(
            ImportEdiContext contextImportEDI,
            ContextSorBackOffice contextSorAkto,
            ReferentielContext contextReferentiel,
            IXmlImportService xmlElementService,
            IUtilsService utilsService,
            ISftpClientFactory sftpClientFactory,
            ISftpClientOperations sftpClientOperations,
            IXmlPathsProvider xmlPathsProvider,
            IEDIImportRecupUidService recupUidService,
            IMessageApiClient apiMessage,
            ILogService logService)
        {
            _contextImportEDI = contextImportEDI;
            _contextSorAkto = contextSorAkto;
            _contextReferentiel = contextReferentiel;
            _xmlElementService = xmlElementService;
            _utilsService = utilsService;
            _sftpClientFactory = sftpClientFactory;
            _sftpClientOperations = sftpClientOperations;
            _xmlPathsProvider = xmlPathsProvider;
            _manageRecupUid = recupUidService;
            _apiMessage = apiMessage;
            _logService = logService;
        }
        //
        #endregion

        #region Methodes
        /// <summary>
        /// Parcourir tous les répetroires du serveux sftp et envoyer les données à SOR
        /// </summary>
        public bool ImportEDIFichiersXML(NomEtapeEnum nomEtape)
        {
            // SFTP connections are created and connected per-call (not in the
            // constructor) and always disconnected/disposed via the finally
            // block below, even when an exception is thrown mid-processing.
            sftp = _sftpClientFactory.CreateClient();
            try
            {
                sftp.Connect();
                return ImportEDIFichiersXMLCore(nomEtape);
            }
            finally
            {
                try
                {
                    if (sftp.IsConnected)
                    {
                        sftp.Disconnect();
                    }
                }
                finally
                {
                    sftp.Dispose();
                }
            }
        }

        private bool ImportEDIFichiersXMLCore(NomEtapeEnum nomEtape)
        {
            try
            {
                string Exp_Ett = "";
                string Exp_ChemRep = "";
                string Exp_ChemRepRetour = "";
                string? sCheminFichiersZip = "";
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


                        List<ISftpFile> fichiers = new List<ISftpFile>();
                        
                        bExistZip = false;

                        fichiers.AddRange(_sftpClientOperations.ListDirectory(sftp, Exp_ChemRep, false));
                        sCheminFichiersZip = _xmlPathsProvider.CheminFichiersZip;
                        // Récupérer les fichiers xml dans les fichiers zip | formatter les fichiers zip interne en xml
                        foreach (SftpFile fileToDecompress in fichiers.Where(f => f.Name.EndsWith("zip")))
                        {
                            bExistZip = true;
                            zipFiles.Add(fileToDecompress.Name, new List<string>()); // Utilisé pour re-compresser l'ensemble des logs à la fin du traitement

                            // Télécharger & Décompresser le fichier zip en local

                            if (sCheminFichiersZip != null && !Directory.Exists(sCheminFichiersZip))
                                Directory.CreateDirectory(sCheminFichiersZip);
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
                                        while (sftp.Get(Exp_ChemRep + '/' + DecompressedFile.Name.Replace(".zip", ".xml")) == null) ;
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
                            sftp.Get(fileToDecompress.FullName).MoveTo(sCheminFTPDestinationArchivage + fileToDecompress.Name);


                            // On recharge la liste des fichiers pour intégrer les xml extraits
                            fichiers = sftp.ListDirectory(Exp_ChemRep).Where(e => !e.IsDirectory).ToList();
                        }

                        // Supprime le répertoire local des fichiers décompressés
                        if (bExistZip)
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
                        foreach (SftpFile sFileFTP in fichiers.Where(x => !x.Name.Contains("Etablissement_Groupe_")
                        ))
                        {                            
                            string sFileNameFTP = sFileFTP.Name;
                            if (!File.Exists(Path.Combine(_xmlPathsProvider.CheminFichiersOfInactif, sFileNameFTP.ToLower().Replace("xml", "txt"))))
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
                                                using (var xmlStream = sftp.OpenText(filePath))
                                                {
                                                    if (!_xmlElementService.ValidateXmlStream(xmlStream, sFileNameFTP, "Reception"))
                                                    {
                                                        bErreur = true;
                                                    }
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
                                    List<ISftpFile> returnList = sftp.ListDirectory(Exp_ChemRepRetour).Where(e => !e.IsDirectory).ToList();

                                    foreach (string file in returnList.Select(e => e.FullName))
                                    {
                                        // S'il existe un fichier de log correspondant à un fichier dézippé
                                        if (zip.Value.Exists(e => e.Contains(Path.GetFileNameWithoutExtension(file))))
                                        {
                                            // Ajout du fichier de log à l'archive
                                            ZipArchiveEntry entry = s.CreateEntry(Path.GetFileName(file), CompressionLevel.Fastest);

                                            using (Stream stream = entry.Open())
                                            {
                                                using (SftpFileStream fs = sftp.OpenRead(file))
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
                                    while (sftp.Get(Exp_ChemRepRetour + '/' + "LOG_" + zip.Key) == null) ;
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
                    // Disconnection is now handled centrally by ImportEDIFichiersXML's
                    // finally block, so that it also runs when an exception is thrown.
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
          
            var txtTmp = sftp.OpenText(sCheminFTP);

            XmlTextReader LireXml = new XmlTextReader(_utilsService.readFileAsUtf8Text(txtTmp));
            XmlElement? Contenu = null;
            XmlDocument XdocOutput = new XmlDocument();
            XmlDocument XdocInput = new XmlDocument();
            XmlNode? Xnode = null, nodeSirenEmetteur = null;
            XmlNodeList? XNodeObjets = null;
            string msFichierGenere = "";
            string cheminRepRetourFTP = _xmlPathsProvider.CheminRepRetourFTP;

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
                        if (!_xmlElementService.CreateXmlReturn(XdocOutput, ref Contenu, sFileName, ref msFichierGenere, cheminRepRetourFTP,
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
                   

                    XmlElement ErreurImport = XdocOutput.CreateElement(Constants.ErreurImport);
                    string sVal = "";
                    if (bErreur)
                    {
                        sVal = "Le fichier " + sFileName + " n'a pas été validé";
                        _logService.WriteLog(sVal);

                        // Crée la balise erreur
                        if (!_xmlElementService.CreerElementXML(XdocOutput, Contenu, ErreurImport, false, sVal))
                        {
                            _logService.WriteLog("Erreur à l'ajout dans le fichier XML");
                        }
                        XdocOutput.Save(msFichierGenere);
                        _sftpClientOperations.UploadAndArchive(sftp, sCheminFTP, msFichierGenere);
                        /* Gestion du fichier lu */
                        // Archivage du fichier lu
                        LireXml.Close();
                        _xmlElementService.ArchiverFichierCourant(sCheminFTP);
                        bContinuerTraitement = false;
                    }
                    else
                    {
                        if (!_xmlElementService.CreerElementXML(XdocOutput, Contenu, ErreurImport, false, sVal))
                        {
                            _logService.WriteLog("Erreur à l'ajout dans le fichier XML");
                        }
                    }
                }
                _logService.WriteLog("Importation du fichier : " + sFileName);
                XdocInput.Load(LireXml);
                Xnode = XdocInput.DocumentElement;

                nodeSirenEmetteur = Xnode.SelectSingleNode("//" + Constants.Emetteur);
                XNodeObjets = Xnode.SelectNodes("//" + Constants.Objet);               
               
                if (nomEtape == NomEtapeEnum.ImportDossier)
                {
                    sirenEmetteur = nodeSirenEmetteur != null ? nodeSirenEmetteur.InnerText : "";
                    if (Xnode != null && Xnode.SelectNodes("//.//Adherent") != null
                        && Xnode.SelectNodes("//.//Adherent").Count > 0 /*&& (Xnode.SelectNodes("//.//Adherent//Adresse") == null
                                                             || Xnode.SelectNodes("//.//Adherent//Adresse").Count == 0)*/
                                                             && Xnode.SelectNodes("//.//Adherent//SiretEtt") != null)

                    {
                        siretAdhDto = GetSiretEtablissementDto(Xnode.SelectNodes("//.//Adherent//SiretEtt").Cast<XmlNode>().Select(node => node.InnerText).Distinct().ToList(), NatureEtablissementEnum.Adherent);
                        if (siretAdhDto != null && siretAdhDto.AdressesNouveauxSirets!=null && siretAdhDto.AdressesNouveauxSirets.Any(x => x.Value == null))
                        {
                            siretEtabPpal = (from adh in _contextSorAkto.AdhEtablissements
                                             join ent in _contextSorAkto.AdhEntreprises on adh.IdEntreprise equals ent.Id
                                             where ent.Siren == sirenEmetteur && adh.Principal
                                             select ent.Siren + adh.Nic).FirstOrDefault() ?? "";
                        }
                    }
                    if (Xnode != null && Xnode.SelectNodes("//.//Prestataire") != null && Xnode.SelectNodes("//.//Prestataire").Count > 0
                                                             && Xnode.SelectNodes("//.//Prestataire//SiretPrestataire") != null)

                    {
                        siretOfDto = GetSiretEtablissementDto(Xnode.SelectNodes("//.//Prestataire//SiretPrestataire").Cast<XmlNode>().Select(node => node.InnerText).Distinct().ToList(), NatureEtablissementEnum.OF);
                      
                        var siretInactifsKnown = _contextImportEDI.TranscodageOfInactifs
                        .Select(x => x.OfInactif)
                        .ToList();

                        if (siretOfDto.InactifEtablissements.Any(x => !x.StartsWith("509432902") && !siretInactifsKnown.Contains(x)))
                        {
                            bContinuerTraitement = false;
                            string filePath = _xmlPathsProvider.CheminFichiersOfInactif;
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
                                XmlNode? xmlNodeImport = nodeObjet.SelectSingleNode(".//" + Constants.ObjetImport);

                                //	ETAPE 2s
                                XmlNodeList? xmlNodeDossier = null;
                                string sTypeDossier = xmlNodeImport != null ? xmlNodeImport.InnerText : "";

                                if (null != sTypeDossier)
                                {
                                    switch (sTypeDossier)
                                    {
                                        case Constants.DossierPlan: xmlNodeDossier = nodeObjet.SelectNodes(".//" + Constants.DossierPlan); break;
                                        case Constants.DossierFpe: xmlNodeDossier = nodeObjet.SelectNodes(".//" + Constants.DossierFpe); break;
                                        case Constants.DossierFspiCdii: xmlNodeDossier = nodeObjet.SelectNodes(".//" + Constants.DossierFspiCdii); break;
                                        case Constants.DossierPro: xmlNodeDossier = nodeObjet.SelectNodes(".//" + Constants.DossierPro); break;
                                        case Constants.DossierCdpi: xmlNodeDossier = nodeObjet.SelectNodes(".//" + Constants.DossierCdpi); break;
                                        case Constants.DossierCipi: xmlNodeDossier = nodeObjet.SelectNodes(".//" + Constants.DossierCipi); break;
                                        default: xmlNodeDossier = nodeObjet.SelectNodes(".//" + sTypeDossier); break;
                                    }
                                    if (xmlNodeDossier != null)
                                    {
                                        foreach (XmlNode doss in xmlNodeDossier)
                                        {
                                            if (nomEtape == NomEtapeEnum.ImportDossier)
                                            {
                                                if (sTypeDossier == Constants.DossierPlan || sTypeDossier == Constants.DossierFpe || sTypeDossier == Constants.DossierFspiCdii)
                                                {                                                   
                                                    if (!this.LireEtIntegrerAF(doss, siretAdhDto, siretEtabPpal, sTypeDossier, adherent, sFileName, sCheminFTP, ref sirenEmetteur))
                                                    {
                                                        _logService.WriteLog("KO : LireEtIntegrerAF");
                                                    }
                                                }
                                                else if (sTypeDossier == Constants.DossierPro || sTypeDossier == Constants.DossierCipi || sTypeDossier == Constants.DossierCdpi)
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
                                                (sTypeDossier == Constants.DossierPlan || sTypeDossier == Constants.DossierFpe || sTypeDossier == Constants.DossierFspiCdii))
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
                                    XmlNode nodeEmetteur = XdocOutput.SelectSingleNode("//" + Constants.Emetteur);

                                    if (null != nodeEmetteur)
                                        nodeEmetteur.InnerText = sirenEmetteur;

                                    XdocOutput.Save(msFichierGenere);
                                    _utilsService.BackUp(msFichierGenere, _xmlPathsProvider.CheminFichiersXMLArchive);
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

                XmlNode? XNodeReferenceEtt = nodePec.SelectSingleNode(Constants.ReferenceEtt);               
                if (_contextImportEDI.EdiDossiers.Any(x => x.RefDossierEtt == XNodeReferenceEtt.InnerText
                                                    && x.TypeDossier == typeDossier && x.NomFichier.Contains(sFileName)                                                    
                                                    && !string.IsNullOrEmpty(x.UidCode)))
                {
                    return true;
                }
                #region Récupèration des valeurs par transmition

                // Récupération des valeurs via Xpath
                #region MetierAF
                XmlNode?
                    XNodeDuree = nodePec.SelectSingleNode(Constants.DureeD),
                    XNodeTypFormation = nodePec.SelectSingleNode(Constants.TypFormation),
                    XNodeDateDebut = nodePec.SelectSingleNode(Constants.DateDebut),
                    XNodeDateFin = nodePec.SelectSingleNode(Constants.DateFin),
                    XNodeIntitForm = nodePec.SelectSingleNode(Constants.IntituleFormation),
                    XNodeIndFacDir = nodePec.SelectSingleNode(Constants.IndFactureDirecte),
                    XNodeRegimeTVA = nodePec.SelectSingleNode(Constants.RegimeTvaOf),
                    XNodeMtCpFormD = nodePec.SelectSingleNode(Constants.MtCpFormationD),
                    XNodeMtFraisFormD = nodePec.SelectSingleNode(Constants.MtFraisFormateurD),
                    XNodeMtFraisDiversD = nodePec.SelectSingleNode(Constants.MtFraisDiversD),
                    XNodeMtSalaireFormateur = nodePec.SelectSingleNode(Constants.MtSalaireFormateurD),
                    XNodeCommentaireD = nodePec.SelectSingleNode(Constants.CommentaireD),
                    XNodeModalitePedagogique = nodePec.SelectSingleNode(Constants.ModalitePedagogique),
                    XNodeTypeFormation = nodePec.SelectSingleNode(Constants.TypeFormation),
                    XNodeDureeFOAD = nodePec.SelectSingleNode(Constants.DureeFOAD),
                    XNodeQualificationVisee = nodePec.SelectSingleNode(Constants.QualificationVisee),
                    XNodeCertifiant = nodePec.SelectSingleNode(Constants.Certifiant),
                    XNodeRNCP = nodePec.SelectSingleNode(Constants.RNCP),
                    XNodeFormacode = nodePec.SelectSingleNode(Constants.Formacode),
                    XNodeDomaine = nodePec.SelectSingleNode(Constants.Domaine),
                    XNodeNiveauVise = nodePec.SelectSingleNode(Constants.NiveauVise),
                    XNodeObjectifOf = nodePec.SelectSingleNode(Constants.ObjectifOf),
                    XNodeObjectifFormation = nodePec.SelectSingleNode(Constants.ObjectifFormation);
                #endregion MetierAF

                #region Adresse Lieu de formation
                XmlNode XNodeAdresseLF = (null != nodePec) ? nodePec.SelectSingleNode(Constants.AdresseLieuFormation) : null;
                XmlNode XNodeCplAdr1LF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(Constants.CplAdr1) : null,
                    XNodeCplAdr2LF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(Constants.CplAdr2) : null,
                    XNodeNumVoieLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(Constants.NumVoie) : null,
                    XNodeBisTerLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(Constants.BisTer) : null,
                    XNodeTypeVoieLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(Constants.TypVoie) : null,
                    XNodeNomVoieLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(Constants.NomVoie) : null,
                    XNodeCPLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(Constants.CP) : null,
                    XNodeVilleLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(Constants.Ville) : null,
                    XNodePaysLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(Constants.Pays) : null,
                    XNodeMentionPartLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(Constants.MentionPart) : null,
                    XNodeLocalisationLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(Constants.Localisation) : null,
                    XNodeCommentaireLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(Constants.CommentaireA) : null;
                #endregion Adresse (Prestataire)

                #region Adhérent
                XmlNode? XNodeAdherent = nodePec.SelectSingleNode(Constants.Adherent);
                if (XNodeAdherent == null)
                    _logService.WriteLog("KO : La balise Adhérent est absente dans le fichier " + sFileName);
                XmlNode? XNodeSiretA = (null != XNodeAdherent) ? XNodeAdherent.SelectSingleNode(Constants.SiretA) : null;
                #endregion Adhérent                

                #region Contact
                XmlNode? XNodeContact = nodePec.SelectSingleNode(Constants.Contact);
                XmlNode? XNodeNomC = (null != XNodeContact) ? XNodeContact.SelectSingleNode(Constants.NomC) : null;
                XmlNode? XNodePrenomC = (null != XNodeContact) ? XNodeContact.SelectSingleNode(Constants.PrenomC) : null;
                XmlNode? XNodeMail = (null != XNodeContact) ? XNodeContact.SelectSingleNode(Constants.Mail) : null;
                XmlNode? XNodeCiviliteC = (null != XNodeContact) ? XNodeContact.SelectSingleNode(Constants.CiviliteC) : null;
                #endregion Contact

                #region Adresse (ETT)
                XmlNode? XNodeAdresseA = (null != XNodeAdherent) ? XNodeAdherent.SelectSingleNode(Constants.AdresseA) : null;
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
                    XNodeCplAdr1E = XNodeAdresseA.SelectSingleNode(Constants.CplAdr1);
                    XNodeCplAdr2E = XNodeAdresseA.SelectSingleNode(Constants.CplAdr2);
                    XNodeNumVoieE = XNodeAdresseA.SelectSingleNode(Constants.NumVoie);
                    XNodeBisTerE = XNodeAdresseA.SelectSingleNode(Constants.BisTer);
                    XNodeTypeVoieE = XNodeAdresseA.SelectSingleNode(Constants.TypVoie);
                    XNodeNomVoieE = XNodeAdresseA.SelectSingleNode(Constants.NomVoie);
                    XNodeCPE = XNodeAdresseA.SelectSingleNode(Constants.CP);
                    XNodeVilleE = XNodeAdresseA.SelectSingleNode(Constants.Ville);
                    XNodePaysE = XNodeAdresseA.SelectSingleNode(Constants.Pays);
                    XNodeMentionPartE = XNodeAdresseA.SelectSingleNode(Constants.MentionPart);
                    XNodeLocalisationE = XNodeAdresseA.SelectSingleNode(Constants.Localisation);
                    XNodeCommentaireAE = XNodeAdresseA.SelectSingleNode(Constants.CommentaireA);
                }
                #endregion Adresse (ETT)

                #region Prestataire
                XmlNode XNodePrestataire = nodePec.SelectSingleNode(Constants.Prestataire);
                XmlNode XNodeSiretP = (null != XNodePrestataire) ? XNodePrestataire.SelectSingleNode(Constants.SiretP) : null;
                XmlNode XNodeLibLong = (null != XNodePrestataire) ? XNodePrestataire.SelectSingleNode(Constants.LibLong) : null;
                XmlNode XNodeNomCommercial = (null != XNodePrestataire) ? XNodePrestataire.SelectSingleNode(Constants.NomCommercial) : null;
                XmlNode XNodeNumeroActivite = (null != XNodePrestataire) ? XNodePrestataire.SelectSingleNode(Constants.NumeroActivite) : null;
                XmlNode XNodeCommentaireP = (null != XNodePrestataire) ? XNodePrestataire.SelectSingleNode(Constants.CommentaireP) : null;

                #endregion Prestataire

                #region Adresse (Prestataire)
                XmlNode XNodeAdresseP = (null != XNodePrestataire) ? XNodePrestataire.SelectSingleNode(Constants.AdresseP) : null;
                XmlNode XNodeCplAdr1P = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(Constants.CplAdr1) : null,
                    XNodeCplAdr2P = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(Constants.CplAdr2) : null,
                    XNodeNumVoieP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(Constants.NumVoie) : null,
                    XNodeBisTerP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(Constants.BisTer) : null,
                    XNodeTypeVoieP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(Constants.TypVoie) : null,
                    XNodeNomVoieP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(Constants.NomVoie) : null,
                    XNodeCPP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(Constants.CP) : null,
                    XNodeVilleP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(Constants.Ville) : null,
                    XNodePaysP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(Constants.Pays) : null,
                    XNodeMentionPartP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(Constants.MentionPart) : null,
                    XNodeLocalisationP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(Constants.Localisation) : null,
                    XNodeCommentaireAP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(Constants.CommentaireA) : null;
                #endregion Adresse (Prestataire)

                #region Stagiaire
                XmlNode? XNodeStagiaire = null;
                switch (typeDossier)
                {
                    case Constants.DossierPlan:
                        XNodeStagiaire = nodePec.SelectSingleNode(Constants.StagiairePec);
                        typeDossierStagiaire = Constants.StagiairePec;
                        break;
                    case Constants.DossierFpe:
                        XNodeStagiaire = nodePec.SelectSingleNode(Constants.StagiaireFpe);
                        typeDossierStagiaire = Constants.StagiaireFpe;
                        break;
                    case Constants.DossierFspiCdii:
                        XNodeStagiaire = nodePec.SelectSingleNode(Constants.StagiaireFspiCDII);
                        typeDossierStagiaire = Constants.StagiaireFspiCDII;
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
                List<Salarie> salaries = GetListeStagiairesFromBalise(XNodeStagiaire, typeDossierStagiaire, dureeFormation, dateDebut ?? new DateTime(), dateFin ?? new DateTime(), ref typePublic);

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

                #region MetierAF


                actionFormation = new ActionFormationDto
                {
                    DispositifE = Model.Enums.DispositifEnum.AF,
                    SousDispositifE = typeDossier == Constants.DossierPlan ? Model.Af.Enums.SousDispositifEnum.ActionStandard : Model.Af.Enums.SousDispositifEnum.AfFpe,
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
                if (typeDossier == Constants.DossierPlan)
                    financement.ModePriseEnChargeResteE = ResteChargeContributionEnum.Investissement;
                else if (typeDossier == Constants.DossierFpe)
                    financement.ModePriseEnChargeResteE = ResteChargeContributionEnum.FPE;
                if (typeDossier == Constants.DossierFspiCdii)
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
                    RegimeTVA = XNodeRegimeTVA != null ? decimal.Parse(XNodeRegimeTVA.InnerText.Replace(".", ",")) : null,
                    Certifiant = XNodeCertifiant != null && XNodeCertifiant.InnerText == "1",                    
                    Duree = dureeFormation,
                    FraisAnnexesSalarie = GetFraisByModule(fraisAnnexesTousSalaries),
                    FraisPedagogiques = GetFraisByModule(fraisPedagogiquesTousSalaries),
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
                if (XNodeModalitePedagogique != null && XNodeModalitePedagogique.InnerText != ""
                    && tRANSCODAGE_MODALITEPEDAGOGIQUEs != null && tRANSCODAGE_MODALITEPEDAGOGIQUEs.Any(x => x.IdTt.ToString() == XNodeModalitePedagogique.InnerText))
                {
                    module.ModalitePedagogiqueE = (ModalitePedagogiqueEnum)tRANSCODAGE_MODALITEPEDAGOGIQUEs.Where(x => x.IdTt.ToString() == XNodeModalitePedagogique.InnerText).First().IdEnum;
                }
                else
                {
                    module.ModalitePedagogiqueE = ModalitePedagogiqueEnum.Presentielle;
                }
                if (XNodeQualificationVisee != null && XNodeQualificationVisee.InnerText != ""
                    && tRANSCODAGE_TYPEFORMATIONS != null && transcodageTypeQualifications.Any(x => x.IdTt.ToString() == XNodeQualificationVisee.InnerText))
                {
                    module.TypeFormationE = (TypeFormationEnum)transcodageTypeQualifications.Where(x => x.IdTt.ToString() == XNodeQualificationVisee.InnerText).First().IdEnum;
                }
                else
                    module.TypeQualificationE = TypeSanctionEnum.AttestationStage;
                if (XNodeTypeFormation != null && XNodeTypeFormation.InnerText != ""
                    && tRANSCODAGE_TYPEFORMATIONS != null && tRANSCODAGE_TYPEFORMATIONS.Any(x => x.IdTt.ToString() == XNodeTypeFormation.InnerText))
                {
                    module.TypeFormationE = (TypeFormationEnum)tRANSCODAGE_TYPEFORMATIONS.Where(x => x.IdTt.ToString() == XNodeTypeFormation.InnerText).First().IdEnum;
                }
                if (XNodeObjectifOf != null && XNodeObjectifOf.InnerText != ""
                    && tRANSCODAGE_OBJECTIFOFs != null && tRANSCODAGE_OBJECTIFOFs.Any(x => x.IdTt.ToString() == XNodeObjectifOf.InnerText))
                {
                    module.ObjectifPrestataireE = (ObjectifPrestataireEnum)tRANSCODAGE_OBJECTIFOFs.Where(x => x.IdTt.ToString() == XNodeObjectifOf.InnerText).First().IdEnum;
                }
                if (XNodeNiveauVise != null && XNodeNiveauVise.InnerText != ""
                    && tRANSCODAGE_NIVEAUCERTIFICATIONs != null && tRANSCODAGE_NIVEAUCERTIFICATIONs.Any(x => x.IdTt.ToString() == XNodeNiveauVise.InnerText))
                {
                    module.NiveauCertificationViseeE = (NiveauDiplomeEnum)tRANSCODAGE_NIVEAUCERTIFICATIONs.Where(x => x.IdTt.ToString() == XNodeNiveauVise.InnerText).First().IdEnum;
                }

                #region Formation
                Formation formation = new Formation
                {
                    Modules = new List<Model.Af.Models.Module> { module },
                    ReferenceFormationInterneEntreprise = (XNodeReferenceEtt != null) ? XNodeReferenceEtt.InnerText : ""
                };
                if (XNodeObjectifFormation != null && XNodeObjectifFormation.InnerText != ""
                   && tRANSCODAGE_OBJECTIFFORMATIONs != null && tRANSCODAGE_OBJECTIFFORMATIONs.Any(x => x.IdTt.ToString() == XNodeObjectifFormation.InnerText))
                {
                    formation.ObjectifFormationE = (ObjectifFormationEnum)tRANSCODAGE_OBJECTIFFORMATIONs.Where(x => x.IdTt.ToString() == XNodeObjectifFormation.InnerText).First().IdEnum;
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
                    var retour = _apiMessage.CallAsync(jSonDossier, MessageApiEndpoint.Formation, MessageApiMethod.Post).GetAwaiter().GetResult();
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
            catch (Exception exc)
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
            var refEtt = nodePec.SelectSingleNode(Constants.ReferenceEtt)?.InnerText ?? "";
            var stagiaireNode = ObtenirNoeudStagiaire(nodePec, typeDossier);
            var indFacDir = nodePec.SelectSingleNode(Constants.IndFactureDirecte);
            var regimeTva = nodePec.SelectSingleNode(Constants.RegimeTvaOf);
            var mtCpForm = nodePec.SelectSingleNode(Constants.MtCpFormationD);
            var dateDebut = TryParseDate(nodePec.SelectSingleNode(Constants.DateDebut));
            var dateFin = TryParseDate(nodePec.SelectSingleNode(Constants.DateFin));
            var duree = TryParseDecimal(nodePec.SelectSingleNode(Constants.DureeD));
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
            var stagiaireXPath = typeDossier switch
            {
                Constants.DossierPlan => Constants.StagiairePec,
                Constants.DossierFpe => Constants.StagiaireFpe,
                Constants.DossierFspiCdii => Constants.StagiaireFspiCDII,
                _ => null
            };
            return stagiaireXPath != null ? nodePec.SelectNodes(stagiaireXPath) : null;
        }

        private EdiDossier? RechercherDossierEdi(string refEtt, string sftpChemin)
        {
            return _contextImportEDI.EdiDossiers
                .Include(x => x.EdiStagiaires)
                .Where(x => (!x.IndTraiteDr.HasValue || !x.IndTraiteDr.Value)
                    && (x.TypeDossier == Constants.DossierPlan || x.TypeDossier == Constants.DossierFpe || x.TypeDossier == Constants.DossierFspiCdii)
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
                _manageRecupUid.RecuperationResultatsEnvoiDossier(dossierEdi, out _);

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
            var listFraisDR = GetListeFraisDRFromBaliseStagiaire(xmlData.StagiaireNode, tauxTva, typeDossier, disDossier, idModule, dossierEdi.EdiStagiaires.ToList(), out attestationDRs);

            TraiterMontantCp(nodePec, listFraisDR, disDossier, tauxTva, idModule);
            RemplirDatesAttestation(attestationDRs, xmlData);

            return listFraisDR;
        }

        private void TraiterMontantCp(XmlNode nodePec, List<FraisDR> listFraisDR, DisDossier disDossier, decimal tauxTva, int idModule)
        {
            var hasCPParStagiaire = listFraisDR.Any(x => x.SousNatureFraisE == SousNatureFraisEnum.MontantCp);
            var totalCPDemande = listFraisDR.Where(x => x.SousNatureFraisE == SousNatureFraisEnum.MontantCp).Sum(x => x.MontantDemande);

            if (!hasCPParStagiaire || totalCPDemande == 0)
            {
                var montantCPDossier = TryParseDecimal(nodePec.SelectSingleNode(Constants.MtCpFormationD)) ?? 0;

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

        private void RemplirDatesAttestation(List<AttestationDR> attestationDRs, XmlData xmlData)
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
                IdGuhDossier = typeDossier == Constants.DossierPlan ? disDossier.IdOrgSiteAffecte : 587,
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
            var retour = _apiMessage.CallAsync(jSonDR, MessageApiEndpoint.Remboursement, MessageApiMethod.Post).GetAwaiter().GetResult();

            dossierEdi.JsonDrenvoye = jSonDR;
            dossierEdi.DateEnvoiDr = DateTime.Now;
            dossierEdi.IndTraite = true;

            if (!string.IsNullOrEmpty(retour.Uid))
                dossierEdi.UidCodeDr = retour.Uid;
            else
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
                string nom, prenom, referenceStagiaire;
                DateTime? datenaissance;
                string? uid = null;
                long id_of, id_moduleFExt = 0, id_moduleBilanPos = 0, id_module_ppal = 0, id_salarie = 0;
                decimal tauxcproFExt = 0, tauxcproBilan = 0;
                bool indErreurSaisieTypeCout, indRAC = false;
                DispositifEnum dispositif = (typeDossier == Constants.DossierPro ? DispositifEnum.CPRO : DispositifEnum.CXPI);
                var typeCoutMdlExterne = new[] { 9, 153/*, 64, 182*/ };
                var typeCoutMdlBilan = new[] { 150, 175 };
                #region Récupèration des valeurs par transmition

                // Récupération des valeurs via Xpath

                #region MetierPro

                XmlNode XNodeReferenceAtp = nodeATP.SelectSingleNode(Constants.ReferenceAtp),
                    XNodeCommentaireAtp = nodeATP.SelectSingleNode(Constants.CommentairesAtp);

                #endregion MetierPro

                #region Atp contrat

                XmlNode XNodeAtpContrat = nodeATP.SelectSingleNode(Constants.AtpContrat);

                while (XNodeAtpContrat != null)
                {
                    indErreurSaisieTypeCout = false;
                    #region Récupération des valeurs via Xpath                   

                    XmlNode XNodeReferenceStagiaire = XNodeAtpContrat.SelectSingleNode(Constants.ReferenceStagiaireAtp),
                        XNodeReferenceContratAtp = XNodeAtpContrat.SelectSingleNode(Constants.ReferenceContratAtp),
                        XNodeReferenceEttAtp = XNodeAtpContrat.SelectSingleNode(Constants.ReferenceEttAtp),
                        XNodeReferenceFafttAtp = XNodeAtpContrat.SelectSingleNode(Constants.ReferenceFafttAtp),
                        XNodeNomStagiaireAtp = XNodeAtpContrat.SelectSingleNode(Constants.NomStagiaireAtp),
                        XNodePrenomStagiaireAtp = XNodeAtpContrat.SelectSingleNode(Constants.PrenomStagiaireAtp),
                        XNodeDateNaissAtp = XNodeAtpContrat.SelectSingleNode(Constants.DateNaissAtp),
                        XNodeDetailAtpPro = XNodeAtpContrat.SelectSingleNode(Constants.DetailAtpPro),
                        XNodeDetailCoutsReels = XNodeAtpContrat.SelectSingleNode(Constants.DetailCoutsReels);

                    #endregion Récupération des valeurs via Xpath

                    #region Alimentation des classes
                   

                    var refDossier = (null != XNodeReferenceFafttAtp) ? XNodeReferenceFafttAtp.InnerText : null;
                    if (!string.IsNullOrEmpty(refDossier) && int.TryParse(refDossier, out int value))
                        refDossier += "TT";

                    EdiDossier? dossierEdi = _contextImportEDI.EdiDossiers
                  .Include(x => x.EdiStagiaires)
                  .Where(x => (x.TypeDossier == Constants.DossierPro|| x.TypeDossier == Constants.DossierCdpi|| x.TypeDossier == Constants.DossierCipi)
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

                                    XmlNode XNodeDatDebDetAtp = XNodeDetailAtpPro.SelectSingleNode(Constants.DateDebutDetAtp),
                                            XNodeDatDebFinAtp = XNodeDetailAtpPro.SelectSingleNode(Constants.DateFinDetAtp),
                                            XNodeDureeFormExtDetAtp = XNodeDetailAtpPro.SelectSingleNode(Constants.DureeFormExtDetAtp),
                                            XNodeDureeFormEntDetAtp = XNodeDetailAtpPro.SelectSingleNode(Constants.DureeFormEntDetAtp),
                                            XNodeDureeBilanDetAtp = XNodeDetailAtpPro.SelectSingleNode(Constants.DureeBilanDetAtp),
                                            XNodeDureeSfiDetAtp = XNodeDetailAtpPro.SelectSingleNode(Constants.DureeSfiDetAtp),
                                            XNodeDureeAccExtDetAtp = XNodeDetailAtpPro.SelectSingleNode(Constants.DureeAccExtDetAtp),
                                            XNodeDureeAccIntDetAtp = XNodeDetailAtpPro.SelectSingleNode(Constants.DureeAccIntDetAtp),
                                            XNodeDureeEvalExtDetAtp = XNodeDetailAtpPro.SelectSingleNode(Constants.DureeEvalExtDetAtp),
                                            XNodeDureeEvalIntDetAtp = XNodeDetailAtpPro.SelectSingleNode(Constants.DureeEvalIntDetAtp),
                                            XNodePrestataireDetAtp = XNodeDetailAtpPro.SelectSingleNode(Constants.PrestataireAtp);

                                    XmlNode XNodeSiretPrestataireDetAtp = (null != XNodePrestataireDetAtp) ? XNodePrestataireDetAtp.SelectSingleNode(Constants.SiretPrestataireAtp) != null
                                        ? XNodePrestataireDetAtp.SelectSingleNode(Constants.SiretP) : XNodePrestataireDetAtp.SelectSingleNode(Constants.Siret) : null;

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

                                    if (XNodeDetailAtpPro == null || XNodeDetailAtpPro.Name != Constants.DetailAtpPro)
                                        XNodeDetailAtpPro = null;
                                }
                                if (indErreurSaisieTypeCout)
                                {
                                    eDI_DOSSIER.Anomalie = "Il ne faut remplir que les durées de la formation externe et du bilan.";
                                }
                                Financement? financement = null;
                                if (XNodeDetailCoutsReels != null)
                                {
                                    
                                    XmlNode? XNodeResteACharge = XNodeDetailCoutsReels.SelectSingleNode(Constants.ResteACharge);
                                    if (XNodeResteACharge != null && XNodeResteACharge.InnerText != "")
                                    {
                                        financement = new Financement { ModePriseEnChargeResteE = (ResteChargeContributionEnum)int.Parse(XNodeResteACharge.InnerText) };
                                    }
                                    fraisDRs.AddRange(GetFraisCoutsReelsATP(XNodeDetailCoutsReels, id_module_ppal, id_salarie, dispositif));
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
                                        var retour = _apiMessage.CallAsync(jSonEnvoye, MessageApiEndpoint.Remboursement, MessageApiMethod.Post).GetAwaiter().GetResult();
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
                    else if (XNodeAtpContrat.Name != Constants.AtpContrat)
                        XNodeAtpContrat = null;
                }

                #endregion Atp contrat			

                #endregion Récupération des valeurs par transmition                             
            }
            catch (Exception exc)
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
                ActionFormationDto actionFormation;
                string? typeDossierStagiaire = "";
                List<Frais> listFrais = new List<Frais>();
                #region Récupèration des valeurs par transmition

                // Récupération des valeurs via Xpath

                XmlNode? XNodeReferenceEtt = nodePec.SelectSingleNode(Constants.ReferenceEtt);

                #region Stagiaire
                XmlNode? XNodeStagiaire = null;
                switch (typeDossier)
                {
                    case Constants.DossierFspi:
                        XNodeStagiaire = nodePec.SelectSingleNode(Constants.StagiaireFspi);
                        typeDossierStagiaire = Constants.StagiaireFspi;
                        break;
                    default: break;
                }
                List<EdiStagiaire> eDI_STAGIAIREs = new List<EdiStagiaire>();
                while (XNodeStagiaire != null)
                {

                    XmlNode? XNodesRefStagiaire = XNodeStagiaire.SelectSingleNode(Constants.RefStagiaire);

                    eDI_STAGIAIREs.Add(new EdiStagiaire { RefStagiaireEtt = XNodesRefStagiaire != null ? XNodesRefStagiaire.InnerText : "" });
                    XNodeStagiaire = XNodeStagiaire.NextSibling;
                    if (XNodeStagiaire == null)
                        XNodeStagiaire = null;
                    else if (XNodeStagiaire.Name != typeDossierStagiaire)
                        XNodeStagiaire = null;
                }
                #endregion Stagiaire               

                #region Autres balises
                XmlNode? XNodeEmetteur = XdocInput.SelectSingleNode("//" + Constants.Emetteur);
                sirenEmetteur = (XNodeEmetteur != null) ? XNodeEmetteur.InnerText : null;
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
            catch (Exception exc)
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


        private List<Salarie> GetListeStagiairesFromBalise(XmlNode? XNodeStagiaire, string typeDossierStagiaire, decimal dureeFormationDossier,DateTime debut, DateTime fin, ref TypePublicEnum typePublic)
        {
            List<Salarie> stagiaires = new List<Salarie>();
            try
            {
               
                while (XNodeStagiaire != null)
                {
                    Frais fraisCp = new Frais
                    {
                        BaseCalculE = BaseCalculEnum.Montant,
                        ModeE = ModeFraisNatureEnum.Pedagogique,
                        NatureE = NatureFraisEnum.Pedagogique,
                        Montant = 0,
                        Quantite = 1
                    };
                    Frais fraisRepas = new Frais
                    {
                        BaseCalculE = BaseCalculEnum.QuantiteMntGlobal,
                        ModeE = ModeFraisNatureEnum.Annexe,
                        NatureE = NatureFraisEnum.Repas,
                        Montant = 0,
                        Quantite = 0
                    };
                    Frais fraisHebergement = new Frais
                    {
                        BaseCalculE = BaseCalculEnum.QuantiteMntGlobal,
                        ModeE = ModeFraisNatureEnum.Annexe,
                        NatureE = NatureFraisEnum.Hebergement,
                        Montant = 0,
                        Quantite = 0
                    };
                    Frais fraisTransport = new Frais
                    {
                        BaseCalculE = BaseCalculEnum.Montant,
                        ModeE = ModeFraisNatureEnum.Annexe,
                        NatureE = NatureFraisEnum.Transport,
                        Montant = 0,
                        Quantite = 1
                    };
                    Frais fraisDivers = new Frais
                    {
                        BaseCalculE = BaseCalculEnum.Montant,
                        ModeE = ModeFraisNatureEnum.Annexe,
                        NatureE = NatureFraisEnum.Divers,
                        Montant = 0,
                        Quantite = 1
                    };

                    #region Récupération des valeurs via Xpath
                    XmlNode? XNodesRefStagiaire = XNodeStagiaire.SelectSingleNode(Constants.RefStagiaire);
                    XmlNode? XNodesINSEE = XNodeStagiaire.SelectSingleNode(Constants.Insee);
                    XmlNode? XNodesNirTemporaire = XNodeStagiaire.SelectSingleNode(Constants.NirTemporaire);
                    XmlNode? XNodesNom = XNodeStagiaire.SelectSingleNode(Constants.NomS);
                    XmlNode? XNodesPrenom = XNodeStagiaire.SelectSingleNode(Constants.PrenomS);
                    XmlNode? XNodesNomjeuneFille = XNodeStagiaire.SelectSingleNode(Constants.NomJeuneFille);
                    XmlNode? XNodesSexe = XNodeStagiaire.SelectSingleNode(Constants.Sexe);
                    XmlNode? XNodesCivilite = XNodeStagiaire.SelectSingleNode(Constants.Civilite);
                    XmlNode? XNodesDateNaissance = XNodeStagiaire.SelectSingleNode(Constants.Datenaissance);
                    XmlNode? XNodesIdCps = XNodeStagiaire.SelectSingleNode(Constants.IdCps);
                    XmlNode? XNodesPublic = XNodeStagiaire.SelectSingleNode(Constants.Public);
                    XmlNode? XNodesTypeContrat = XNodeStagiaire.SelectSingleNode(Constants.CtrtTravail);
                    XmlNode? XNodesDureeS = XNodeStagiaire.SelectSingleNode(Constants.DureeS);
                    XmlNode? XNodesTauxHorsCp = XNodeStagiaire.SelectSingleNode(Constants.TauxHorsCP);
                    //XmlNode? XNodesTauxAvecCp = XNodeStagiaire.SelectSingleNode(Constants.TauxAvecCP);
                    //XmlNode? XNodesMtHorsCp = XNodeStagiaire.SelectSingleNode(Constants.MontantHorsCP);
                    //XmlNode? XNodesMtAvecCp = XNodeStagiaire.SelectSingleNode(Constants.MontantAvecCP);
                    XmlNode? XNodesTauxCharge = XNodeStagiaire.SelectSingleNode(Constants.TauxCharge);
                    XmlNode? XNodesMtTotalRemu = XNodeStagiaire.SelectSingleNode(Constants.MtTotalRemu);
                    //XmlNode? XNodesMtAllocation = XNodeStagiaire.SelectSingleNode(Constants.MtAllocation);
                    XmlNode? XNodesMtRepas = XNodeStagiaire.SelectSingleNode(Constants.MtRepas);
                    XmlNode? XNodesNbrRepas = XNodeStagiaire.SelectSingleNode(Constants.NbrRepas);
                    XmlNode? XNodesMtNuit = XNodeStagiaire.SelectSingleNode(Constants.MtNuit);
                    XmlNode? XNodesNbrNuit = XNodeStagiaire.SelectSingleNode(Constants.NbrNuit);
                    XmlNode? XNodesMtPtDej = XNodeStagiaire.SelectSingleNode(Constants.MtPtDej);
                    XmlNode? XNodesNbrPtDej = XNodeStagiaire.SelectSingleNode(Constants.NbrPtDej);
                    XmlNode? XNodesMtTransport = XNodeStagiaire.SelectSingleNode(Constants.MtTransport);
                    XmlNode? XNodesMtCpFormS = XNodeStagiaire.SelectSingleNode(Constants.MtCpFormationS);
                    XmlNode? XNodesMtFraisFormS = XNodeStagiaire.SelectSingleNode(Constants.MtFraisFormateurS);
                    XmlNode? XNodesMtFraisDivS = XNodeStagiaire.SelectSingleNode(Constants.MtFraisDiversS);
                    XmlNode? XNodesBOETH = XNodeStagiaire.SelectSingleNode(Constants.BOETH);
                    //XmlNode? XNodesDureeRealisation = XNodeStagiaire.SelectSingleNode(Constants.DureeRealisation);
                    //XmlNode? XNodesMtPrimeConges = XNodeStagiaire.SelectSingleNode(Constants.MtPrimeConges);
                    XmlNode? XNodesMtSalaireFormateur = XNodeStagiaire.SelectSingleNode(Constants.MtSalaireFormateurS);
                    XmlNode? XNodesNiveauFormation = XNodeStagiaire.SelectSingleNode(Constants.NiveauFormation);
                    //XmlNode? XNodesObentionCertification = XNodeStagiaire.SelectSingleNode(Constants.ObentionCertification);

                    #region Adresse stagiaire
                    XmlNode XNodeAdresseS = (null != XNodeStagiaire) ? XNodeStagiaire.SelectSingleNode(Constants.AdresseS) : null;
                    XmlNode XNodeCplAdr1S = (null != XNodeAdresseS) ? XNodeAdresseS.SelectSingleNode(Constants.CplAdr1) : null,
                        XNodeCplAdr2S = (null != XNodeAdresseS) ? XNodeAdresseS.SelectSingleNode(Constants.CplAdr2) : null,
                        XNodeNumVoieS = (null != XNodeAdresseS) ? XNodeAdresseS.SelectSingleNode(Constants.NumVoie) : null,
                        XNodeBisTerS = (null != XNodeAdresseS) ? XNodeAdresseS.SelectSingleNode(Constants.BisTer) : null,
                        XNodeTypeVoieS = (null != XNodeAdresseS) ? XNodeAdresseS.SelectSingleNode(Constants.TypVoie) : null,
                        XNodeNomVoieS = (null != XNodeAdresseS) ? XNodeAdresseS.SelectSingleNode(Constants.NomVoie) : null,
                        XNodeCPS = (null != XNodeAdresseS) ? XNodeAdresseS.SelectSingleNode(Constants.CP) : null,
                        XNodeVilleS = (null != XNodeAdresseS) ? XNodeAdresseS.SelectSingleNode(Constants.Ville) : null,
                        XNodePaysS = (null != XNodeAdresseS) ? XNodeAdresseS.SelectSingleNode(Constants.Pays) : null,
                        XNodeMentionPartS = (null != XNodeAdresseS) ? XNodeAdresseS.SelectSingleNode(Constants.MentionPart) : null,
                        XNodeLocalisationS = (null != XNodeAdresseS) ? XNodeAdresseS.SelectSingleNode(Constants.Localisation) : null,
                        XNodeCommentaireS = (null != XNodeAdresseS) ? XNodeAdresseS.SelectSingleNode(Constants.CommentaireA) : null;
                    #endregion Adresse (Prestataire)
                    #endregion Récupération des valeurs via Xpath

                    #region Alimentation des classes
                    Adresse adresseStagiaire = new Adresse
                    {
                        Voie = (XNodeNumVoieS != null ? XNodeNumVoieS.InnerText : "") + " " +
                        (XNodeBisTerS != null ? XNodeBisTerS.InnerText : "") + " " +
                        (XNodeTypeVoieS != null ? XNodeTypeVoieS.InnerText : "") + " " +
                        (XNodeNomVoieS != null ? XNodeNomVoieS.InnerText : ""),
                        Complement = (XNodeCplAdr1S != null ? XNodeCplAdr1S.InnerText : "") + " " +
                        (XNodeCplAdr2S != null ? XNodeCplAdr2S.InnerText : ""),
                        MentionsSpeciales = XNodeMentionPartS != null ? XNodeMentionPartS.InnerText : null,
                        CodePostal = XNodeCPS != null ? XNodeCPS.InnerText : null,
                        Commune = XNodeVilleS != null ? XNodeVilleS.InnerText : null
                    };
                    Salarie stagiaire = new Salarie
                    {
                        Adresse = adresseStagiaire,
                        BeneficieReconnaissanceTravailleurHandicape = (null != XNodesBOETH && XNodesBOETH.InnerText == "1"),
                        StatutE = StatutSalarieEnum.Salarie
                    };
                    if (XNodesRefStagiaire != null)
                        stagiaire.Matricule = XNodesRefStagiaire.InnerText;
                    stagiaire.Nir = (null != XNodesINSEE) ? XNodesINSEE.InnerText : null;
                    if (string.IsNullOrEmpty(stagiaire.Nir)) //si le champ Nir n'est pas rempli, on regarde si le Nir temporaire est rempli
                        stagiaire.Nir = (null != XNodesNirTemporaire) ? XNodesNirTemporaire.InnerText : null;
                    stagiaire.NirTemporaire = (null != XNodesNirTemporaire && !string.IsNullOrEmpty(XNodesNirTemporaire.InnerText));
                    stagiaire.Nom = (null != XNodesNom) ? XNodesNom.InnerText : null;
                    stagiaire.Prenom = (null != XNodesPrenom) ? XNodesPrenom.InnerText : null;
                    stagiaire.NomNaissance = (null != XNodesNomjeuneFille) ? XNodesNomjeuneFille.InnerText : null;
                    if (XNodesSexe != null && XNodesSexe.InnerText != null)
                    {
                        if (XNodesSexe.InnerText == "M")
                            stagiaire.SexeE = Model.Enums.SexeEnum.Homme;
                        else if (XNodesSexe.InnerText == "F")
                            stagiaire.SexeE = Model.Enums.SexeEnum.Femme;
                    }
                    if (XNodesDateNaissance != null)
                        stagiaire.DateNaissance = DateOnly.FromDateTime(Convert.ToDateTime(XNodesDateNaissance.InnerText));
                    //traitement temporaire date naissance 1900
                    if (stagiaire.DateNaissance.HasValue && stagiaire.DateNaissance.Value.Year == 1900)
                    {
                        if (!string.IsNullOrEmpty(stagiaire.Nir) && stagiaire.Nir.Length >= 5)
                            stagiaire.DateNaissance = new DateOnly(int.Parse(stagiaire.Nir.Substring(1, 2)), int.Parse(stagiaire.Nir.Substring(3, 2)), 1);
                        else
                            stagiaire.DateNaissance = new DateOnly(2000, 1, 1);
                    }

                    if (XNodesIdCps != null && XNodesIdCps.InnerText != ""
                   && tRANSCODAGE_CSPs != null && tRANSCODAGE_CSPs.Any(x => x.IdTt.ToString() == XNodesIdCps.InnerText))
                    {
                        stagiaire.CspE = (CspEnum)tRANSCODAGE_CSPs.Where(x => x.IdTt.ToString() == XNodesIdCps.InnerText).First().IdEnum;
                    }
                    if (XNodesTypeContrat != null && XNodesTypeContrat.InnerText != ""
                   && tRANSCODAGE_NATURECONTRATs != null && tRANSCODAGE_NATURECONTRATs.Any(x => x.IdTt.ToString() == XNodesTypeContrat.InnerText))
                    {
                        stagiaire.NatureContratE = (NatureContratEnum)tRANSCODAGE_NATURECONTRATs.Where(x => x.IdTt.ToString() == XNodesTypeContrat.InnerText).First().IdEnum;
                    }
                    else
                    {
                        stagiaire.NatureContratE = NatureContratEnum.TravailTemporaire;
                    }
                    if (XNodesNiveauFormation != null && XNodesNiveauFormation.InnerText != ""
                   && tRANSCODAGE_NIVEAUCERTIFICATIONs != null && tRANSCODAGE_NIVEAUCERTIFICATIONs.Any(x => x.IdTt.ToString() == XNodesNiveauFormation.InnerText))
                    {
                        stagiaire.NiveauFormationE = (NiveauDiplomeEnum)tRANSCODAGE_NIVEAUCERTIFICATIONs.Where(x => x.IdTt.ToString() == XNodesNiveauFormation.InnerText).First().IdEnum;
                    }

                    if (XNodesTauxCharge != null)
                    {
                        if (XNodesTauxCharge.InnerText == "")
                            stagiaire.PctTauxCharge = 0;
                        else
                            stagiaire.PctTauxCharge = decimal.Parse(XNodesTauxCharge.InnerText.Replace(".", ",")) / 100;
                       
                    }
                    if (XNodesMtTotalRemu != null)
                    {
                        if (XNodesMtTotalRemu.InnerText == "")
                            stagiaire.TotalRemu = 0;
                        else
                            stagiaire.TotalRemu = decimal.Parse(XNodesMtTotalRemu.InnerText.Replace(".", ","));
                    }
                    if(stagiaire.TotalRemu > 0)
                    {
                        if ((XNodesTauxHorsCp == null || XNodesTauxHorsCp.InnerText == "" || XNodesTauxHorsCp.InnerText == "0")
                        && (XNodesTauxCharge == null || XNodesTauxCharge.InnerText == "" || XNodesTauxCharge.InnerText == "0"))
                            stagiaire.Anomalie = "Il faut renseigner au moins le taux de charge ou le taux horaire.";
                        else
                        {
                            if (XNodesTauxHorsCp != null)
                            {
                                if (XNodesTauxHorsCp.InnerText == "")
                                    stagiaire.TauxHoraireBrut = 0;
                                else
                                    stagiaire.TauxHoraireBrut = decimal.Parse(XNodesTauxHorsCp.InnerText.Replace(".", ","));
                            }
                            stagiaire.CoefMajoration = ((stagiaire.NatureContratE == NatureContratEnum.TravailTemporaireCdi && typeDossierStagiaire == Constants.StagiaireFspiCDII)
                                    || stagiaire.NatureContratE == NatureContratEnum.TravailTemporaire) ? Convert.ToDecimal(1.1) : 1;

                            if (XNodesDureeS != null)
                            {
                                if (XNodesDureeS.InnerText == "")
                                    stagiaire.Duree = 0;
                                else
                                    stagiaire.Duree = decimal.Parse(XNodesDureeS.InnerText.Replace(".", ","));
                            }
                            if (stagiaire.Duree == 0)
                                stagiaire.Duree = dureeFormationDossier;

                            if (!stagiaire.PctTauxCharge.HasValue || stagiaire.PctTauxCharge.Value == 0)
                            {
                                stagiaire.PctTauxCharge = ((stagiaire.TotalRemu.HasValue ? stagiaire.TotalRemu.Value : 0) /
                                    (stagiaire.TauxHoraireBrut.Value * stagiaire.CoefMajoration.Value * stagiaire.Duree.Value)) - 1;
                            }
                            if (stagiaire.Duree > 0 && (!stagiaire.TauxHoraireBrut.HasValue || stagiaire.TauxHoraireBrut.Value == 0))
                            {
                                stagiaire.TauxHoraireBrut = (stagiaire.TotalRemu.HasValue ? stagiaire.TotalRemu.Value : 0)
                                    / (stagiaire.Duree * stagiaire.CoefMajoration.Value * (1 + (stagiaire.PctTauxCharge.HasValue ? stagiaire.PctTauxCharge.Value : 0)));
                            }
                            if (stagiaire.CoefMajoration.Value * stagiaire.Duree.Value * (1 + stagiaire.PctTauxCharge.Value) > 0)
                            {
                                stagiaire.TauxHoraireBrutCalcule = (stagiaire.TotalRemu.HasValue ? stagiaire.TotalRemu.Value : 0) / (stagiaire.CoefMajoration.Value
                                                        * stagiaire.Duree.Value * (1 + stagiaire.PctTauxCharge.Value));
                            }                            

                            if (XNodesTauxHorsCp != null && XNodesTauxHorsCp.InnerText != "" && XNodesTauxHorsCp.InnerText != "0"
                                && (stagiaire.TauxHoraireBrutCalcule < (stagiaire.TauxHoraireBrut - (decimal)0.02) || (stagiaire.TauxHoraireBrutCalcule > (stagiaire.TauxHoraireBrut + (decimal)0.02))))
                            {
                                stagiaire.Anomalie = "Le montant de la rémunération ne correspond pas au taux de charge.";
                            }

                        }
                    }
                   

                    if (XNodesPublic != null && XNodesPublic.InnerText == "")
                        typePublic = (TypePublicEnum)int.Parse(XNodesPublic.InnerText);

                    #region Frais    

                    if (XNodesMtSalaireFormateur != null && XNodesMtSalaireFormateur.InnerText != "")
                        fraisCp.Montant += decimal.Parse(XNodesMtSalaireFormateur.InnerText.Replace(".", ","));
                    if (XNodesMtFraisFormS != null && XNodesMtFraisFormS.InnerText != "")
                        fraisCp.Montant += decimal.Parse(XNodesMtFraisFormS.InnerText.Replace(".", ","));
                    if (XNodesMtCpFormS != null && XNodesMtCpFormS.InnerText != "")
                        fraisCp.Montant += decimal.Parse(XNodesMtCpFormS.InnerText.Replace(".", ","));
                    stagiaire.FraisPedagogiques.Add(fraisCp);
                    
                    if (XNodesMtNuit != null && XNodesMtNuit.InnerText != "" && XNodesMtNuit.InnerText != "0")
                    {
                        fraisHebergement.Montant += decimal.Parse(XNodesMtNuit.InnerText.Replace(".", ","));
                        if (XNodesNbrNuit != null && XNodesNbrNuit.InnerText != "" && XNodesNbrNuit.InnerText != "0")
                            fraisHebergement.Quantite = int.Parse(XNodesNbrNuit.InnerText);
                        else
                        {
                            //Nombre de nuits si un montant est demandé en remboursement sur l’hébergement sans nombre de nuits : Nombre de jours ouvrés – 1 
                            fraisHebergement.Quantite = _utilsService.GetNombreJoursOuvres(debut, fin) - 1;
                        }
                        if (fraisHebergement.Montant > 0)
                            stagiaire.FraisAnnexesSalarie.Add(fraisHebergement);
                    }
                    if ((XNodesMtRepas != null && XNodesMtRepas.InnerText != "" && XNodesMtRepas.InnerText != "0")
                        || (XNodesMtPtDej != null && XNodesMtPtDej.InnerText != "" && XNodesMtPtDej.InnerText != "0"))
                    {
                        if(XNodesMtRepas != null && XNodesMtRepas.InnerText != "" && XNodesMtRepas.InnerText != "0")
                        {
                            fraisRepas.Montant += decimal.Parse(XNodesMtRepas.InnerText.Replace(".", ","));
                            if (XNodesNbrRepas != null && XNodesNbrRepas.InnerText != "" && XNodesNbrRepas.InnerText != "0")
                                fraisRepas.Quantite = int.Parse(XNodesNbrRepas.InnerText);
                            else
                            {
                                //Nombre de repas si un montant est demandé en remboursement sur les repas sans nombre de repas avec hébergement: Nombre de jours ouvrés + Nombre de nuits
                                //Nombre de repas si un montant est demandé en remboursement sur les repas et l’hébergement sans nombre de repas et sans hébergement : Nombre de jours ouvrés
                                fraisRepas.Quantite = fraisHebergement.Montant > 0 ? _utilsService.GetNombreJoursOuvres(debut, fin) + fraisHebergement.Quantite : _utilsService.GetNombreJoursOuvres(debut, fin);
                            }
                        }
                            
                        if (XNodesMtPtDej != null && XNodesMtPtDej.InnerText != "" && XNodesMtPtDej.InnerText != "0")
                        {
                            fraisRepas.Montant += decimal.Parse(XNodesMtPtDej.InnerText.Replace(".", ","));
                            if (XNodesNbrPtDej != null && XNodesNbrPtDej.InnerText != "" && XNodesNbrPtDej.InnerText != "0")
                                fraisRepas.Quantite += int.Parse(XNodesNbrPtDej.InnerText);
                            else
                            {
                                //Si un montant petit-déjeuner est demandé et que le nombre n’est pas précisé avec de l’hébergement :Ajouter au nombre de repas le nombre de nuits
                                //Si un montant petit-déjeuner est demandé et que le nombre n’est pas précisé sans hébergement Doubler le nombre de repas
                                fraisRepas.Quantite += fraisHebergement.Montant > 0 ? fraisHebergement.Quantite : _utilsService.GetNombreJoursOuvres(debut, fin);                               
                            }
                        }                            
                        if (fraisRepas.Montant > 0)
                            stagiaire.FraisAnnexesSalarie.Add(fraisRepas);
                    }
                                      
                    if (XNodesMtTransport != null && XNodesMtTransport.InnerText != "" && XNodesMtTransport.InnerText != "0")
                    {
                        fraisTransport.Montant += decimal.Parse(XNodesMtTransport.InnerText.Replace(".", ","));
                        if (fraisTransport.Montant > 0)
                            stagiaire.FraisAnnexesSalarie.Add(fraisTransport);
                    }                        
                    if (XNodesMtFraisDivS != null && XNodesMtFraisDivS.InnerText != "" && XNodesMtFraisDivS.InnerText != "0")
                    {
                        fraisDivers.Montant += decimal.Parse(XNodesMtFraisDivS.InnerText.Replace(".", ","));
                        if (fraisDivers.Montant > 0)
                            stagiaire.FraisAnnexesSalarie.Add(fraisDivers);
                    }
                       
                    #endregion 

                    #endregion Alimentation des classes

                    stagiaires.Add(stagiaire);
                    XNodeStagiaire = XNodeStagiaire.NextSibling;
                    if (XNodeStagiaire == null)
                        XNodeStagiaire = null;
                    else if (XNodeStagiaire.Name != typeDossierStagiaire)
                        XNodeStagiaire = null;
                }

            }
            catch (Exception ex)
            {
                _logService.WriteLog(ex.Message);
            }
            return stagiaires;
        }

        private List<FraisDR> GetListeFraisDRFromBaliseStagiaire(XmlNodeList? XNodeStagiaireList, decimal tauxTva, string typeDossierStagiaire,
            DisDossier dIS_DOSSIER, int idModule, List<EdiStagiaire> ediStagiaires, out List<AttestationDR> listAtpDR)
        {
            List<FraisDR> listFraisDR = new List<FraisDR>();
            
            int idSalarie;
            string nom = "", prenom = "";
            decimal nbreRepas, nbrePtitDej, nbreNuits;
            listAtpDR = new List<AttestationDR>();
            try
            {
               if(XNodeStagiaireList!=null)
                {
                    foreach (XmlNode XNodeStagiaire in XNodeStagiaireList)
                    {
                        #region Récupération des valeurs via Xpath
                        XmlNode? XNodesRefStagiaire = XNodeStagiaire.SelectSingleNode(Constants.RefStagiaire);
                        XmlNode? XNodesNom = XNodeStagiaire.SelectSingleNode(Constants.NomS);
                        XmlNode? XNodesPrenom = XNodeStagiaire.SelectSingleNode(Constants.PrenomS);
                        XmlNode? XNodesDureeS = XNodeStagiaire.SelectSingleNode(Constants.DureeS);
                        XmlNode? XNodesTauxHorsCp = XNodeStagiaire.SelectSingleNode(Constants.TauxHorsCP);
                        //XmlNode? XNodesTauxAvecCp = XNodeStagiaire.SelectSingleNode(Constants.TauxAvecCP);
                        //XmlNode? XNodesMtHorsCp = XNodeStagiaire.SelectSingleNode(Constants.MontantHorsCP);
                        //XmlNode? XNodesMtAvecCp = XNodeStagiaire.SelectSingleNode(Constants.MontantAvecCP);
                        //XmlNode? XNodesTauxCharge = XNodeStagiaire.SelectSingleNode(Constants.TauxCharge);
                        XmlNode? XNodesMtTotalRemu = XNodeStagiaire.SelectSingleNode(Constants.MtTotalRemu);
                        XmlNode? XNodesMtAllocation = XNodeStagiaire.SelectSingleNode(Constants.MtAllocation);
                        XmlNode? XNodesMtRepas = XNodeStagiaire.SelectSingleNode(Constants.MtRepas);
                        XmlNode? XNodesNbrRepas = XNodeStagiaire.SelectSingleNode(Constants.NbrRepas);
                        XmlNode? XNodesMtNuit = XNodeStagiaire.SelectSingleNode(Constants.MtNuit);
                        XmlNode? XNodesNbrNuit = XNodeStagiaire.SelectSingleNode(Constants.NbrNuit);
                        XmlNode? XNodesMtPtDej = XNodeStagiaire.SelectSingleNode(Constants.MtPtDej);
                        XmlNode? XNodesNbrPtDej = XNodeStagiaire.SelectSingleNode(Constants.NbrPtDej);
                        XmlNode? XNodesMtTransport = XNodeStagiaire.SelectSingleNode(Constants.MtTransport);
                        XmlNode? XNodesMtCpFormS = XNodeStagiaire.SelectSingleNode(Constants.MtCpFormationS);
                        XmlNode? XNodesMtFraisFormS = XNodeStagiaire.SelectSingleNode(Constants.MtFraisFormateurS);
                        XmlNode? XNodesMtSalaireFormS = XNodeStagiaire.SelectSingleNode(Constants.MtSalaireFormateurS);
                        XmlNode? XNodesMtFraisDivS = XNodeStagiaire.SelectSingleNode(Constants.MtFraisDiversS);
                        #endregion Récupération des valeurs via Xpath

                        #region Alimentation des classes                    

                        nom = (null != XNodesNom) ? XNodesNom.InnerText : null;
                        prenom = (null != XNodesPrenom) ? XNodesPrenom.InnerText : null;

                        idSalarie = dIS_DOSSIER.DisDossierStagiaires.Any(x => x.Nom.ToLower().Replace(" ", "") == nom.ToLower().Replace(" ", "")
                                                                            && x.Prenom.ToLower().Replace(" ", "") == prenom.ToLower().Replace(" ", ""))
                            ? Convert.ToInt32(dIS_DOSSIER.DisDossierStagiaires.First(x => x.Nom.ToLower().Replace(" ", "") == nom.ToLower().Replace(" ", "")
                                                                                 && x.Prenom.ToLower().Replace(" ", "") == prenom.ToLower().Replace(" ", "")).IdIndividuAdhEtablissement) : 0;
                        if (XNodesRefStagiaire != null && ediStagiaires.Any(x => x.RefStagiaireEtt == XNodesRefStagiaire.InnerText))
                        {
                            ediStagiaires.First(x => x.RefStagiaireEtt == XNodesRefStagiaire.InnerText).IdIndividuAdhEtablissement = idSalarie;
                        }

                        #region Frais
                        if (XNodesMtCpFormS != null && XNodesMtCpFormS.InnerText != "" && decimal.Parse(XNodesMtCpFormS.InnerText.Replace(".", ",")) > 0)
                        {
                            listFraisDR.Add(
                            new FraisDR
                            {
                                IdModule = idModule,
                                IdSalarie = idSalarie,
                                MontantDemande = (XNodesMtCpFormS != null && XNodesMtCpFormS.InnerText != "") ? decimal.Parse(XNodesMtCpFormS.InnerText.Replace(".", ",")) : 0,
                                MontantDemandeRemboursement = (XNodesMtCpFormS != null && XNodesMtCpFormS.InnerText != "") ? decimal.Parse(XNodesMtCpFormS.InnerText.Replace(".", ",")) : 0,
                                SousNatureFraisE = SousNatureFraisEnum.MontantCp,
                                NatureFrais = "Pedagogique",
                                TauxTva = tauxTva
                            }
                            );
                        }
                        if (XNodesMtTotalRemu != null && XNodesMtTotalRemu.InnerText != "" && decimal.Parse(XNodesMtTotalRemu.InnerText.Replace(".", ",")) > 0)
                        {
                            FraisDR fraisDR = new FraisDR
                            {
                                IdModule = idModule,
                                IdSalarie = idSalarie,
                                MontantDemande = decimal.Parse(XNodesMtTotalRemu.InnerText.Replace(".", ",")),
                                MontantDemandeRemboursement = decimal.Parse(XNodesMtTotalRemu.InnerText.Replace(".", ",")),

                                SousNatureFraisE = SousNatureFraisEnum.RemunerationBruteChargee,
                                NatureFrais = "RemunerationBruteChargee",
                                TauxTva = tauxTva
                            };
                            listFraisDR.Add(fraisDR);
                        }

                        if (XNodesMtSalaireFormS != null && XNodesMtSalaireFormS.InnerText != "" && decimal.Parse(XNodesMtSalaireFormS.InnerText.Replace(".", ",")) > 0)
                        {
                            FraisDR fraisDR = new FraisDR
                            {
                                IdModule = idModule,
                                IdSalarie = idSalarie,
                                MontantDemande = decimal.Parse(XNodesMtSalaireFormS.InnerText.Replace(".", ",")),
                                MontantDemandeRemboursement = decimal.Parse(XNodesMtSalaireFormS.InnerText.Replace(".", ",")),
                                SousNatureFraisE = SousNatureFraisEnum.FraisFormateur,
                                NatureFrais = "FraisFormateur",
                                TauxTva = tauxTva
                            };
                            listFraisDR.Add(fraisDR);
                        }
                        if (XNodesMtFraisFormS != null && XNodesMtFraisFormS.InnerText != "" && decimal.Parse(XNodesMtFraisFormS.InnerText.Replace(".", ",")) > 0)
                        {
                            FraisDR fraisDR = new FraisDR
                            {
                                IdModule = idModule,
                                IdSalarie = idSalarie,
                                MontantDemande = decimal.Parse(XNodesMtFraisFormS.InnerText.Replace(".", ",")),
                                MontantDemandeRemboursement = decimal.Parse(XNodesMtFraisFormS.InnerText.Replace(".", ",")),
                                SousNatureFraisE = SousNatureFraisEnum.FraisFormateur,
                                NatureFrais = "FraisFormateur",
                                TauxTva = tauxTva
                            };
                            listFraisDR.Add(fraisDR);
                        }
                        if (XNodesMtAllocation != null && XNodesMtAllocation.InnerText != "" && decimal.Parse(XNodesMtAllocation.InnerText.Replace(".", ",")) > 0)
                        {
                            FraisDR fraisDR = new FraisDR
                            {
                                IdModule = idModule,
                                IdSalarie = idSalarie,
                                MontantDemande = decimal.Parse(XNodesMtAllocation.InnerText.Replace(".", ",")),
                                MontantDemandeRemboursement = decimal.Parse(XNodesMtAllocation.InnerText.Replace(".", ",")),
                                SousNatureFraisE = SousNatureFraisEnum.AllocationDeFormation,
                                TauxTva = tauxTva
                            };
                            listFraisDR.Add(fraisDR);
                        }
                        if (XNodesMtRepas != null && XNodesMtRepas.InnerText != "" && decimal.Parse(XNodesMtRepas.InnerText.Replace(".", ",")) > 0)
                        {
                            nbreRepas = (XNodesNbrRepas != null && XNodesNbrRepas.InnerText != "") ? decimal.Parse(XNodesNbrRepas.InnerText.Replace(".", ",")) : 1;
                            FraisDR fraisDR = new FraisDR
                            {
                                IdModule = idModule,
                                IdSalarie = idSalarie,
                                MontantDemande = decimal.Parse(XNodesMtRepas.InnerText.Replace(".", ",")),
                                MontantDemandeRemboursement = decimal.Parse(XNodesMtRepas.InnerText.Replace(".", ",")),
                                SousNatureFraisE = SousNatureFraisEnum.Repas,
                                NatureFrais = "Repas",
                                TauxTva = tauxTva
                            };
                            listFraisDR.Add(fraisDR);
                        }
                        if (XNodesMtPtDej != null && XNodesMtPtDej.InnerText != "" && decimal.Parse(XNodesMtPtDej.InnerText.Replace(".", ",")) > 0)
                        {
                            nbrePtitDej = (XNodesNbrPtDej != null && XNodesNbrPtDej.InnerText != "") ? decimal.Parse(XNodesNbrPtDej.InnerText.Replace(".", ",")) : 1;
                            FraisDR fraisDR = new FraisDR
                            {
                                IdModule = idModule,
                                IdSalarie = idSalarie,
                                MontantDemande = decimal.Parse(XNodesMtPtDej.InnerText.Replace(".", ",")),
                                MontantDemandeRemboursement = decimal.Parse(XNodesMtPtDej.InnerText.Replace(".", ",")),
                                SousNatureFraisE = SousNatureFraisEnum.Repas,
                                NatureFrais = "Repas",
                                TauxTva = tauxTva
                            };
                            listFraisDR.Add(fraisDR);
                        }
                        if (XNodesMtNuit != null && XNodesMtNuit.InnerText != "" && decimal.Parse(XNodesMtNuit.InnerText.Replace(".", ",")) > 0)
                        {
                            nbreNuits = (XNodesNbrNuit != null && XNodesNbrNuit.InnerText != "") ? decimal.Parse(XNodesNbrNuit.InnerText.Replace(".", ",")) : 1;
                            FraisDR fraisDR = new FraisDR
                            {
                                IdModule = idModule,
                                IdSalarie = idSalarie,
                                MontantDemande = decimal.Parse(XNodesMtNuit.InnerText.Replace(".", ",")),
                                MontantDemandeRemboursement = decimal.Parse(XNodesMtNuit.InnerText.Replace(".", ",")),
                                SousNatureFraisE = SousNatureFraisEnum.Hebergement,
                                NatureFrais = "Hebergement",
                                TauxTva = tauxTva
                            };
                            listFraisDR.Add(fraisDR);
                        }
                        if (XNodesMtTransport != null && XNodesMtTransport.InnerText != "" && decimal.Parse(XNodesMtTransport.InnerText.Replace(".", ",")) > 0)
                        {
                            FraisDR fraisDR = new FraisDR
                            {
                                IdModule = idModule,
                                IdSalarie = idSalarie,
                                MontantDemande = decimal.Parse(XNodesMtTransport.InnerText.Replace(".", ",")),
                                MontantDemandeRemboursement = decimal.Parse(XNodesMtTransport.InnerText.Replace(".", ",")),
                                SousNatureFraisE = SousNatureFraisEnum.Transport,
                                NatureFrais = "Transport",
                                TauxTva = tauxTva
                            };
                            listFraisDR.Add(fraisDR);
                        }
                        if (XNodesMtFraisDivS != null && XNodesMtFraisDivS.InnerText != "" && decimal.Parse(XNodesMtFraisDivS.InnerText.Replace(".", ",")) > 0)
                        {
                            FraisDR fraisDR = new FraisDR
                            {
                                IdModule = idModule,
                                IdSalarie = idSalarie,
                                MontantDemande = decimal.Parse(XNodesMtFraisDivS.InnerText.Replace(".", ",")),
                                MontantDemandeRemboursement = decimal.Parse(XNodesMtFraisDivS.InnerText.Replace(".", ",")),
                                SousNatureFraisE = SousNatureFraisEnum.Divers,
                                NatureFrais = "Divers",
                                TauxTva = tauxTva
                            };
                            listFraisDR.Add(fraisDR);
                        }
                        if (XNodesDureeS != null && XNodesDureeS.InnerText != "")
                        {
                            AttestationDR atpDR = new AttestationDR
                            {
                                Duree = decimal.Parse(XNodesDureeS.InnerText.Replace(".", ",")),
                                IdModule = idModule,
                                IdSalarie = idSalarie,
                                Id = new Guid()
                            };
                            listAtpDR.Add(atpDR);
                        }

                        #endregion

                        #endregion Alimentation des classes                       
                    }

                }
                
            }
            catch (Exception ex)
            {
                _logService.WriteLog(ex.Message);
            }
            return listFraisDR;
        }
        private List<Frais>? GetFraisByModule(List<Frais>? fraisStagiaires)
        {
             try
            {
                if (fraisStagiaires != null)
                    return fraisStagiaires.GroupBy(x => new { x.NatureE, x.ModeE, x.BaseCalculE })
                                       .Select(x => new Frais
                                       {
                                           Montant = x.Sum(e => e.Montant),
                                           BaseCalculE = x.First().BaseCalculE,
                                           ModeE = x.First().ModeE,
                                           NatureE = x.First().NatureE,
                                           Quantite = x.First().Quantite
                                       }).ToList();
                else return null;
            }
            catch (Exception ex)
            {
                _logService.WriteLog(ex.Message);
                return null;
            }
        }
        private List<FraisDR> GetFraisCoutsReelsATP(XmlNode xNodeCoutReel, long idModule, long idSalarie, DispositifEnum dispositif)
        {
            List<FraisDR> fraisDRs = new List<FraisDR>();
            FraisDR? fraisDR;            
            XmlNode? XNodesMtTotalRemu = xNodeCoutReel.SelectSingleNode(Constants.MtTotalRemu);
            XmlNode? XNodesMtRepas = xNodeCoutReel.SelectSingleNode(Constants.MtRepas);
            XmlNode? XNodesMtNuit = xNodeCoutReel.SelectSingleNode(Constants.MtNuit);
            XmlNode? XNodesMtPetitDej = xNodeCoutReel.SelectSingleNode(Constants.MtPtDej);
            XmlNode? XNodesMtTransport = xNodeCoutReel.SelectSingleNode(Constants.MtTransport);
            XmlNode? XNodesMtCpFormation = xNodeCoutReel.SelectSingleNode(Constants.MtCpFormationS);
            XmlNode? XNodesMtSalaireFormateur = xNodeCoutReel.SelectSingleNode(Constants.MtSalaireFormateurS);
            XmlNode? XNodesMtFraisFormateur = xNodeCoutReel.SelectSingleNode(Constants.MtFraisFormateurS);
            XmlNode? XNodesMtFraisDivers = xNodeCoutReel.SelectSingleNode(Constants.MtFraisDiversS);

            try
            {
                if (XNodesMtTotalRemu != null && XNodesMtTotalRemu.InnerText != "")
                {
                    fraisDR = GetFraisCoutsReelsATPByTypeCout(dispositif == DispositifEnum.CPRO ? SousNatureFraisEnum.RemunerationBruteChargee : SousNatureFraisEnum.SalairesEtCharges
                        , XNodesMtTotalRemu, idModule, idSalarie);
                    if (fraisDR != null)
                        fraisDRs.Add(fraisDR);
                }
                if (XNodesMtRepas != null && XNodesMtRepas.InnerText != "")
                {
                    fraisDR = GetFraisCoutsReelsATPByTypeCout(SousNatureFraisEnum.Repas, XNodesMtRepas, idModule, idSalarie);
                    if (fraisDR != null)
                        fraisDRs.Add(fraisDR);
                }
                if (XNodesMtNuit != null && XNodesMtNuit.InnerText != "")
                {
                    fraisDR = GetFraisCoutsReelsATPByTypeCout(SousNatureFraisEnum.Hebergement, XNodesMtNuit, idModule, idSalarie);
                    if (fraisDR != null)
                        fraisDRs.Add(fraisDR);
                }
                if (XNodesMtPetitDej != null && XNodesMtPetitDej.InnerText != "")
                {
                    fraisDR = GetFraisCoutsReelsATPByTypeCout(SousNatureFraisEnum.Repas, XNodesMtPetitDej, idModule, idSalarie);
                    if (fraisDR != null)
                        fraisDRs.Add(fraisDR);
                }
                if (XNodesMtTransport != null && XNodesMtTransport.InnerText != "")
                {
                    fraisDR = GetFraisCoutsReelsATPByTypeCout(SousNatureFraisEnum.Transport, XNodesMtTransport, idModule, idSalarie);
                    if (fraisDR != null)
                        fraisDRs.Add(fraisDR);
                }
                if (XNodesMtCpFormation != null && XNodesMtCpFormation.InnerText != "")
                {
                    fraisDR = GetFraisCoutsReelsATPByTypeCout(dispositif == DispositifEnum.CPRO ? SousNatureFraisEnum.RACMontantCp : SousNatureFraisEnum.MontantCp, XNodesMtCpFormation, idModule, idSalarie);
                    if (fraisDR != null)
                        fraisDRs.Add(fraisDR);
                }
                if (XNodesMtSalaireFormateur != null && XNodesMtSalaireFormateur.InnerText != "")
                {
                    fraisDR = GetFraisCoutsReelsATPByTypeCout(dispositif == DispositifEnum.CPRO ? SousNatureFraisEnum.RACMontantCp : SousNatureFraisEnum.MontantCp, XNodesMtSalaireFormateur, idModule, idSalarie);
                    if (fraisDR != null)
                        fraisDRs.Add(fraisDR);
                }
                if (XNodesMtFraisFormateur != null && XNodesMtFraisFormateur.InnerText != "")
                {
                    fraisDR = GetFraisCoutsReelsATPByTypeCout(dispositif == DispositifEnum.CPRO ? SousNatureFraisEnum.RACMontantCp : SousNatureFraisEnum.MontantCp, XNodesMtFraisFormateur, idModule, idSalarie);
                    if (fraisDR != null)
                        fraisDRs.Add(fraisDR);
                }
                if (XNodesMtFraisDivers != null && XNodesMtFraisDivers.InnerText != "")
                {
                    fraisDR = GetFraisCoutsReelsATPByTypeCout(SousNatureFraisEnum.Divers, XNodesMtFraisDivers, idModule, idSalarie);
                    if (fraisDR != null)
                        fraisDRs.Add(fraisDR);
                }
                return fraisDRs;
            }
            catch (Exception ex)
            {
                _logService.WriteLog(ex.Message);
                return new List<FraisDR>();
            }

        }
        private FraisDR? GetFraisCoutsReelsATPByTypeCout(SousNatureFraisEnum sousNatureFraisEnum, XmlNode xNodeTypeCout, long idModule, long idSalarie)
        {
            try
            {
                if (xNodeTypeCout != null && xNodeTypeCout.InnerText != "")
                {
                    return new FraisDR
                    {
                        SousNatureFraisE = sousNatureFraisEnum,
                        IdModule = (int)idModule,
                        IdSalarie = (int)idSalarie,
                        MontantDemande = decimal.Parse(xNodeTypeCout.InnerText.Replace(".", ",")),
                        MontantDemandeRemboursement = decimal.Parse(xNodeTypeCout.InnerText.Replace(".", ",")),
                        TauxTva = Convert.ToDecimal(0.2)
                    };
                }
                else
                    return null;
            }
            catch (Exception ex)
            {
                _logService.WriteLog(ex.Message);
                return null;
            }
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
            XmlNodeList StagiaireNode,
            XmlNode IndFacDir,
            XmlNode RegimeTva,
            XmlNode MtCpForm,
            DateOnly? DateDebut,
            DateOnly? DateFin,
            decimal? Duree);
    }
}