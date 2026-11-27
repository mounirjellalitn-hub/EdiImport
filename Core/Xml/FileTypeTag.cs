namespace EDIImportSOR.Core.Xml;

/// <summary>
/// Strongly typed replacement for the corresponding group of string
/// constants formerly declared in <c>Utils.Constants</c>.
/// </summary>
public enum FileTypeTag
{
    [XmlTagName("Etablissement")]
    Etablissement,
    [XmlTagName("DossierFspi")]
    DossierFspi,
    [XmlTagName("DossierFpe")]
    DossierFpe,
    [XmlTagName("DossierPlan")]
    DossierPlan,
    [XmlTagName("DossierFspiCdii")]
    DossierFspiCdii,
    [XmlTagName("AtpPro")]
    DossierPro,
    [XmlTagName("AtpCdpi")]
    DossierCdpi,
    [XmlTagName("AtpCipi")]
    DossierCipi,
    [XmlTagName("Objet")]
    Objet,
    [XmlTagName("Nombre")]
    Nombre,
    [XmlTagName("ObjetImport")]
    ObjetImport,
}
