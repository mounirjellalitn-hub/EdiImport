namespace EDIImportSOR.Core.Xml;

/// <summary>
/// Strongly typed replacement for the corresponding group of string
/// constants formerly declared in <c>Utils.Constants</c>.
/// </summary>
public enum ContactXmlTag
{
    [XmlTagName("NomContact")]
    NomC,
    [XmlTagName("PrenomContact")]
    PrenomC,
    [XmlTagName("MailContact")]
    Mail,
    [XmlTagName("CiviliteContact")]
    CiviliteC,
}
