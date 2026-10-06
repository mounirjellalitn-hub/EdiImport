using System.Xml;
using EDIImportSOR.Core.Interfaces;
using Microsoft.Extensions.Configuration;

namespace EDIImportSOR.Infrastructure.Services;

/// <summary>
/// Resolves the output path for a generated export XML file destined to be
/// sent over FTP and delegates document initialization to
/// <see cref="IXmlExportDocumentFactory"/>.
/// </summary>
public sealed class XmlExportFileService : IXmlExportFileService
{
    private readonly IConfiguration _configuration;
    private readonly ILogService _logService;
    private readonly IXmlExportDocumentFactory _documentFactory;

    public XmlExportFileService(IConfiguration configuration, ILogService logService, IXmlExportDocumentFactory documentFactory)
    {
        _configuration = configuration;
        _logService = logService;
        _documentFactory = documentFactory;
    }

    public bool CreateXmlReturnFTP(
        XmlDocument document,
        ref XmlElement? contenus,
        string fileName,
        ref string? generatedFilePath,
        ref string completeFilePath)
    {
        try
        {
            var cheminRepRetourFTP = _configuration.GetValue<string>("CheminReseau:cheminRepRetourFTP") ?? "";
            var cheminInitial = _configuration.GetValue<string>("CheminReseau:CheminFichiersXMLExportSignature") ?? "";

            completeFilePath = cheminInitial + "\\" + cheminRepRetourFTP + "\\";

            if (!_documentFactory.CreerXML(document, fileName, ref completeFilePath, ref contenus))
            {
                _logService.WriteLog($"Erreur sur CreateXmlReturnFTP à l'appel de CreerXML (fichier {fileName})");
                return false;
            }
            if (contenus is null)
            {
                _logService.WriteLog($"Erreur sur CreateXmlReturnFTP : document XML sans élément racine pour {fileName}.");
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
}
