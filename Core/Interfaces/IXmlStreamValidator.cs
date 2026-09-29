using System.Xml;

namespace EDIImportSOR.Core.Interfaces;

/// <summary>
/// Streams an XML document (from a file, or from any other text source such
/// as a remote SFTP file) through an <see cref="XmlReader"/>, optionally
/// validating it against an XSD schema, and invokes a callback for every
/// element encountered so that callers can apply their own business rules
/// (e.g. checking for unknown/expected tag names).
/// </summary>
public interface IXmlStreamValidator
{
    /// <summary>
    /// Reads through <paramref name="xmlReader"/>, validating against
    /// <paramref name="schemaPath"/> when provided, invoking
    /// <paramref name="onElement"/> for every element node encountered.
    /// <paramref name="onElement"/> returns <c>false</c> to stop reading
    /// immediately (e.g. once the caller already knows the document is
    /// invalid and does not need to inspect the rest of the stream).
    /// No <see cref="System.Xml.Schema.ValidationEventHandler"/> is
    /// registered, so (matching the original implementation) schema
    /// validation errors make the underlying <see cref="XmlReader"/> throw;
    /// callers are expected to catch that exception themselves.
    /// Returns <c>true</c> if the whole stream was read through to the end,
    /// or <c>false</c> if <paramref name="onElement"/> requested an early
    /// stop by returning <c>false</c>.
    /// </summary>
    bool Validate(TextReader xmlReader, string? schemaPath, Func<XmlReader, bool>? onElement = null);
}
