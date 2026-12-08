using EDIImportSOR.Core.Models;

namespace EDIImportSOR.Core.Interfaces;

public interface IImportDashboardRepository
{
    Task<IReadOnlyList<StatistiqueImport>> GetFichiersParCheminAsync(
        CancellationToken cancellationToken);

    Task<IReadOnlyList<StatistiqueFichierParChemin>> GetFichiersParTypeEtCheminAsync(
        CancellationToken cancellationToken);

    Task<IReadOnlyList<StatistiqueImport>> GetDossiersParTypeEtCheminAsync(
        CancellationToken cancellationToken);

    Task<IReadOnlyList<StatistiqueDossierParChemin>> GetDossiersParCheminAsync(
        CancellationToken cancellationToken);
}
