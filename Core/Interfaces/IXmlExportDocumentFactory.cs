using System.Xml;
using EDIImportSOR.Model.Contexts.EdiImport;

namespace EDIImportSOR.Core.Interfaces;

/// <summary>
/// Builds the content tags of an outbound (export) EDI dossier XML document.
/// Pure XML/tag-layout logic only — no file or SFTP I/O.
/// </summary>
public interface IXmlExportDocumentFactory
{
    bool CreerXML(XmlDocument document, string titre, ref string generatedFilePath, ref XmlElement? contenus);

    bool CreerElementXML(XmlDocument document, XmlElement parent, XmlElement element, bool isChild, string value);

    bool PopulateStandardExportXml(XmlDocument document, XmlElement parentElement, EdiDossierExport export, string message);

    bool PopulateProExportXml(XmlDocument document, XmlElement parentElement, EdiDossierExport export, string message);

    bool PopulateRejectionExportXml(
        XmlDocument document,
        XmlElement parentElement,
        string ettReference,
        string stagiaireReference,
        string fafReference,
        string motifs,
        string dossierType);
}
