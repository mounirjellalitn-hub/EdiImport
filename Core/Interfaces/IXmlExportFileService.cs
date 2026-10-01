using System.Xml;

namespace EDIImportSOR.Core.Interfaces;

/// <summary>
/// Resolves the output path and initializes the XML document for a
/// generated export file destined to be sent over FTP.
/// </summary>
public interface IXmlExportFileService
{
    bool CreateXmlReturnFTP(
        XmlDocument document,
        ref XmlElement? contenus,
        string fileName,
        ref string? generatedFilePath,
        ref string completeFilePath);
}
