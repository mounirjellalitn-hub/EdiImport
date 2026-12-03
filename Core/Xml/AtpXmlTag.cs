namespace EDIImportSOR.Core.Xml;

/// <summary>
/// Strongly typed replacement for the corresponding group of string
/// constants formerly declared in <c>Utils.Constants</c>.
/// </summary>
public enum AtpXmlTag
{
    [XmlTagName("ReferenceAtp")]
    ReferenceAtp,
    [XmlTagName("Commentaires")]
    CommentairesAtp,
    [XmlTagName("AtpContrat")]
    AtpContrat,
    [XmlTagName("ReferenceStagiaire")]
    ReferenceStagiaireAtp,
    [XmlTagName("ReferenceContrat")]
    ReferenceContratAtp,
    [XmlTagName("ReferenceETT")]
    ReferenceEttAtp,
    [XmlTagName("ReferenceFAFTT")]
    ReferenceFafttAtp,
    [XmlTagName("NomStagiaire")]
    NomStagiaireAtp,
    [XmlTagName("PrenomStagiaire")]
    PrenomStagiaireAtp,
    [XmlTagName("DateNaissance")]
    DateNaissAtp,
    [XmlTagName("DetailAtpPro")]
    DetailAtpPro,
    [XmlTagName("DetailCoutsReels")]
    DetailCoutsReels,
    [XmlTagName("DatDeb")]
    DateDebutDetAtp,
    [XmlTagName("DatFin")]
    DateFinDetAtp,
    [XmlTagName("DureeFormExt")]
    DureeFormExtDetAtp,
    [XmlTagName("DureeFormEnt")]
    DureeFormEntDetAtp,
    [XmlTagName("DureeBilan")]
    DureeBilanDetAtp,
    [XmlTagName("DureeSfi")]
    DureeSfiDetAtp,
    [XmlTagName("DureeAccExt")]
    DureeAccExtDetAtp,
    [XmlTagName("DureeAccInt")]
    DureeAccIntDetAtp,
    [XmlTagName("DureeEvalExt")]
    DureeEvalExtDetAtp,
    [XmlTagName("DureeEvalInt")]
    DureeEvalIntDetAtp,
    [XmlTagName("PrestataireAtp")]
    PrestataireAtp,
    [XmlTagName("SiretPrestataire")]
    SiretPrestataireAtp,
    [XmlTagName("LibLong")]
    LibLongPrestataireAtp,
    [XmlTagName("NumeroActivite")]
    NumeroActivitePrestataireAtp,
    [XmlTagName("Commentaires")]
    CommentairesPrestataireAtp,
}
