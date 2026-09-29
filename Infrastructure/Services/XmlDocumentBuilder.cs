using System.Xml;
using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Interfaces;

namespace EDIImportSOR.Infrastructure.Services;

public sealed class XmlDocumentBuilder : IXmlDocumentBuilder
{
    private readonly ILogService _logService;

    public XmlDocumentBuilder(ILogService logService)
    {
        _logService = logService;
    }

    public XmlDocument ResetDocument(XmlDocument document)
    {
        document.RemoveAll();
        var declaration = document.CreateXmlDeclaration("1.0", "utf-8", null);
        document.InsertBefore(declaration, document.DocumentElement);
        return document;
    }

    public XmlElement CreateRootElement(XmlDocument document, string rootElementName)
    {
        var root = document.CreateElement(rootElementName);
        document.AppendChild(root);
        return root;
    }

    public XmlElement CreateElement(XmlDocument document, string elementName, string? value = null)
    {
        var element = document.CreateElement(elementName);
        if (!string.IsNullOrEmpty(value))
        {
            element.InnerText = value;
        }
        return element;
    }

    public bool AppendOrPrependChild(XmlDocument document, XmlElement parentElement, XmlElement newElement, bool prependToDocumentRoot, string? value)
    {
        try
        {
            if (prependToDocumentRoot && document.DocumentElement != null)
            {
                document.DocumentElement.PrependChild(newElement);
            }
            else
            {
                if (!string.IsNullOrEmpty(value))
                {
                    newElement.InnerText = value;
                }

                parentElement.AppendChild(newElement);
            }

            return true;
        }
        catch (Exception exc)
        {
            _logService.WriteLog(exc);
            return false;
        }
    }
}
