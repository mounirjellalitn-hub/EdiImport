using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EDIImportSOR.Pages;

public sealed class IndexModel : PageModel
{
    private readonly IImportDashboardRepository _repository;

    public IndexModel(IImportDashboardRepository repository)
    {
        _repository = repository;
    }

    public int TotalFichiers { get; private set; }
    public int TotalDossiers { get; private set; }
    public IReadOnlyList<StatistiqueImport> FichiersParChemin { get; private set; } = [];
    public IReadOnlyList<StatistiqueImport> DossiersParTypeEtChemin { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        FichiersParChemin = await _repository.GetFichiersParCheminAsync(cancellationToken);
        DossiersParTypeEtChemin = await _repository.GetDossiersParTypeEtCheminAsync(cancellationToken);

        TotalFichiers = FichiersParChemin.Sum(statistique => statistique.Nombre);
        TotalDossiers = DossiersParTypeEtChemin.Sum(statistique => statistique.Nombre);
    }
}
