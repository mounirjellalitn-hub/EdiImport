using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Xml;
using EDIImportSOR.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System.Xml;
using System.Xml.Schema;

namespace EDIImportSOR.Infrastructure.Services;

/// <summary>
/// Validates inbound EDI XML files, either locally or over an open SFTP
/// session, rejecting documents that contain unrecognised tags.
/// </summary>
public sealed class XmlImportValidationService : IXmlImportValidationService
{
    private readonly ILogService _logService;
    private readonly ITextEncodingService _textEncodingService;
    private readonly XmlPathsOptions _paths;

    public XmlImportValidationService(
        ILogService logService,
        ITextEncodingService textEncodingService,
        IOptions<XmlPathsOptions> pathsOptions)
    {
        _logService = logService;
        _textEncodingService = textEncodingService;
        _paths = pathsOptions.Value;
    }

    public bool ValidateXml(string xmlFilePath, string type)
    {
        try
        {
            var schemaPath = type == "Retour" ? _paths.CheminXSDEntrant : null;
            using var reader = _textEncodingService.ConvertToUtf8(xmlFilePath);
            Validate(reader, schemaPath);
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
            var schemaPath = type == "Retour" ? _paths.CheminXSDEntrant : null;
            var unknownTagsFound = false;
            var transmissionTagSeen = false;
            var unknownTags = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            using var reader = sftpSession.OpenText(filePath);
            var completed = Validate(reader, schemaPath, xmlReader =>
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

    public bool IsXMLAf(ISftpSession sftpSession, string filePath, string fileName)
    {
        try
        {                      
            using var reader = sftpSession.OpenText(filePath);
            XmlTextReader LireXml = new XmlTextReader(reader);
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(LireXml);            
            return xmlDoc.SelectSingleNode("//" + FileTypeTag.DossierFpe) != null 
                || xmlDoc.SelectSingleNode("//" + FileTypeTag.DossierFspiCdii) != null
                || xmlDoc.SelectSingleNode("//" + FileTypeTag.DossierPlan) != null;
        }
        catch (Exception exc)
        {
            _logService.WriteLog("KO : " + exc.Message);
            return false;
        }
    }
    private bool Validate(TextReader xmlReader, string? schemaPath, Func<XmlReader, bool>? onElement = null)
    {
        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Parse,
            ValidationType = ValidationType.Schema
        };

        if (!string.IsNullOrEmpty(schemaPath))
        {
            var schemas = new XmlSchemaSet();
            schemas.Add(null, schemaPath);
            settings.Schemas = schemas;
            settings.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
        }

        using var reader = XmlReader.Create(xmlReader, settings);
        bool completedFully = true;
        while (reader.Read())
        {
            if (reader.NodeType == XmlNodeType.Element)
            {
                if (onElement != null && !onElement(reader))
                {
                    completedFully = false;
                    break;
                }
            }
        }

        return completedFully;
    }
}

