namespace EDIImportSOR.Core.Xml;

/// <summary>
/// Strongly typed replacement for the corresponding group of string
/// constants formerly declared in <c>Utils.Constants</c>.
/// </summary>
public enum AdherentXmlTag
{
    [XmlTagName("SiretEtt")]
    SiretA,
    [XmlTagName("Adresse")]
    AdresseA,
    [XmlTagName("DrDo")]
    DrDo,
}
