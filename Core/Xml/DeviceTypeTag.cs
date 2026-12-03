namespace EDIImportSOR.Core.Xml;

/// <summary>
/// Strongly typed replacement for the corresponding group of string
/// constants formerly declared in <c>Utils.Constants</c>.
/// </summary>
public enum DeviceTypeTag
{
    [XmlTagName("FPE")]
    Fpe,
    [XmlTagName("FSPI")]
    Fspi,
    [XmlTagName("PLAN")]
    Plan,
    [XmlTagName("PRO")]
    Pro,
}
