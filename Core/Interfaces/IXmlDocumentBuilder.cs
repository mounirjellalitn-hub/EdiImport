using System.Xml;

namespace EDIImportSOR.Core.Interfaces;

/// <summary>
/// Generic, reusable building blocks for constructing the XML documents used
/// by both the import and export flows. Document-specific node layout
/// (which tags exist, in which order, with which values) stays in the
/// calling application service; this builder only knows about the mechanics
/// of the XmlDocument/XmlElement API.
/// </summary>
public interface IXmlDocumentBuilder
{
    /// <summary>
    /// Clears the document and inserts a standard UTF-8 XML declaration.
    /// </summary>
    XmlDocument ResetDocument(XmlDocument document);

    /// <summary>
    /// Creates the given element and appends it as the document's root
    /// element.
    /// </summary>
    XmlElement CreateRootElement(XmlDocument document, string rootElementName);

    /// <summary>
    /// Creates a new, detached element, optionally setting its inner text.
    /// </summary>
    XmlElement CreateElement(XmlDocument document, string elementName, string? value = null);

    /// <summary>
    /// Either prepends <paramref name="newElement"/> to the document's root
    /// element (when <paramref name="prependToDocumentRoot"/> is true), or
    /// sets its value and appends it to <paramref name="parentElement"/>.
    /// </summary>
    bool AppendOrPrependChild(XmlDocument document, XmlElement parentElement, XmlElement newElement, bool prependToDocumentRoot, string? value);
}
