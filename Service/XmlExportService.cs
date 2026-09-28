
using EDIImportSOR.Model.Contexts.EdiImport;
using EDIImportSOR.Utils;
using Microsoft.Extensions.Configuration;
using System.Xml;

namespace EDIImportSOR.Services;

/// <summary>
/// Modern XML building service implementation
/// </summary>
public sealed class XmlExportService : IXmlExportService
{
    private readonly IConfiguration _configuration;
    private readonly ILogService _logger;
    private readonly IUtilsService _utilsService;
    private string msFichierGenere = "";
    public XmlExportService(IConfiguration configuration, ILogService logger, IUtilsService utilsService)
    {
        _configuration = configuration;
        _logger = logger;
        _utilsService = utilsService;
    }
   
    public bool CreateXmlReturnForFtp(
        XmlDocument document,
        out XmlElement contentElement,
        string fileName,
        string remotePath,
        out string completeFilePath)
    {
        contentElement = null!;
        completeFilePath = string.Empty;

        try
        {
            var returnFtpPath = _configuration.GetValue<string>("CheminReseau:cheminRepRetourFTP")
                ?? throw new InvalidOperationException("CheminReseau:cheminRepRetourFTP configuration is missing");
            var exportPath = _configuration.GetValue<string>("CheminReseau:CheminFichiersXMLExportSignature")
                ?? throw new InvalidOperationException("CheminReseau:CheminFichiersXMLExportSignature configuration is missing");

            completeFilePath = Path.Combine(exportPath, returnFtpPath);

            var directory = new DirectoryInfo(completeFilePath);
            if (!directory.Exists)
            {
                directory.Create();
            }

            if (!CreateXmlStructure(document, fileName, ref completeFilePath, out contentElement))
            {
                _logger.WriteLog($"Error creating XML structure for file {fileName}");
                return false;
            }

            return true;
        }
        catch (Exception exc)
        {
            _logger.WriteLog(exc);
            return false;
        }
    }

    public bool PopulateStandardExportXml(
        XmlDocument document,
        XmlElement parentElement,
        EdiDossierExport export,
        string message)
    {
        try
        {
            var contentElement = document.CreateElement(export.TypeDossier);
            if (!CreateXmlElement(document, parentElement, contentElement, isChild: true, value: string.Empty))
            {
                _logger.WriteLog($"Error creating content element for dossier type {export.TypeDossier}");
                return false;
            }

            if (!CreateStandardContentTags(document, contentElement, export, message))
            {
                _logger.WriteLog("Error creating standard content tags");
                return false;
            }

            parentElement.AppendChild(contentElement);
            return true;
        }
        catch (Exception exc)
        {
            _logger.WriteLog(exc);
            return false;
        }
    }

    public bool PopulateProExportXml(
        XmlDocument document,
        XmlElement parentElement,
        EdiDossierExport export,
        string message)
    {
        try
        {
            var contentElement = document.CreateElement(Constants.DossierPro);
            if (!CreateXmlElement(document, parentElement, contentElement, isChild: true, value: string.Empty))
            {
                _logger.WriteLog("Error creating PRO content element");
                return false;
            }

            if (!CreateProContentTags(document, contentElement, export, message))
            {
                _logger.WriteLog("Error creating PRO content tags");
                return false;
            }

            parentElement.AppendChild(contentElement);
            return true;
        }
        catch (Exception exc)
        {
            _logger.WriteLog(exc);
            return false;
        }
    }

    public bool PopulateRejectionExportXml(
        XmlDocument document,
        XmlElement parentElement,
        string ettReference,
        string stagiaireReference,
        string fafReference,
        string motifs,
        string dossierType)
    {
        try
        {
            var contentElement = document.CreateElement(dossierType);
            if (!CreateXmlElement(document, parentElement, contentElement, isChild: true, value: string.Empty))
            {
                _logger.WriteLog($"Error creating rejection content element for type {dossierType}");
                return false;
            }

            if (!CreateRejectionContentTags(document, contentElement, ettReference, stagiaireReference, fafReference, motifs))
            {
                _logger.WriteLog("Error creating rejection content tags");
                return false;
            }

            parentElement.AppendChild(contentElement);
            return true;
        }
        catch (Exception exc)
        {
            _logger.WriteLog(exc);
            return false;
        }
    }

