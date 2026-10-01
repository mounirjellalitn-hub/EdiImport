using System.Xml;
using System.Xml.Schema;
using EDIImportSOR.Core.Interfaces;

namespace EDIImportSOR.Infrastructure.Services;

public sealed class XmlStreamValidator : IXmlStreamValidator
{
    public bool Validate(TextReader xmlReader, string? schemaPath, Func<XmlReader, bool>? onElement = null)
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
