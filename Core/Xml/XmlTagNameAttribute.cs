namespace EDIImportSOR.Core.Xml;

/// <summary>
/// Associates an enum member with the literal XML tag name (or log file
/// prefix / log category label) it represents, replacing the flat string
/// constants that used to live in <c>Utils.Constants</c>.
/// </summary>
[AttributeUsage(AttributeTargets.Field)]
public sealed class XmlTagNameAttribute : Attribute
{
    public XmlTagNameAttribute(string tagName)
    {
        TagName = tagName;
    }

    public string TagName { get; }
}
