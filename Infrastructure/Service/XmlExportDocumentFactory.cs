using System.Xml;
using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Xml;
using EDIImportSOR.Model.Contexts.EdiImport;

namespace EDIImportSOR.Infrastructure.Services;

/// <summary>
/// Builds the content tags of outbound (export) EDI dossier XML documents
/// (standard/PEC-FPE, PRO/ATP and rejection shapes).
/// </summary>
public sealed class XmlExportDocumentFactory : IXmlExportDocumentFactory
{
    private readonly ILogService _logService;
    private readonly IXmlDocumentBuilder _xmlDocumentBuilder;

    public XmlExportDocumentFactory(ILogService logService, IXmlDocumentBuilder xmlDocumentBuilder)
    {
        _logService = logService;
        _xmlDocumentBuilder = xmlDocumentBuilder;
    }

    public bool CreerXML(XmlDocument document, string titre, ref string generatedFilePath, ref XmlElement? contenus)
    {
        try
        {
            generatedFilePath += titre;
            _xmlDocumentBuilder.ResetDocument(document);
            contenus = _xmlDocumentBuilder.CreateRootElement(document, EnvelopeXmlTag.Transmission.ToTagName());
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

    public bool PopulateStandardExportXml(XmlDocument document, XmlElement parentElement, EdiDossierExport export, string message)
    {
        try
        {
            if (string.IsNullOrEmpty(export.TypeDossier))
            {
                _logService.WriteLog("Type de dossier manquant pour l'export XML.");
                return false;
            }

            var contentElement = document.CreateElement(export.TypeDossier);
            if (!CreerElementXML(document, parentElement, contentElement, true, string.Empty))
            {
                _logService.WriteLog($"Erreur sur PopulateStandardExportXml à l'appel de CreerElementXML (type {export.TypeDossier})");
                return false;
            }

            var elements = new Dictionary<string, string>
            {
                [RemboursementXmlTag.ReferenceStagiaire.ToTagName()] = export.ReferenceStagiaire ?? string.Empty,
                [RemboursementXmlTag.DateRemb.ToTagName()] = export.DateRemboursement?.ToString("dd/MM/yyyy") ?? string.Empty,
                [RemboursementXmlTag.MontantRemb.ToTagName()] = export.MontantRemb?.ToString() ?? string.Empty,
                [RemboursementXmlTag.CommentRemb.ToTagName()] = export.CommentRemb ?? string.Empty,
                [RemboursementXmlTag.NumVirement.ToTagName()] = export.NumVirement ?? string.Empty,
                [RemboursementXmlTag.NomStagiaire.ToTagName()] = export.NomStagiaire ?? string.Empty,
                [RemboursementXmlTag.ReferenceETT.ToTagName()] = export.RefDossierEtt ?? string.Empty,
                [RemboursementXmlTag.DateDeb.ToTagName()] = export.DateDeb?.ToString("dd/MM/yyyy") ?? string.Empty,
                [DossierXmlTag.DateFinSign.ToTagName()] = export.DateFin?.ToString("dd/MM/yyyy") ?? string.Empty,
                [DossierXmlTag.IntituleFormation.ToTagName()] = export.IntituleFormation ?? string.Empty,
                [DossierXmlTag.Anomalie.ToTagName()] = message,
            };

            if (!CreateElementsFromDictionary(document, contentElement, elements))
            {
                return false;
            }

            parentElement.AppendChild(contentElement);
            return true;
        }
        catch (Exception exc)
        {
            _logService.WriteLog(exc);
            return false;
        }
    }

    public bool PopulateProExportXml(XmlDocument document, XmlElement parentElement, EdiDossierExport export, string message)
    {
        try
        {
            var contentElement = document.CreateElement(FileTypeTag.DossierPro.ToTagName());
            if (!CreerElementXML(document, parentElement, contentElement, true, string.Empty))
            {
                _logService.WriteLog("Erreur sur PopulateProExportXml à l'appel de CreerElementXML");
                return false;
            }

            var elements = new Dictionary<string, string>
            {
                [AtpXmlTag.ReferenceAtp.ToTagName()] = export.ReferenceAtp ?? string.Empty,
                [RemboursementXmlTag.ReferenceStagiaire.ToTagName()] = export.ReferenceStagiaire ?? string.Empty,
                [RemboursementXmlTag.DateRemb.ToTagName()] = export.DateRemboursement?.ToString("dd/MM/yyyy") ?? string.Empty,
                [RemboursementXmlTag.MontantRemb.ToTagName()] = export.MontantRemb?.ToString() ?? string.Empty,
                [RemboursementXmlTag.CommentRemb.ToTagName()] = export.CommentRemb ?? string.Empty,
                [RemboursementXmlTag.NumVirement.ToTagName()] = export.NumVirement ?? string.Empty,
                [RemboursementXmlTag.NomStagiaire.ToTagName()] = export.NomStagiaire ?? string.Empty,
                [RemboursementXmlTag.ReferenceContrat.ToTagName()] = string.Empty,
                [RemboursementXmlTag.ReferenceETT.ToTagName()] = export.RefDossierEtt ?? string.Empty,
                [RemboursementXmlTag.DateDeb.ToTagName()] = export.DateDeb?.ToString("dd/MM/yyyy") ?? string.Empty,
                [DossierXmlTag.DateFinSign.ToTagName()] = export.DateFin?.ToString("dd/MM/yyyy") ?? string.Empty,
                [DossierXmlTag.IntituleFormation.ToTagName()] = export.IntituleFormation ?? string.Empty,
                [DossierXmlTag.Anomalie.ToTagName()] = message,
                [RemboursementXmlTag.DureeFormExt.ToTagName()] = export.Duree?.ToString() ?? string.Empty,
            };

            if (!CreateElementsFromDictionary(document, contentElement, elements))
            {
                return false;
            }

            parentElement.AppendChild(contentElement);
            return true;
        }
        catch (Exception exc)
        {
            _logService.WriteLog(exc);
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
            if (!CreerElementXML(document, parentElement, contentElement, true, string.Empty))
            {
                _logService.WriteLog($"Erreur sur PopulateRejectionExportXml à l'appel de CreerElementXML (type {dossierType})");
                return false;
            }

            var elements = new Dictionary<string, string>
            {
                [RemboursementXmlTag.ReferenceETT.ToTagName()] = ettReference,
                [RemboursementXmlTag.ReferenceStagiaire.ToTagName()] = stagiaireReference,
                [RemboursementXmlTag.ReferenceFAF.ToTagName()] = fafReference,
                [DossierXmlTag.Anomalie.ToTagName()] = motifs,
            };

            if (!CreateElementsFromDictionary(document, contentElement, elements))
            {
                return false;
            }

            parentElement.AppendChild(contentElement);
            return true;
        }
        catch (Exception exc)
        {
            _logService.WriteLog(exc);
            return false;
        }
    }

    private bool CreateElementsFromDictionary(XmlDocument document, XmlElement parentElement, Dictionary<string, string> elements)
    {
        parentElement.RemoveAll();

        foreach (var (tagName, value) in elements)
        {
            var element = document.CreateElement(tagName);
            if (!CreerElementXML(document, parentElement, element, false, value))
            {
                _logService.WriteLog($"Erreur sur CreateElementsFromDictionary à l'appel de CreerElementXML ({tagName})");
                return false;
            }
        }

        return true;
    }
}
