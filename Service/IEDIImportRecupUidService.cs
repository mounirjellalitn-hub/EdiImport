
using EDIImportSOR.Model.Contexts.EdiImport;


namespace EDIImportSOR.Service
{
    public interface IEDIImportRecupUidService
    {
        public bool RecuperationResultatsEnvoiDossier(EdiDossier ediDossier, out string anomalie);
        public bool RecuperationResultatsEnvoiDR(bool indSendIfAnomaly);
    }
}