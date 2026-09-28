using EDIImportSOR.Utils;
using Microsoft.Extensions.Configuration;
using Renci.SshNet;
using System.Xml;
using System.Xml.Schema;

namespace EDIImportSOR.Services
{
    public class XmlImportService : IXmlImportService
    {

        ILogService _logService;
        IConfiguration _configuration;
        IUtilsService _utilsService;
        private string msFichierGenere = "";
        private string msRepFichiersGeneres = "";
        private string msChemRep = "";

        public XmlImportService(IConfiguration configuration, ILogService logService, IUtilsService utilsService)
        {
            _logService = logService;
            _configuration = configuration;
            _utilsService = utilsService;
        }

        public string ChemRep
        {
            set { msChemRep = value; }
            get { return msChemRep; }
        }



        /// <summary>
        /// Création du fichier XML de retour
        /// </summary>
        /// <param name="XdocOutput">Document XML en sortie</param>
        /// <param name="Contenus">Nom de la balise racine du document XML en sortie</param>
        /// <param name="sFileName">Nom du fichier XML généré correspondant au du document XML</param>
        /// <param name="msFichierGenere">Nom du fichier XML généré y compris le chemin complet correspondant au du document XML</param>
        /// <returns></returns>
        public bool CreateXmlReturn(XmlDocument XdocOutput, ref XmlElement Contenus, string sFileName, ref string msFichierGenere,
                                        string ChemRep, string extentionFichierRetour, bool archiver)
        {
            try
            {
                string sCheminInitial = _configuration.GetValue<string>("CheminReseau:CheminFichiersXMLExport") + @"\" + ChemRep + @"\" ?? "";
                DirectoryInfo oIoDir;

                // crée un nouveau répertoire par jour (s'il n'existe pas)
                //				if (archiver)
                //				{
                if (!_utilsService.CreateFinalDir(sCheminInitial, ref msRepFichiersGeneres, archiver))
                {
                    _logService.WriteLog("Erreur sur Creer_XML à l'appel de moUtils.CreateFinalDir");
                    return false;
                }
                //				}

                // Récupère le répertoire généré
                oIoDir = new System.IO.DirectoryInfo(msRepFichiersGeneres);

                // Création du fichier vide
                if (!CreerXML(XdocOutput, sFileName, ref msFichierGenere, ref Contenus, extentionFichierRetour))
                {
                    _logService.WriteLog("Erreur sur Creer_XML à l'appel de CreerXML (fichier " + sFileName + ")");
                    return false;
                }
            }
            catch (Exception exc)
            {
                _logService.WriteLog(exc);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Lance la création d'un fichier xml
        /// </summary>
        /// <param name="XmlDoc">Document XML en sortie</param>
        /// <param name="sTitre">Nom du fichier XML généré correspondant au du document XML</param>
        /// <param name="msFichierGenere">Nom du fichier XML généré y compris le chemin complet correspondant au du document XML</param>
        /// <param name="Contenus">Nom de la balise racine du document XML en sortie</param>
        public bool CreerXML(XmlDocument XmlDoc, string sTitre, ref string msFichierGenere, ref XmlElement Contenus)
        {
            return this.CreerXML(XmlDoc, sTitre, ref msFichierGenere, ref Contenus);
        }
        /// <summary>
        /// Lance la création d'un fichier xml avec modification de l'extention
        /// </summary>
        /// <param name="XmlDoc">Document XML en sortie</param>
        /// <param name="sTitre">Nom du fichier XML généré correspondant au du document XML</param>
        /// <param name="msFichierGenere">Nom du fichier XML généré y compris le chemin complet correspondant au du document XML</param>
        /// <param name="Contenus">Nom de la balise racine du document XML en sortie</param>
        /// <param name="extentionFichierRetour">Extension jdu fichier en sortie</param>
        public bool CreerXML(XmlDocument XmlDoc, string sTitre, ref string msFichierGenere, ref XmlElement Contenus, string extentionFichierRetour)
        {
            try
            {
                string sCheminInitial = _configuration.GetValue<string>("CheminReseau:CheminFichiersXMLCrees") ?? "";
                string sCheminXsd = _configuration.GetValue<string>("CheminReseau:CheminXSD") ?? "";

                msFichierGenere = msRepFichiersGeneres + sTitre;

                if (null != extentionFichierRetour)
                {
                    if (null != msFichierGenere && msFichierGenere.EndsWith(".xml"))
                    {
                        msFichierGenere = msFichierGenere.Substring(0, msFichierGenere.Length - 4);
                        msFichierGenere += "." + extentionFichierRetour;
                    }
                }

                //Efface le contenu du XmlDoc
                XmlDoc.RemoveAll();

                // Creer la balise de declaration
                XmlDeclaration xmlDeclaration = XmlDoc.CreateXmlDeclaration("1.0", "utf-8", null);

                // Creer le noeud racine : Transmission
                XmlElement Node_Transmission = XmlDoc.CreateElement(Constants.Transmission);
                XmlDoc.InsertBefore(xmlDeclaration, XmlDoc.DocumentElement);

                // Creer le noeud : Emetteur
                XmlElement Node_Emetteur = XmlDoc.CreateElement(Constants.Emetteur);
                Node_Transmission.AppendChild(Node_Emetteur);

                XmlDoc.AppendChild(Node_Transmission);

                Contenus = Node_Transmission;
            }
            catch (Exception exc)
            {
                _logService.WriteLog(exc);
                return false;
            }
            return true;
        }

        // <summary>
        /// Permet de créer un noeud fils ou pere pour un document XML
        /// <param name="XmlDoc">Document XML</param>
        /// <param name="ElemParent">Elément parent contenu dans le document XML</param>
        /// <param name="NomElement">Nouvel élément à créer dans le document XML</param>
        /// <param name="Enfant">Indique si le nouvel nouvel élément à créer dans le document XML est une balise fille ou pas</param>
        /// <param name="sValues">Valeur de la balise dans le cas dans le cas d'un élément non enfant</param>
        /// </summary>
        public bool CreerElementXML(XmlDocument XmlDoc, XmlElement ElemParent, XmlElement NomElement, bool Enfant, string sValues)
        {
            try
            {
                if (Enfant && XmlDoc.DocumentElement != null)
                    XmlDoc.DocumentElement.PrependChild(NomElement);
                else
                {
                    if (sValues != null && sValues != "")
                        NomElement.InnerText = sValues;
                    ElemParent.AppendChild(NomElement);
                }
            }
            catch (Exception exc)
            {
                _logService.WriteLog(exc);
                return false;
            }
            return true;

        }

        /// <summary>
        /// Vérifie la validité du fichier Xml à l'aide du schéma
        /// </summary>
        /// <param name="sXmlGenere">Nom du fichier à vérifier</param>
        /// <param name="sType">Type de la vérification</param>
        public bool ValidateXml(string sXmlGenere, string sType)
        {
            string msSchemaXSD = _configuration.GetValue<string>("CheminReseau:CheminXSD_Entrant") ?? "";
            try
            {
                XmlReaderSettings settings = new XmlReaderSettings();
                settings.DtdProcessing = DtdProcessing.Parse;
                settings.ValidationType = ValidationType.Schema;
                settings.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;

                if (sType == "Retour" && !string.IsNullOrEmpty(msSchemaXSD))
                {
                    XmlSchemaSet schemas = new XmlSchemaSet();
                    schemas.Add(null, msSchemaXSD);
                    settings.Schemas = schemas;
                }

                using (XmlReader oXmlReader = XmlReader.Create(_utilsService.readFileAsUtf8(sXmlGenere), settings))
                {
                    while (oXmlReader.Read())
                    { }
                }

                _logService.WriteLog("Fichier xml " + sXmlGenere + " validé");
            }
            catch (Exception exc)
            {
                _logService.WriteLog(exc);
                return false;
            }
            return true;
        }
        public bool ValidateXmlFTP(SftpClient sftpClient, string filePath, string sFileName, string sType)
        {
            try
            {
                XmlReaderSettings settings = new XmlReaderSettings();
                settings.DtdProcessing = DtdProcessing.Parse;
                settings.ValidationType = ValidationType.Schema;

                string msSchemaXSD = _configuration.GetValue<string>("CheminReseau:CheminXSD_Entrant") ?? "";

                if (sType == "Retour" && !string.IsNullOrEmpty(msSchemaXSD))
                {
                    XmlSchemaSet schemas = new XmlSchemaSet();
                    schemas.Add(null, msSchemaXSD);
                    settings.Schemas = schemas;
                    settings.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
                }

                List<string> balisesInconnues = new List<string>();
                bool balisesInconnuesExistantes = false;
                bool baliseTransmissionExistante = false;

                using (XmlReader oXmlReader = XmlReader.Create(sftpClient.OpenText(filePath), settings))
                {
                    while (oXmlReader.Read())
                    {
                        if (oXmlReader.NodeType == XmlNodeType.Element)
                        {
                            if (!baliseTransmissionExistante)
                            {
                                if (oXmlReader.Name == Constants.Transmission)
                                {
                                    baliseTransmissionExistante = true;
                                }
                                else
                                {
                                    _logService.WriteLog("KO fichier vide");
                                    return false;
                                }
                            }
                            if (!EstBaliseConnue(oXmlReader.Name) && !balisesInconnues.Contains(oXmlReader.Name))
                            {
                                _logService.WriteLog("KO balise inconnue: " + oXmlReader.Name);
                                balisesInconnuesExistantes = true;
                                balisesInconnues.Add(oXmlReader.Name);
                            }
                        }
                    }
                }

                if (balisesInconnuesExistantes)
                    return false;

                _logService.WriteLog("Fichier xml " + sFileName + " validé");
            }
            catch (Exception exc)
            {
                _logService.WriteLog("KO" + " : " + exc.Message);
                return false;
            }
            return true;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="cheminSource"></param>
        /// <param name="cheminDestination"></param>
        /// <returns></returns>
        public bool ArchiverFichierCourant(string sFileFullName)
        {
            string cheminSource = "",
                cheminDestination = "",
                nomFichierAArchiver = "";
            string[] str = sFileFullName.Split('\\');
            for (int i = 0; i < str.Length; i++)
            {
                if (i < str.Length - 1)
                {
                    cheminSource += str[i];
                    cheminSource += "\\";
                }
                else if (i == str.Length - 1)
                {
                    nomFichierAArchiver = str[i];
                }
            }
            cheminDestination = cheminSource;
            return this.Archiver(cheminSource, cheminDestination, nomFichierAArchiver);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cheminSource"></param>
        /// <param name="cheminDestination"></param>
        /// <returns></returns>
        public bool Archiver(string cheminSource, string cheminDestination, string nomFichierAArchiver)
        {
            bool ok = true;
            // crée un nouveau répertoire par jour (s'il n'existe pas)
            string cheminRepDest = "";

            if (!_utilsService.CreateFinalDir(cheminDestination, ref cheminRepDest, true))
            {
                _logService.WriteLog("Erreur sur ArchiverFichierCourant à l'appel de moUtils.CreateFinalDir");
                ok = false;
            }
            else
            {
                try
                {
                    File.Move(cheminSource + nomFichierAArchiver, cheminRepDest + nomFichierAArchiver);
                }
                catch (IOException ex)
                {
                    _logService.WriteLog("Erreur sur ArchiverFichierCourant à l'appel de File.Move - MESSAGE SYSTEM : " + ex.Message);
                    ok = false;
                }
            }
            return ok;
        }

        /// <summary>
        /// Archive le fichier Etablissement
        /// </summary>
        /// <param name="cheminSource"></param>
        /// <param name="cheminDestination"></param>
        /// <param name="nomFichierAArchiver"></param>
        /// <returns></returns>
        public bool ArchiverFichierEtablissement(string cheminSource, string cheminDestination, string nomFichierAArchiver)
        {
            bool ok = true;

            // crée un répertoire dédié aux établissements (s'il n'existe pas)
            if (!Directory.Exists(cheminDestination))
                Directory.CreateDirectory(cheminDestination);

            try
            {
                File.Move(cheminSource + nomFichierAArchiver, cheminDestination + nomFichierAArchiver);
            }
            catch (IOException ex)
            {
                _logService.WriteLog("Erreur sur ArchiverFichierEtablissement à l'appel de File.Move - MESSAGE SYSTEM : " + ex.Message);
                ok = false;
            }
            return ok;
        }




        /// <summary>
        /// Alimentation du fichier XML
        /// </summary>
        /// <param name="XmlDoc"></param>
        /// <param name="Contenus"></param>
        /// <returns></returns>
        public bool AlimenterXML(ref XmlDocument XmlDoc, ref XmlElement ElemParent, string sRefEtt, string sRefStagiaire,
                                    string? codeSOR, string sMessageErr, string sTypDossier)
        {
            try
            {
                RemoveIfExistsBalise(ElemParent, sTypDossier, sRefEtt, sRefStagiaire, codeSOR);
                XmlElement? Contenu = XmlDoc.CreateElement(sTypDossier);

                if (!CreerElementXML(XmlDoc, ElemParent, Contenu, true, ""))
                {
                    _logService.WriteLog("Erreur sur Creer_XML pour le fichier " + msFichierGenere + "\n Appel à moElementBalisesXML.CreerElementXML");
                    return false;
                }

                // Construire le Corps du XML Balise <Contenu>
                if (!CreateBaliseContenus(XmlDoc, Contenu, sRefEtt, sRefStagiaire, codeSOR, sMessageErr, sTypDossier))
                {
                    _logService.WriteLog("Erreur sur Creer_XML pour le fichier " + msFichierGenere + "\n Appel à CreateBaliseContenus");
                    return false;
                }

                // Ajout de l'élément contenu à la balise mère
                ElemParent.AppendChild(Contenu);
            }
            catch (Exception exc)
            {
                _logService.WriteLog(exc);
                return false;
            }
            return true;
        }
        /// <summary>
        /// Permet de créer la balise Contenus
        /// </summary>
        /// <param name="XmlDoc"></param>
        /// <param name="ElemParent"></param>
        /// <param name="oDt"></param>
        /// <param name="iRang"></param>
        public bool CreateBaliseContenus(XmlDocument XmlDoc, XmlElement ElemParent, string sRefEtt, string sRefStagiaire, string? codeSOR, string sMessageErr, string sTypDossier)
        {
            string refATP = "";
            try
            {

                //On supprime tout les éléments fils
                ElemParent.RemoveAll();

                if (sTypDossier == Constants.DossierPro || sTypDossier == Constants.DossierCipi || sTypDossier == Constants.DossierCdpi)
                {
                    refATP = sRefEtt;
                    sRefEtt = "";
                }

                #region Balise RefETT

                XmlElement RefETT = XmlDoc.CreateElement(Constants.ReferenceEtt);

                if (!CreerElementXML(XmlDoc, ElemParent, RefETT, false, sRefEtt))
                {
                    _logService.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                        + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML RefETT");
                    return false;
                }

                #endregion

                #region Balise Contrat

                if (sTypDossier == Constants.DossierPro || sTypDossier == Constants.DossierCipi || sTypDossier == Constants.DossierCdpi)
                {
                    XmlElement RefContrat = XmlDoc.CreateElement(Constants.ReferenceContratAtp);

                    if (!CreerElementXML(XmlDoc, ElemParent, RefContrat, false, ""))
                    {
                        _logService.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                            + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML RefContrat");
                        return false;
                    }
                }

                #endregion Balise Contrat

                #region Balise Atp

                if (sTypDossier == Constants.DossierPro || sTypDossier == Constants.DossierCipi || sTypDossier == Constants.DossierCdpi)
                {
                    XmlElement RefAtp = XmlDoc.CreateElement(Constants.ReferenceAtp);

                    if (!CreerElementXML(XmlDoc, ElemParent, RefAtp, false, refATP))
                    {
                        _logService.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                            + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML RefAtp");
                        return false;
                    }
                }

                #endregion Balise Atp

                #region Balise RefStagiaire

                XmlElement RefStagiaire = XmlDoc.CreateElement(Constants.RefStagiaire);

                if (!CreerElementXML(XmlDoc, ElemParent, RefStagiaire, false, sRefStagiaire))
                {
                    _logService.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                        + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML RefETT");
                    return false;
                }

                #endregion

                #region Balise idSor

                XmlElement IDSor = XmlDoc.CreateElement(Constants.ReferenceFaftt);

                if (!CreerElementXML(XmlDoc, ElemParent, IDSor, false, codeSOR ?? ""))
                {
                    _logService.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                        + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML IDPhilae");
                    return false;

                }
                #endregion

                #region Balise MessageErreur

                XmlElement MessageErreur = XmlDoc.CreateElement(Constants.Anomalie);

                if (!CreerElementXML(XmlDoc, ElemParent, MessageErreur, false, sMessageErr))
                {
                    _logService.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                        + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML MessageErreur");
                    return false;
                }

                #endregion
            }
            catch (Exception exc)
            {
                _logService.WriteLog(exc);
                return false;
            }
            return true;
        }


        private bool EstBaliseConnue(string balise)
        {
            List<string> balisesConnues = new List<string>
                { Constants.Etablissement,Constants.DossierFspiCdii,Constants.DossierFpe,Constants.DossierPlan,
                Constants.DossierPro,Constants.DossierCdpi,Constants.DossierCipi,Constants.Objet,Constants.Nombre,
                Constants.ObjetImport,Constants.ReferenceEtt, Constants.ReferenceFaftt,Constants.IdDepassement,Constants.DureeD,
                Constants.DateDebut,Constants.DateFin,Constants.IntituleFormation, Constants.TypeFspi,Constants.TypFormation,
                Constants.NbrStagiaire,Constants.IndFactureDirecte,Constants.Adherent, Constants.RegimeTvaOf,Constants.MtCpFormationD ,
                Constants.MtFraisFormateurD,Constants.MtFraisDiversD,Constants.CommentaireD, Constants.Prestataire,Constants.StagiaireFspi,Constants.StagiaireFspiCDII,
                Constants.StagiaireFpe,Constants.StagiairePec,Constants.StagiaireCPF, Constants.Contact,Constants.Anomalie,
                Constants.SiretA,Constants.AdresseA,Constants.DrDo,Constants.Siret,Constants.SiretP, Constants.LibLong,
                Constants.NomCommercial,Constants.NumeroActivite,Constants.CommentaireP,Constants.AdresseP,Constants.RefStagiaire,
                Constants.Insee,Constants.NomS,Constants.PrenomS,Constants.NomJeuneFille,Constants.Sexe,Constants.Civilite,
                Constants.Datenaissance, Constants.IdCps,Constants.Public,Constants.DureeS,Constants.DureeSHtt,Constants.TauxHorsCP,
                Constants.TauxAvecCP,Constants.MontantHorsCP, Constants.MontantAvecCP,Constants.TauxCharge,Constants.MtTotalRemu,
                Constants.MtAllocation,Constants.MtRepas,Constants.NbrRepas, Constants.MtNuit,Constants.NbrNuit,Constants.MtPtDej,
                Constants.NbrPtDej,Constants.MtTransport,Constants.MtCpFormationS, Constants.MtFraisFormateurS,Constants.MtFraisDiversS,
                Constants.DiagnosticPrealable,Constants.NomC, Constants.PrenomC,Constants.Mail,
                Constants.CiviliteC,Constants.CplAdr1,Constants.CplAdr2,Constants.NumVoie,Constants.BisTer, Constants.TypVoie,
                Constants.NomVoie,Constants.CP,Constants.Ville,Constants.Pays,Constants.MentionPart,Constants.Localisation,
                Constants.CommentaireA,Constants.ReferenceAtp,Constants.CommentairesAtp,Constants.AtpContrat,Constants.ReferenceStagiaireAtp,
                Constants.ReferenceContratAtp,Constants.ReferenceEttAtp,Constants.ReferenceFafttAtp,Constants.NomStagiaireAtp,
                Constants.PrenomStagiaireAtp, Constants.DateNaissAtp,Constants.DetailAtpPro,Constants.DateDebutDetAtp,
                Constants.DateFinDetAtp,Constants.DureeFormExtDetAtp, Constants.DureeFormEntDetAtp,Constants.DureeBilanDetAtp,
                Constants.DureeSfiDetAtp,Constants.DureeAccExtDetAtp,Constants.DureeAccIntDetAtp,Constants.DureeEvalExtDetAtp,
                Constants.DureeEvalIntDetAtp,Constants.PrestataireAtp,Constants.SiretPrestataireAtp,Constants.LibLongPrestataireAtp,
                Constants.NumeroActivitePrestataireAtp,Constants.CommentairesPrestataireAtp,Constants.EtablissementSiret,
                Constants.EtablissementTelephone , Constants.EtablissementMail, Constants.EtablissementDrDo,Constants.EtablissementIntitule,
                Constants.EtablissementAdresse ,Constants.Transmission, Constants.Emetteur,Constants.Emetteurs, Constants.CtrtTravail,

                Constants.ModalitePedagogique ,Constants.TypeFormation, Constants.DureeFOAD,Constants.QualificationVisee, Constants.Certifiant,
                Constants.RNCP ,Constants.Formacode, Constants.Domaine,Constants.NiveauVise, Constants.ObjectifOf,
                Constants.ObjectifFormation ,Constants.NirTemporaire, Constants.BOETH,Constants.DureeRealisation, Constants.MtPrimeConges,
                Constants.MtSalaireFormateurS ,Constants.NiveauFormation, Constants.ObentionCertification, Constants.AdresseLieuFormation, Constants.DetailCoutsReels, Constants.ResteACharge
                };
            return balisesConnues.Contains(balise, StringComparer.OrdinalIgnoreCase);
        }
        private void RemoveIfExistsBalise(XmlElement ElemParent, string sTypDossier, string sRefEtt, string sRefStagiaire, string? codeSOR)
        {
           // Collecter d'abord les éléments à supprimer pour ne pas modifier la collection en cours d'itération
            List<XmlElement> nodesToRemove = new List<XmlElement>();

            foreach (XmlNode child in ElemParent.ChildNodes)
            {
                if (child.NodeType != XmlNodeType.Element)
                    continue;

                if (!string.Equals(child.Name, sTypDossier, StringComparison.OrdinalIgnoreCase))
                    continue;

                XmlElement elem = (XmlElement)child;

                string refEttNode = elem.SelectSingleNode(Constants.ReferenceEtt)?.InnerText ?? "";
                string refStagiaireNode = elem.SelectSingleNode(Constants.RefStagiaire)?.InnerText ?? "";
                string codeSORNode = elem.SelectSingleNode(Constants.ReferenceFaftt)?.InnerText ?? "";

                if (refEttNode == (sRefEtt ?? "") &&
                    refStagiaireNode == (sRefStagiaire ?? "") &&
                    codeSORNode == (codeSOR ?? ""))
                {
                    nodesToRemove.Add(elem);
                }
            }

            foreach (var n in nodesToRemove)
            {
                ElemParent.RemoveChild(n);
            }
        }
    }
}