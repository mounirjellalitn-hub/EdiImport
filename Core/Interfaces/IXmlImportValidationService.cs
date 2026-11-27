using EDIImportSOR.Core.Models;

namespace EDIImportSOR.Core.Interfaces;

/// <summary>
/// Validates inbound EDI XML files, either locally or over an open SFTP
/// session, rejecting documents that contain unrecognised tags.
/// </summary>
public interface IXmlImportValidationService
{
    /// <summary>
    /// Validates a local XML file, optionally against the "Retour" XSD
    /// schema.
    /// </summary>
    bool ValidateXml(string xmlFilePath, string type);

    /// <summary>
    /// Validates a remote XML file over an already-connected SFTP session,
    /// failing when the document contains unknown tags.
    /// </summary>
    bool ValidateXmlFTP(ISftpSession sftpSession, string filePath, string fileName, string type);
    bool IsXMLAf(ISftpSession sftpSession, string filePath, string fileName);
}
