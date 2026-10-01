using System.Xml;

namespace EDIImportSOR.Core.Interfaces;

/// <summary>
/// Builds the "return" (acknowledgement) XML document sent back after an
/// EDI dossier import, using tag names from <c>Core.Xml</c> enums instead of
/// the former flat <c>Utils.Constants</c> strings.
/// </summary>
public interface IXmlImportDocumentFactory
{
    /// <summary>
    /// Creates the output directory (optionally dated/archived) and the
    /// initial XML document for a batch of return files.
    /// </summary>
    bool CreateXmlReturn(
        XmlDocument document,
        ref XmlElement? contenus,
        string fileName,
        ref string generatedFilePath,
        string cheminRelatif,
        string? extensionFichierRetour,
        bool archiver);

    /// <summary>
    /// Resets <paramref name="document"/> and builds the root
    /// "Transmission"/"Emetteur" envelope, computing the generated file path.
    /// </summary>
    bool CreerXML(XmlDocument document, string titre, ref string generatedFilePath, ref XmlElement? contenus, string? extensionFichierRetour = null);

    /// <summary>
    /// Appends <paramref name="element"/> as a child of
    /// <paramref name="parent"/>, or prepends it to the document root when
    /// <paramref name="isChild"/> is true.
    /// </summary>
    bool CreerElementXML(XmlDocument document, XmlElement parent, XmlElement element, bool isChild, string value);

    /// <summary>
    /// Appends (replacing any previous entry for the same dossier) a
    /// "Contenu" element describing the outcome of importing one dossier.
    /// </summary>
    bool AlimenterXML(ref XmlDocument document, ref XmlElement parent, string refEtt, string refStagiaire, string? codeSor, string messageErreur, string typeDossier);
}
