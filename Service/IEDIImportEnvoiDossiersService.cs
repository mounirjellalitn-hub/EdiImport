
using EDIImportSOR.Model.Contexts.EdiImport;
using EDIImportSOR.Model.Enums;



namespace EDIImportSOR.Service
{
    public interface IEDIImportEnvoiDossiersService
    {
        public bool ImportEDIFichiersXML(NomEtapeEnum nomEtape);

        public bool ReadXmlEnregistrementFTP(NomEtapeEnum nomEtape, string sCheminFTP, string sFileName, string adherent, bool bErreur, string extentionFichierRetour, LogEdiImportFichier? lOG_EDI_IMPORT_FICHIER);
    }
}