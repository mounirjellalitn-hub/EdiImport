using System.Xml;
using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Xml;
using Microsoft.Extensions.Configuration;

namespace EDIImportSOR.Infrastructure.Services;

/// <summary>
/// Validates inbound EDI XML files, either locally or over an open SFTP
/// session, rejecting documents that contain unrecognised tags.
/// </summary>
public sealed class XmlImportValidationService : IXmlImportValidationService
{
    private readonly ILogService _logService;
    private readonly IXmlStreamValidator _xmlStreamValidator;
    private readonly ITextEncodingService _textEncodingService;
    private readonly IXmlPathsProvider _xmlPathsProvider;

    public XmlImportValidationService(
        ILogService logService,
        IXmlStreamValidator xmlStreamValidator,
        ITextEncodingService textEncodingService,
        IXmlPathsProvider xmlPathsProvider)
    {
        _logService = logService;
        _xmlStreamValidator = xmlStreamValidator;
        _textEncodingService = textEncodingService;
        _xmlPathsProvider = xmlPathsProvider;
    }

    public bool ValidateXml(string xmlFilePath, string type)
    {
        try
        {
            var schemaPath = type == "Retour" ? _xmlPathsProvider.CheminXSDEntrant : null;
            using var reader = _textEncodingService.ConvertToUtf8(xmlFilePath);
            _xmlStreamValidator.Validate(reader, schemaPath);
            _logService.WriteLog($"Fichier xml {xmlFilePath} validé");
            return true;
        }
        catch (Exception exc)
        {
            _logService.WriteLog(exc);
            return false;
        }
    }

    public bool ValidateXmlFTP(ISftpSession sftpSession, string filePath, string fileName, string type)
    {
        try
        {
            var schemaPath = type == "Retour" ? _xmlPathsProvider.CheminXSDEntrant : null;
            var unknownTagsFound = false;
            var transmissionTagSeen = false;
            var unknownTags = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            using var reader = sftpSession.OpenText(filePath);
            var completed = _xmlStreamValidator.Validate(reader, schemaPath, xmlReader =>
            {
                if (!transmissionTagSeen)
                {
                    if (xmlReader.Name == EnvelopeXmlTag.Transmission.ToTagName())
                    {
                        transmissionTagSeen = true;
                    }
                    else
                    {
                        _logService.WriteLog("KO fichier vide");
                        return false;
                    }
                }

                if (!KnownXmlTags.IsKnownImportTag(xmlReader.Name) && unknownTags.Add(xmlReader.Name))
                {
                    _logService.WriteLog("KO balise inconnue: " + xmlReader.Name);
                    unknownTagsFound = true;
                }

                return true;
            });

            if (!completed || unknownTagsFound)
            {
                return false;
            }

            _logService.WriteLog($"Fichier xml {fileName} validé");
            return true;
        }
        catch (Exception exc)
        {
            _logService.WriteLog("KO : " + exc.Message);
            return false;
        }
    }
}
