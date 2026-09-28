
using EDIImportSOR.Model.Contexts.EdiImport;
using System.Xml;

namespace EDIImportSOR.Services;

/// <summary>
/// Interface for XML building operations
/// </summary>
public interface IXmlExportService
{
    /// <summary>
    /// Creates an XML return file for FTP export
    /// </summary>
    bool CreateXmlReturnForFtp(
        XmlDocument document,
        out XmlElement contentElement,
        string fileName,
        string remotePath,
        out string completeFilePath);

    /// <summary>
    /// Populates XML for standard AF exports (FPE/PEC/FSPI)
    /// </summary>
    bool PopulateStandardExportXml(
        XmlDocument document,
        XmlElement parentElement,
        EdiDossierExport export,
        string message);

    /// <summary>
    /// Populates XML for PRO ATP exports
    /// </summary>
    bool PopulateProExportXml(
        XmlDocument document,
        XmlElement parentElement,
        EdiDossierExport export,
        string message);

    /// <summary>
    /// Populates XML for rejection exports
    /// </summary>
    bool PopulateRejectionExportXml(
        XmlDocument document,
        XmlElement parentElement,
        string ettReference,
        string stagiaireReference,
        string fafReference,
        string motifs,
        string dossierType);
    bool CreateXmlReturnFTP(XmlDocument XdocOutput, ref XmlElement Contenus, string sFileName, ref string msFichierGenere, ref string msCheminCompletFicherCree);
    bool AlimenterXmlAF(ref XmlDocument XmlDoc, ref XmlElement ElemParent, EdiDossierExport export, /*string Dos_RefStagiaire, string Dos_DatSignature,
                                        decimal Dos_MtRemb, string Dos_Commentaire, string Dos_NumVersement, string Dos_Nom, string Dos_Prenom,
                                        string Dos_RefETT, string Dos_DatDebutForm, string Dos_DatFinForm, string Dos_Intitule, */string sMessage);
    bool AlimenterXmlPro(ref XmlDocument XmlDoc, ref XmlElement ElemParent, EdiDossierExport export/*string Dos_RefAtp, string Dos_RefStagiaire, string Dos_DatSignature,
                                    decimal Dos_MtRemb, string Dos_Commentaire, string Dos_NumVersement, string Dos_Nom, string Dos_RefContrat,
                                    string Dos_RefETT, string Dos_DatDebutForm, string Dos_DatFinForm, string Dos_Intitule, string Dos_DureeFormEnt, string Dos_DureeFormExt, string Dos_DureeFormBilan*/, string sMessage);

}