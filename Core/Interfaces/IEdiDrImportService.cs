using System.Xml;

namespace EDIImportSOR.Core.Interfaces;

public interface IEdiDrImportService
{
    bool Process(XmlNode nodePec, string typeDossier, string sFileName, string sftpChemin);
}
