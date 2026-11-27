namespace EDIImportSOR.Core.Xml;

/// <summary>
/// Strongly typed replacement for the corresponding group of string
/// constants formerly declared in <c>Utils.Constants</c>.
/// </summary>
public enum EtablissementXmlTag
{
    [XmlTagName("Siret")]
    EtablissementSiret,
    [XmlTagName("Telephone")]
    EtablissementTelephone,
    [XmlTagName("Mail")]
    EtablissementMail,
    [XmlTagName("DrDo")]
    EtablissementDrDo,
    [XmlTagName("Intitule")]
    EtablissementIntitule,
    [XmlTagName("Adresse")]
    EtablissementAdresse,
}
