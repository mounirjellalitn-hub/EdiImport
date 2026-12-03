namespace EDIImportSOR.Core.Xml;

/// <summary>
/// Strongly typed replacement for the corresponding group of string
/// constants formerly declared in <c>Utils.Constants</c>.
/// </summary>
public enum RemboursementXmlTag
{
    [XmlTagName("NomStagiaire")]
    NomStagiaire,
    [XmlTagName("ReferenceContrat")]
    ReferenceContrat,
    [XmlTagName("ReferenceETT")]
    ReferenceETT,
    [XmlTagName("ReferenceFAFTT")]
    ReferenceFAF,
    [XmlTagName("ReferenceStagiaire")]
    ReferenceStagiaire,
    [XmlTagName("Motifs")]
    Motifs,
    [XmlTagName("DateDeb")]
    DateDeb,
    [XmlTagName("DateRemb")]
    DateRemb,
    [XmlTagName("DureeFormExt")]
    DureeFormExt,
    [XmlTagName("DureeFormEnt")]
    DureeFormEnt,
    [XmlTagName("DureeBilan")]
    DureeBilan,
    [XmlTagName("MontantRemb")]
    MontantRemb,
    [XmlTagName("MontantRembCPF")]
    MontantRembCPF,
    [XmlTagName("MontantRembFAF")]
    MontantRembFAF,
    [XmlTagName("CommentRemb")]
    CommentRemb,
    [XmlTagName("NumVirement")]
    NumVirement,
}
