using EDIImportSOR.Core.Models;

namespace EDIImportSOR.Core.Interfaces;

public interface IEdiDossierExportRepository
{
    Task<(IReadOnlyList<EdiDossierExportListeItem> Elements, int Total)> GetDossiersExportAsync(
        EdiDossierExportFiltre filtre,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
}
