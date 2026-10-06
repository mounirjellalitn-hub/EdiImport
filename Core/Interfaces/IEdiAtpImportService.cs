using System.Xml;

namespace EDIImportSOR.Core.Interfaces;

public interface IEdiAtpImportService
{
    bool Process(XmlNode nodeATP, string typeDossier, string sftpChemin, ref string sirenEmetteur);
}
