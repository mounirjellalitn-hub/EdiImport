using EDIImportSOR.Core.Models;

namespace EDIImportSOR.Core.Interfaces;

public interface IEdiDossierRepository
{
    Task<(IReadOnlyList<EdiDossierListeItem> Elements, int Total)> GetDossiersAsync(
        EdiDossierFiltre filtre,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
}
