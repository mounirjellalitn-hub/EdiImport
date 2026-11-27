// DTO pour clarifier les données extraites
using System.Xml;

public record XmlData(
    string RefEtt,
    XmlNodeList? StagiaireNode,
    XmlNode? IndFacDir,
    XmlNode? RegimeTva,
    XmlNode? MtCpForm,
    DateOnly? DateDebut,
    DateOnly? DateFin,
    decimal? Duree);