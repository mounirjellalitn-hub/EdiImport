namespace EDIImportSOR.Core.Xml;

/// <summary>
/// Strongly typed replacement for the corresponding group of string
/// constants formerly declared in <c>Utils.Constants</c>.
/// </summary>
public enum PrestataireXmlTag
{
    [XmlTagName("Siret")]
    Siret,
    [XmlTagName("SiretPrestataire")]
    SiretP,
    [XmlTagName("LibLong")]
    LibLong,
    [XmlTagName("NomCommercial")]
    NomCommercial,
    [XmlTagName("NumeroActivite")]
    NumeroActivite,
    [XmlTagName("Commentaires")]
    CommentaireP,
    [XmlTagName("Adresse")]
    AdresseP,
    [XmlTagName("AdresseLieuFormation")]
    AdresseLieuFormation,
}