    private bool CreateXmlStructure(
        XmlDocument document,
        string title,
        ref string filePath,
        out XmlElement contentElement)
    {
        contentElement = null!;

        try
        {
            filePath = Path.Combine(filePath, title);
            document.RemoveAll();

            var xmlDeclaration = document.CreateXmlDeclaration("1.0", "utf-8", null);
            var transmissionNode = document.CreateElement(Constants.Transmission);

            document.InsertBefore(xmlDeclaration, document.DocumentElement);
            document.AppendChild(transmissionNode);

            contentElement = transmissionNode;
            return true;
        }
        catch (Exception exc)
        {
            _logger.WriteLog(exc);
            return false;
        }
    }

    private bool CreateXmlElement(
        XmlDocument document,
        XmlElement parentElement,
        XmlElement newElement,
        bool isChild,
        string value)
    {
        try
        {
            if (isChild)
            {
                document.DocumentElement?.PrependChild(newElement);
            }
            else
            {
                if (!string.IsNullOrEmpty(value))
                {
                    newElement.InnerText = value;
                }
                parentElement.AppendChild(newElement);
            }
            return true;
        }
        catch (Exception exc)
        {
            _logger.WriteLog(exc);
            return false;
        }
    }

    private bool CreateStandardContentTags(
        XmlDocument document,
        XmlElement parentElement,
        EdiDossierExport export,
        string message)
    {
        parentElement.RemoveAll();

        var elements = new Dictionary<string, string>
        {
            [Constants.ReferenceStagiaire] = export.ReferenceStagiaire ?? string.Empty,
            [Constants.DateRemb] = export.DateRemboursement?.ToString("dd/MM/yyyy") ?? string.Empty,
            [Constants.MontantRemb] = export.MontantRemb.ToString(),
            [Constants.CommentRemb] = export.CommentRemb ?? string.Empty,
            [Constants.NumVirement] = export.NumVirement ?? string.Empty,
            [Constants.NomStagiaire] = export.NomStagiaire ?? string.Empty,
            [Constants.ReferenceETT] = export.RefDossierEtt ?? string.Empty,
            [Constants.DateDeb] = export.DateDeb?.ToString("dd/MM/yyyy") ?? string.Empty,
            [Constants.DateFinSign] = export.DateFin?.ToString("dd/MM/yyyy") ?? string.Empty,
            [Constants.IntituleFormation] = export.IntituleFormation ?? string.Empty,
            [Constants.Anomalie] = message
        };

        return CreateElementsFromDictionary(document, parentElement, elements);
    }

    private bool CreateProContentTags(
        XmlDocument document,
        XmlElement parentElement,
        EdiDossierExport export,
        string message)
    {
        parentElement.RemoveAll();

        var elements = new Dictionary<string, string>
        {
            [Constants.ReferenceAtp] = export.ReferenceAtp ?? string.Empty,
            [Constants.ReferenceStagiaire] = export.ReferenceStagiaire ?? string.Empty,
            [Constants.DateRemb] = export.DateRemboursement?.ToString("dd/MM/yyyy") ?? string.Empty,
            [Constants.MontantRemb] = export.MontantRemb.ToString(),
            [Constants.CommentRemb] = export.CommentRemb ?? string.Empty,
            [Constants.NumVirement] = export.NumVirement ?? string.Empty,
            [Constants.NomStagiaire] = export.NomStagiaire ?? string.Empty,
            [Constants.ReferenceContrat] = string.Empty,
            [Constants.ReferenceETT] = export.RefDossierEtt ?? string.Empty,
            [Constants.DateDeb] = export.DateDeb?.ToString("dd/MM/yyyy") ?? string.Empty,
            [Constants.DateFinSign] = export.DateFin?.ToString("dd/MM/yyyy") ?? string.Empty,
            [Constants.IntituleFormation] = export.IntituleFormation ?? string.Empty,
            [Constants.Anomalie] = message,
            [Constants.DureeFormExt] = export.Duree?.ToString() ?? string.Empty
        };

        return CreateElementsFromDictionary(document, parentElement, elements);
    }

