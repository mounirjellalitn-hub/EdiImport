using EDIImportSOR.Model.Contexts.EdiImport;

namespace EDIImportSOR.Core.Interfaces;

public interface IEdiRecupUidService
{
    bool RecuperationResultatsEnvoiDossier(EdiDossier ediDossier, out string anomalie);

    bool RecuperationResultatsEnvoiDR(bool indSendIfAnomaly);
}
