using System.Xml;
using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Xml;
using EDIImportSOR.Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace EDIImportSOR.Infrastructure.Services;

/// <summary>
/// Builds the "return" (acknowledgement) XML document sent back after an
/// EDI dossier import.
/// </summary>
public sealed class XmlImportDocumentFactory : IXmlImportDocumentFactory
{
    private readonly ILogService _logService;
    private readonly XmlPathsOptions _paths;
    private readonly IFileArchiveService _fileArchiveService;
    private readonly IXmlDocumentBuilder _xmlDocumentBuilder;
    private string _generatedFilesDirectory = string.Empty;

    public XmlImportDocumentFactory(
        ILogService logService,
        IOptions<XmlPathsOptions> pathsOptions,
        IFileArchiveService fileArchiveService,
        IXmlDocumentBuilder xmlDocumentBuilder)
    {
        _logService = logService;
        _paths = pathsOptions.Value;
        _fileArchiveService = fileArchiveService;
        _xmlDocumentBuilder = xmlDocumentBuilder;
    }

    public bool CreateXmlReturn(
        XmlDocument document,
        ref XmlElement? contenus,
        string fileName,
        ref string generatedFilePath,
        string cheminRelatif,
        string? extensionFichierRetour,
        bool archiver)
    {
        try
        {
            var cheminInitial = Path.Combine(_paths.CheminFichiersXMLExport, cheminRelatif) + Path.DirectorySeparatorChar;

            if (!_fileArchiveService.CreateFinalDirectory(cheminInitial, out _generatedFilesDirectory, archiver))
            {
                _logService.WriteLog("Erreur sur CreateXmlReturn à l'appel de IFileArchiveService.CreateFinalDirectory");
                return false;
            }
            if (contenus is null)
            {
                _logService.WriteLog("Erreur sur CreateXmlReturn : document XML sans élément racine.");
                return false;
            }

            if (!CreerXML(document, fileName, ref generatedFilePath, ref contenus, extensionFichierRetour))
            {
                _logService.WriteLog($"Erreur sur CreateXmlReturn à l'appel de CreerXML (fichier {fileName})");
                return false;
            }

            return true;
        }
        catch (Exception exc)
        {
            _logService.WriteLog(exc);
            return false;
        }
    }

    public bool CreerXML(XmlDocument document, string titre, ref string generatedFilePath, ref XmlElement? contenus, string? extensionFichierRetour = null)
    {
        try
        {
            generatedFilePath = _generatedFilesDirectory + titre;

            if (extensionFichierRetour != null && generatedFilePath.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
            {
                generatedFilePath = generatedFilePath[..^4] + "." + extensionFichierRetour;
            }

            _xmlDocumentBuilder.ResetDocument(document);

            var transmission = _xmlDocumentBuilder.CreateRootElement(document, EnvelopeXmlTag.Transmission.ToTagName());
            var emetteur = _xmlDocumentBuilder.CreateElement(document, EnvelopeXmlTag.Emetteur.ToTagName());
            transmission.AppendChild(emetteur);

            contenus = transmission;
        }
        catch (Exception exc)
        {
            _logService.WriteLog(exc);
            return false;
        }

        return true;
    }

    public bool CreerElementXML(XmlDocument document, XmlElement parent, XmlElement element, bool isChild, string value) =>
        _xmlDocumentBuilder.AppendOrPrependChild(document, parent, element, isChild, value);

    public bool AlimenterXML(ref XmlDocument document, ref XmlElement parent, string refEtt, string refStagiaire, string? codeSor, string messageErreur, string typeDossier)
    {
        try
        {
            RemoveIfExistsBalise(parent, typeDossier, refEtt, refStagiaire, codeSor);
            var contenu = document.CreateElement(typeDossier);

            if (!CreerElementXML(document, parent, contenu, true, ""))
            {
                _logService.WriteLog("Erreur sur AlimenterXML à l'appel de CreerElementXML");
                return false;
            }

            if (!CreateBaliseContenus(document, contenu, refEtt, refStagiaire, codeSor, messageErreur, typeDossier))
            {
                _logService.WriteLog("Erreur sur AlimenterXML à l'appel de CreateBaliseContenus");
                return false;
            }

            parent.AppendChild(contenu);
        }
        catch (Exception exc)
        {
            _logService.WriteLog(exc);
            return false;
        }

        return true;
    }

    private bool CreateBaliseContenus(XmlDocument document, XmlElement parent, string refEtt, string refStagiaire, string? codeSor, string messageErreur, string typeDossier)
    {
        try
        {
            parent.RemoveAll();

            var refAtp = string.Empty;
            var isAtpDossier = typeDossier == FileTypeTag.DossierPro.ToTagName()
                || typeDossier == FileTypeTag.DossierCipi.ToTagName()
                || typeDossier == FileTypeTag.DossierCdpi.ToTagName();

            if (isAtpDossier)
            {
                refAtp = refEtt;
                refEtt = string.Empty;
            }

            if (!CreerElementXML(document, parent, document.CreateElement(DossierXmlTag.ReferenceEtt.ToTagName()), false, refEtt))
            {
                return false;
            }

            if (isAtpDossier)
            {
                if (!CreerElementXML(document, parent, document.CreateElement(AtpXmlTag.ReferenceContratAtp.ToTagName()), false, ""))
                {
                    return false;
                }

                if (!CreerElementXML(document, parent, document.CreateElement(AtpXmlTag.ReferenceAtp.ToTagName()), false, refAtp))
                {
                    return false;
                }
            }

            if (!CreerElementXML(document, parent, document.CreateElement(StagiaireXmlTag.RefStagiaire.ToTagName()), false, refStagiaire))
            {
                return false;
            }

            if (!CreerElementXML(document, parent, document.CreateElement(DossierXmlTag.ReferenceFaftt.ToTagName()), false, codeSor ?? ""))
            {
                return false;
            }

            if (!CreerElementXML(document, parent, document.CreateElement(DossierXmlTag.Anomalie.ToTagName()), false, messageErreur))
            {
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

    private static void RemoveIfExistsBalise(XmlElement parent, string typeDossier, string refEtt, string refStagiaire, string? codeSor)
    {
        var nodesToRemove = new List<XmlElement>();

        foreach (XmlNode child in parent.ChildNodes)
        {
            if (child.NodeType != XmlNodeType.Element || !string.Equals(child.Name, typeDossier, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var element = (XmlElement)child;
            var refEttNode = element.SelectSingleNode(DossierXmlTag.ReferenceEtt.ToTagName())?.InnerText ?? "";
            var refStagiaireNode = element.SelectSingleNode(StagiaireXmlTag.RefStagiaire.ToTagName())?.InnerText ?? "";
            var codeSorNode = element.SelectSingleNode(DossierXmlTag.ReferenceFaftt.ToTagName())?.InnerText ?? "";

            if (refEttNode == (refEtt ?? "") && refStagiaireNode == (refStagiaire ?? "") && codeSorNode == (codeSor ?? ""))
            {
                nodesToRemove.Add(element);
            }
        }

        foreach (var node in nodesToRemove)
        {
            parent.RemoveChild(node);
        }
    }
}