    private bool CreateRejectionContentTags(
        XmlDocument document,
        XmlElement parentElement,
        string ettReference,
        string stagiaireReference,
        string fafReference,
        string motifs)
    {
        parentElement.RemoveAll();

        var elements = new Dictionary<string, string>
        {
            [Constants.ReferenceETT] = ettReference,
            [Constants.ReferenceStagiaire] = stagiaireReference,
            [Constants.ReferenceFAF] = fafReference,
            [Constants.Anomalie] = motifs
        };

        return CreateElementsFromDictionary(document, parentElement, elements);
    }

    private bool CreateElementsFromDictionary(
        XmlDocument document,
        XmlElement parentElement,
        Dictionary<string, string> elements)
    {
        foreach (var (tagName, value) in elements)
        {
            var element = document.CreateElement(tagName);
            if (!CreateXmlElement(document, parentElement, element, isChild: false, value))
            {
                _logger.WriteLog($"Error creating XML element: {tagName}");
                return false;
            }
        }

        return true;
    }


    /// <summary>
    /// Création du fichier XML de retour
    /// </summary>
    /// <param name="XdocOutput">Document XML en sortie</param>
    /// <param name="Contenus">Nom de la balise racine du document XML en sortie</param>
    /// <param name="sFileName">Nom du fichier XML généré correspondant au du document XML</param>
    /// <param name="msFichierGenere">Nom du fichier XML généré y compris le chemin complet correspondant au du document XML</param>
    /// <returns></returns>
    public bool CreateXmlReturn(XmlDocument XdocOutput, ref XmlElement Contenus, string sFileName, ref string msFichierGenere)
    {
        try
        {
            //string sCheminInitial = System.Configuration.ConfigurationManager.AppSettings["CheminFichiersExport"];
            string sCheminInitial = _configuration.GetValue<string>("CheminReseau:CheminFichiersExport") ?? "";
            DirectoryInfo oIoDir = null;

            msFichierGenere = sCheminInitial + msFichierGenere;
            msFichierGenere += _configuration.GetValue<string>("CheminReseau:FinChemin");

            // Récupère le répertoire généré
            oIoDir = new System.IO.DirectoryInfo(msFichierGenere);
            if (!Directory.Exists(oIoDir.FullName))
                Directory.CreateDirectory(oIoDir.FullName);
            // Création du fichier vide
            if (!CreerXML(XdocOutput, sFileName, ref msFichierGenere, ref Contenus))
            {
                _logger.WriteLog("Erreur sur Creer_XML à l'appel de CreerXML (fichier " + sFileName + ")");
                return false;
            }
        }
        catch (Exception exc)
        {
            _logger.WriteLog(exc);
            return false;
        }

        return true;
    }
    /// <summary>
    /// Création du fichier XML de retour
    /// </summary>
    /// <param name="XdocOutput">Document XML en sortie</param>
    /// <param name="Contenus">Nom de la balise racine du document XML en sortie</param>
    /// <param name="sFileName">Nom du fichier XML généré correspondant au du document XML</param>
    /// <param name="msFichierGenere">Nom du fichier XML généré y compris le chemin complet correspondant au du document XML</param>
    /// <returns></returns>
    public bool CreateXmlReturnFTP(XmlDocument XdocOutput, ref XmlElement Contenus, string sFileName, ref string msFichierGenere, ref string msCheminCompletFicherCree)
    {
        try
        {
            string cheminRepRetourFTP = _configuration.GetValue<string>("CheminReseau:cheminRepRetourFTP") ?? "";
            string sCheminInitial = _configuration.GetValue<string>("CheminReseau:CheminFichiersXMLExportSignature") ?? "";
            DirectoryInfo oIoDir = null;

            msCheminCompletFicherCree = sCheminInitial + "\\" + cheminRepRetourFTP + "\\";

            // Récupère le répertoire généré
            oIoDir = new System.IO.DirectoryInfo(msCheminCompletFicherCree);

            // Création du fichier vide
            if (!CreerXML(XdocOutput, sFileName, ref msCheminCompletFicherCree, ref Contenus))
            {
                _logger.WriteLog("Erreur sur Creer_XML à l'appel de CreerXML (fichier " + sFileName + ")");
                return false;
            }
            //				msCheminCompletFicherCree = msCheminCompletFicherCree + "\\"+ sFileName;
        }
        catch (Exception exc)
        {
            _logger.WriteLog(exc);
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
        try
        {
            msFichierGenere += sTitre;

            //Efface le contenu du XmlDoc
            XmlDoc.RemoveAll();

            // Creer la balise de declaration
            XmlDeclaration xmlDeclaration = XmlDoc.CreateXmlDeclaration("1.0", "utf-8", null);

            #region Creer le noeud racine du document XML : Transmission

            XmlElement Node_Transmission = XmlDoc.CreateElement("Transmission");

            XmlDoc.InsertBefore(xmlDeclaration, XmlDoc.DocumentElement);
            XmlDoc.AppendChild(Node_Transmission);

            #endregion

            Contenus = Node_Transmission;
        }
        catch (Exception exc)
        {
            _logger.WriteLog(exc);
            return false;
        }
        return true;
    }

    /// <summary>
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
            if (Enfant)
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
            _logger.WriteLog(exc);
            return false;
        }
        return true;
    }




    /// <summary>
    /// Alimentation du fichier XML spécifique au PEC
    /// </summary>
    /// <param name="XmlDoc">Document XML</param>
    /// <param name="Contenus">Nom de la balise mère du document XML en sortie</param>
    /// <returns></returns>
    public bool AlimenterXmlAFRejet(ref XmlDocument XmlDoc, ref XmlElement ElemParent, string Dos_ref_ett,
        string Dos_ref_stagiaire, string Dos_ref_fafTT, string Dos_motifs, string typeDossier)
    {
        int iRang = 0;

        try
        {
            // Création de l'élément Contenus
            XmlElement Contenus = XmlDoc.CreateElement(typeDossier);

            if (!CreerElementXML(XmlDoc, ElemParent, Contenus, true, ""))
            {
                _logger.WriteLog("Erreur sur Creer_XML pour le fichier " + msFichierGenere + "\n Appel à moElementBalisesXML.CreerElementXML");
                return false;
            }

            // Construire le Corps du XML Balise <Contenus>
            if (!CreateBaliseContenusRejet(XmlDoc, iRang, Contenus, Dos_ref_ett,
                Dos_ref_stagiaire, Dos_ref_fafTT, Dos_motifs))
            {
                _logger.WriteLog("Erreur sur Creer_XML pour le fichier " + msFichierGenere + "\n Appel à CreateBaliseContenus");
                return false;
            }

            // Ajout de l'élément contenu à la balise mère
            ElemParent.AppendChild(Contenus);
        }
        catch (Exception exc)
        {
            _logger.WriteLog(exc);
            return false;
        }
        return true;
    }


    public bool AlimenterXmlRejet(ref XmlDocument XmlDoc, ref XmlElement ElemParent, string DosEmetteur)
    {
        // Création de l'élément Contenus
        XmlElement Contenus = XmlDoc.CreateElement(Constants.Transmission);

        // Ajout de l'élément contenu à la balise mère
        ElemParent.AppendChild(Contenus);



        XmlElement RefStagiaire = XmlDoc.CreateElement(Constants.Emetteur);

        if (!CreerElementXML(XmlDoc, Contenus, RefStagiaire, false, DosEmetteur.ToString()))
        {
            _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML RefETT");
            return false;
        }
        return true;

    }
    /// <summary>
    /// Alimentation du fichier XML spécifique à la PEC
    /// </summary>
    /// <param name="XmlDoc">Document XML</param>
    /// <param name="Contenus">Nom de la balise mère du document XML en sortie</param>
    /// <returns></returns>
    public bool AlimenterXmlAF(ref XmlDocument XmlDoc, ref XmlElement ElemParent, EdiDossierExport export, /*string Dos_RefStagiaire, string Dos_DatSignature,
                                        decimal Dos_MtRemb, string Dos_Commentaire, string Dos_NumVersement, string Dos_Nom, string Dos_Prenom,
                                        string Dos_RefETT, string Dos_DatDebutForm, string Dos_DatFinForm, string Dos_Intitule, */string sMessage)
    {
        int iRang = 0;

        try
        {
            // Création de l'élément Contenus
            XmlElement Contenus = XmlDoc.CreateElement(export.TypeDossier);

            if (!CreerElementXML(XmlDoc, ElemParent, Contenus, true, ""))
            {
                _logger.WriteLog("Erreur sur Creer_XML pour le fichier " + msFichierGenere + "\n Appel à moElementBalisesXML.CreerElementXML");
                return false;
            }

            // Construire le Corps du XML Balise <Contenus>
            if (!CreateBaliseContenus(XmlDoc, iRang, Contenus, export,/* Dos_RefStagiaire, Dos_DatSignature, Dos_MtRemb, 0, 0, Dos_Commentaire, Dos_NumVersement,
                                            Dos_Nom, Dos_Prenom, Dos_RefETT, Dos_DatDebutForm, Dos_DatFinForm, Dos_Intitule,*/ sMessage))
            {
                _logger.WriteLog("Erreur sur Creer_XML pour le fichier " + msFichierGenere + "\n Appel à CreateBaliseContenus");
                return false;
            }

            // Ajout de l'élément contenu à la balise mère
            ElemParent.AppendChild(Contenus);
        }
        catch (Exception exc)
        {
            _logger.WriteLog(exc);
            return false;
        }
        return true;
    }

    /// <summary>
    /// Permet de créer la balise Contenus spécifique PEC/FPE 
    /// </summary>
    /// <param name="XmlDoc"></param>
    /// <param name="ElemParent"></param>
    /// <param name="iRang"></param>
    /// <returns></returns>
    public bool CreateBaliseContenus(XmlDocument XmlDoc, int iRang, XmlElement ElemParent, EdiDossierExport export, string sMessage)
    {
        try
        {
            //On supprime tout les éléments fils
            ElemParent.RemoveAll();

            #region Balise RefStagiaire

            XmlElement RefStagiaire = XmlDoc.CreateElement(Constants.ReferenceStagiaire);

            if (!CreerElementXML(XmlDoc, ElemParent, RefStagiaire, false, export.ReferenceStagiaire))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML RefETT");
                return false;
            }

            #endregion Balise RefStagiaire

            #region Balise DatSignature

            XmlElement DatSignature = XmlDoc.CreateElement(Constants.DateRemb);

            if (!CreerElementXML(XmlDoc, ElemParent, DatSignature, false, export.DateRemboursement.HasValue ? export.DateRemboursement.Value.ToString("dd/MM/yyyy") : ""))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML DatSignature");
                return false;
            }

            #endregion  Balise DatSignature

            #region Balise MtRemb

            XmlElement MtRemb = XmlDoc.CreateElement(Constants.MontantRemb);

            if (!CreerElementXML(XmlDoc, ElemParent, MtRemb, false, export.MontantRemb.ToString()))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML MtRemb");
                return false;
            }

            #endregion  Balise MtRemb

            #region Balise Commentaire

            XmlElement Commentaire = XmlDoc.CreateElement(Constants.CommentRemb);

            if (!CreerElementXML(XmlDoc, ElemParent, Commentaire, false, export.CommentRemb))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML Commentaire");
                return false;
            }

            #endregion  Balise DatSignature

            #region Balise NumVersement

            XmlElement NumVersement = XmlDoc.CreateElement(Constants.NumVirement);

            if (!CreerElementXML(XmlDoc, ElemParent, NumVersement, false, export.NumVirement))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML NumVersement");
                return false;
            }

            #endregion  Balise DatSignature

            #region Balise Nom

            XmlElement Nom = XmlDoc.CreateElement(Constants.NomStagiaire);

            if (!CreerElementXML(XmlDoc, ElemParent, Nom, false, export.NomStagiaire))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML Nom");
                return false;
            }

            #endregion  Balise DatSignature

            #region Balise Prenom
            //				XmlElement Prenom = XmlDoc.CreateElement("Prenom");
            //
            //				if( !CreerElementXML( XmlDoc, ElemParent, Nom, false, Dos_Prenom ))
            //				{
            //					_logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name 
            //						+ "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML Prenom");
            //					return false;
            //				}
            #endregion  Balise DatSignature

            #region Balise RefETT

            XmlElement RefETT = XmlDoc.CreateElement(Constants.ReferenceETT);

            if (!CreerElementXML(XmlDoc, ElemParent, RefETT, false, export.RefDossierEtt))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML RefETT");
                return false;
            }

            #endregion  Balise DatSignature

            #region Balise DatDebutForm

            XmlElement DatDebutForm = XmlDoc.CreateElement(Constants.DateDeb);

            if (!CreerElementXML(XmlDoc, ElemParent, DatDebutForm, false, export.DateDeb.HasValue ? export.DateDeb.Value.ToString("dd/MM/yyyy") : ""))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML DatDebutForm");
                return false;
            }

            #endregion  Balise DatSignature

            #region Balise DatFinForm

            XmlElement DatFinForm = XmlDoc.CreateElement(Constants.DateFinSign);

            if (!CreerElementXML(XmlDoc, ElemParent, DatFinForm, false, export.DateFin.HasValue ? export.DateFin.Value.ToString("dd/MM/yyyy") : ""))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML DatFinForm");
                return false;
            }

            #endregion  Balise DatSignature

            #region Balise Intitule

            XmlElement Intitule = XmlDoc.CreateElement(Constants.IntituleFormation);

            if (!CreerElementXML(XmlDoc, ElemParent, Intitule, false, export.IntituleFormation))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML Intitule");
                return false;
            }

            #endregion  Balise DatSignature

            #region Balise MessageErreur

            XmlElement MessageErreur = XmlDoc.CreateElement(Constants.Anomalie);

            if (!CreerElementXML(XmlDoc, ElemParent, MessageErreur, false, sMessage))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML MessageErreur");
                return false;
            }

            #endregion

        }
        catch (Exception exc)
        {
            _logger.WriteLog(exc);
            return false;
        }

        return true;
    }
    /// <summary>
    /// Permet de créer la balise Contenus spécifique PEC/FPE 
    /// </summary>
    /// <param name="XmlDoc"></param>
    /// <param name="ElemParent"></param>
    /// <param name="iRang"></param>
    /// <returns></returns>
    public bool CreateBaliseContenusRejet(XmlDocument XmlDoc, int iRang, XmlElement ElemParent, string Dos_RefETT,
        string Dos_RefStagiaire, string Dos_RefFAF, string Dos_motifs)
    {
        try
        {
            //On supprime tout les éléments fils
            ElemParent.RemoveAll();

            #region Balise RefETT

            XmlElement RefETT = XmlDoc.CreateElement(Constants.ReferenceETT);

            if (!CreerElementXML(XmlDoc, ElemParent, RefETT, false, Dos_RefETT))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML RefETT");
                return false;
            }

            #endregion

            #region Balise RefStagiaire

            XmlElement RefStagiaire = XmlDoc.CreateElement(Constants.ReferenceStagiaire);

            if (!CreerElementXML(XmlDoc, ElemParent, RefStagiaire, false, Dos_RefStagiaire.ToString()))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML RefETT");
                return false;
            }

            #endregion

            #region Balise ReferenceFAF

            XmlElement RefContrat = XmlDoc.CreateElement(Constants.ReferenceFAF);

            if (!CreerElementXML(XmlDoc, ElemParent, RefContrat, false, Dos_RefFAF))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML ReferenceContrat");
                return false;
            }

            #endregion

            #region Balise Motifs

            XmlElement RefMotif = XmlDoc.CreateElement(Constants.Anomalie);

            if (!CreerElementXML(XmlDoc, ElemParent, RefMotif, false, Dos_motifs))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML ReferenceContrat");
                return false;
            }

            #endregion

        }
        catch (Exception exc)
        {
            _logger.WriteLog(exc);
            return false;
        }

        return true;
    }


    /// <summary>
    /// Alimentation du fichier XML spécifique à la PRO
    /// </summary>
    /// <param name="XmlDoc">Document XML</param>
    /// <param name="Contenus">Nom de la balise mère du document XML en sortie</param>
    /// <returns></returns>
    public bool AlimenterXmlPro(ref XmlDocument XmlDoc, ref XmlElement ElemParent, EdiDossierExport export/*string Dos_RefAtp, string Dos_RefStagiaire, string Dos_DatSignature,
                                    decimal Dos_MtRemb, string Dos_Commentaire, string Dos_NumVersement, string Dos_Nom, string Dos_RefContrat,
                                    string Dos_RefETT, string Dos_DatDebutForm, string Dos_DatFinForm, string Dos_Intitule, string Dos_DureeFormEnt, string Dos_DureeFormExt, string Dos_DureeFormBilan*/, string sMessage)
    {
        int iRang = 0;

        try
        {
            // Création de l'élément Contenus
            XmlElement Contenus = XmlDoc.CreateElement(Constants.DossierPro);

            if (!CreerElementXML(XmlDoc, ElemParent, Contenus, true, ""))
            {
                _logger.WriteLog("Erreur sur Creer_XML pour le fichier " + msFichierGenere + "\n Appel à moElementBalisesXML.CreerElementXML");
                return false;
            }

            // Construire le Corps du XML Balise <Contenus>
            if (!CreateBaliseContenusPro(XmlDoc, iRang, Contenus, export,/* Dos_RefAtp, Dos_RefStagiaire, Dos_DatSignature, Dos_MtRemb, Dos_Commentaire,
                    Dos_NumVersement, Dos_Nom, Dos_RefContrat, Dos_RefETT, Dos_DatDebutForm, Dos_DatFinForm, Dos_Intitule, Dos_DureeFormEnt, Dos_DureeFormExt, Dos_DureeFormBilan,*/ sMessage))
            {
                _logger.WriteLog("Erreur sur Creer_XML pour le fichier " + msFichierGenere + "\n Appel à CreateBaliseContenusPro");
                return false;
            }

            // Ajout de l'élément contenu à la balise mère
            ElemParent.AppendChild(Contenus);
        }
        catch (Exception exc)
        {
            _logger.WriteLog(exc);
            return false;
        }
        return true;
    }
    /// <summary>
    /// Permet de créer la balise Contenus spécifique PRO
    /// </summary>
    /// <param name="XmlDoc"></param>
    /// <param name="ElemParent"></param>
    /// <param name="iRang"></param>
    /// <returns></returns>
    public bool CreateBaliseContenusPro(XmlDocument XmlDoc, int iRang, XmlElement ElemParent, EdiDossierExport export, /*string Dos_RefAtp, string Dos_RefStagiaire, string Dos_DatSignature,
                                            decimal Dos_MtRemb, string Dos_Commentaire, string Dos_NumVersement, string Dos_Nom, string Dos_RefContrat,
                                            string Dos_RefETT, string Dos_DatDebutForm, string Dos_DatFinForm, string Dos_Intitule, string Dos_DureeFormEnt, string Dos_DureeFormExt, string Dos_DureeFormBilan,*/ string sMessage)
    {
        try
        {
            //On supprime tout les éléments fils
            ElemParent.RemoveAll();

            #region Balise ReferenceAtp

            XmlElement RefAtp = XmlDoc.CreateElement(Constants.ReferenceAtp);

            if (!CreerElementXML(XmlDoc, ElemParent, RefAtp, false, export.ReferenceAtp))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML ReferenceAtp");
                return false;
            }

            #endregion Balise ReferenceAtp

            #region Balise RefStagiaire

            XmlElement RefStagiaire = XmlDoc.CreateElement(Constants.ReferenceStagiaire);

            if (!CreerElementXML(XmlDoc, ElemParent, RefStagiaire, false, export.ReferenceStagiaire ?? ""))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML RefETT");
                return false;
            }

            #endregion Balise RefStagiaire

            #region Balise DatSignature

            XmlElement DatSignature = XmlDoc.CreateElement(Constants.DateRemb);

            if (!CreerElementXML(XmlDoc, ElemParent, DatSignature, false, export.DateRemboursement.HasValue ? export.DateRemboursement.Value.ToString("dd/MM/yyyy") : ""))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML DatSignature");
                return false;
            }

            #endregion  Balise DatSignature

            #region Balise MtRemb

            XmlElement MtRemb = XmlDoc.CreateElement(Constants.MontantRemb);

            if (!CreerElementXML(XmlDoc, ElemParent, MtRemb, false, export.MontantRemb.ToString()))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML MtRemb");
                return false;
            }

            #endregion  Balise MtRemb

            #region Balise Commentaire

            XmlElement Commentaire = XmlDoc.CreateElement(Constants.CommentRemb);

            if (!CreerElementXML(XmlDoc, ElemParent, Commentaire, false, export.CommentRemb))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML Commentaire");
                return false;
            }

            #endregion  Balise DatSignature

            #region Balise NumVersement

            XmlElement NumVersement = XmlDoc.CreateElement(Constants.NumVirement);

            if (!CreerElementXML(XmlDoc, ElemParent, NumVersement, false, export.NumVirement))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML NumVersement");
                return false;
            }

            #endregion  Balise DatSignature

            #region Balise Nom

            XmlElement Nom = XmlDoc.CreateElement(Constants.NomStagiaire);

            if (!CreerElementXML(XmlDoc, ElemParent, Nom, false, export.NomStagiaire))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML Nom");
                return false;
            }

            #endregion  Balise DatSignature

            #region Balise ReferenceContrat

            XmlElement RefContrat = XmlDoc.CreateElement(Constants.ReferenceContrat);

            if (!CreerElementXML(XmlDoc, ElemParent, RefContrat, false, ""))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML ReferenceContrat");
                return false;
            }

            #endregion  Balise DatSignature

            #region Balise RefETT

            XmlElement RefETT = XmlDoc.CreateElement(Constants.ReferenceETT);

            if (!CreerElementXML(XmlDoc, ElemParent, RefETT, false, export.RefDossierEtt))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML RefETT");
                return false;
            }

            #endregion  Balise DatSignature

            #region Balise DatDebutForm

            XmlElement DatDebutForm = XmlDoc.CreateElement(Constants.DateDeb);

            if (!CreerElementXML(XmlDoc, ElemParent, DatDebutForm, false, export.DateDeb.HasValue ? export.DateDeb.Value.ToString("dd/MM/yyyy") : ""))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML DatDebutForm");
                return false;
            }

            #endregion  Balise DatSignature

            #region Balise DatFinForm

            XmlElement DatFinForm = XmlDoc.CreateElement(Constants.DateFinSign);

            if (!CreerElementXML(XmlDoc, ElemParent, DatFinForm, false, export.DateFin.HasValue ? export.DateFin.Value.ToString("dd/MM/yyyy") : ""))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML DatFinForm");
                return false;
            }

            #endregion  Balise DatSignature

            #region Balise Intitule

            XmlElement Intitule = XmlDoc.CreateElement(Constants.IntituleFormation);

            if (!CreerElementXML(XmlDoc, ElemParent, Intitule, false, export.IntituleFormation))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML Intitule");
                return false;
            }

            #endregion  Balise DatSignature

            #region Balise MessageErreur

            XmlElement MessageErreur = XmlDoc.CreateElement(Constants.Anomalie);

            if (!CreerElementXML(XmlDoc, ElemParent, MessageErreur, false, sMessage))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML MessageErreur");
                return false;
            }

            #endregion


            XmlElement MessageFormExt = XmlDoc.CreateElement(Constants.DureeFormExt);

            if (!CreerElementXML(XmlDoc, ElemParent, MessageFormExt, false, export.Duree.ToString()))
            {
                _logger.WriteLog("Erreur sur clsElementBalisesXML.Element_Contenus XmlDoc = " + XmlDoc.Name
                    + "\nElemParent = " + ElemParent.Name + "\nAppel de CreerElementXML MessageErreur");
                return false;
            }
        }
        catch (Exception exc)
        {
            _logger.WriteLog(exc);
            return false;
        }

        return true;
    }


}