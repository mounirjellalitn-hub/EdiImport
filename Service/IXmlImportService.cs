
using Renci.SshNet;
using System.Xml;

namespace EDIImportSOR.Services
{
    public interface IXmlImportService
    {
        bool CreateXmlReturn(XmlDocument XdocOutput, ref XmlElement Contenus, string sFileName, ref string msFichierGenere,
                                       string ChemRep, string extentionFichierRetour, bool archiver);
        bool CreerElementXML(XmlDocument XmlDoc, XmlElement ElemParent, XmlElement NomElement, bool Enfant, string sValues);
        bool AlimenterXML(ref XmlDocument xmlDoc, ref XmlElement elemParent, string sRefEtt,
            string sRefStagiaire, string? codeSOR, string sMessageErr, string sTypDossier);

        bool ValidateXmlFTP(SftpClient sftpClient, string filePath, string sFileName, string sType);

        bool ArchiverFichierCourant(string sFileFullName);       
    }
}