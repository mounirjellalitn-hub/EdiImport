namespace EDIImportSOR.Core.Xml;

/// <summary>
/// Strongly typed replacement for the corresponding group of string
/// constants formerly declared in <c>Utils.Constants</c>.
/// </summary>
public enum AdresseXmlTag
{
    [XmlTagName("CplAdr")]
    CplAdr1,
    [XmlTagName("CplAdr2")]
    CplAdr2,
    [XmlTagName("NumVoie")]
    NumVoie,
    [XmlTagName("BisTer")]
    BisTer,
    [XmlTagName("TypVoie")]
    TypVoie,
    [XmlTagName("NomVoie")]
    NomVoie,
    [XmlTagName("CP")]
    CP,
    [XmlTagName("Ville")]
    Ville,
    [XmlTagName("Pays")]
    Pays,
    [XmlTagName("MentionParticuliere")]
    MentionPart,
    [XmlTagName("Localisation")]
    Localisation,
    [XmlTagName("Commentaires")]
    CommentaireA,
}
