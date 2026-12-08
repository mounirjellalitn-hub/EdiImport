using System.Globalization;
using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EDIImportSOR.Pages;

public sealed class IndexModel : PageModel
{
    private static readonly string[] CouleursGraphique =
    [
        "#00a99d", "#f2a541", "#5375d1", "#e26d83",
        "#7b61a8", "#56a764", "#e07a36", "#4d9bb5"
    ];

    private readonly IImportDashboardRepository _repository;

    public IndexModel(IImportDashboardRepository repository) => _repository = repository;

    public int TotalFichiers { get; private set; }
    public int TotalDossiers { get; private set; }
    public IReadOnlyList<StatistiqueImport> FichiersParChemin { get; private set; } = [];
    public IReadOnlyList<StatistiqueFichierParChemin> FichiersParTypeEtChemin { get; private set; } = [];
    public IReadOnlyList<StatistiqueImport> DossiersParTypeEtChemin { get; private set; } = [];
    public IReadOnlyList<StatistiqueDossierParChemin> DossiersParChemin { get; private set; } = [];
    public RepartitionKpi RepartitionFichiers { get; private set; } = RepartitionKpi.Vide;
    public RepartitionKpi RepartitionDossiers { get; private set; } = RepartitionKpi.Vide;

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        FichiersParChemin = await _repository.GetFichiersParCheminAsync(cancellationToken);
        FichiersParTypeEtChemin = await _repository.GetFichiersParTypeEtCheminAsync(cancellationToken);
        DossiersParTypeEtChemin = await _repository.GetDossiersParTypeEtCheminAsync(cancellationToken);
        DossiersParChemin = await _repository.GetDossiersParCheminAsync(cancellationToken);

        TotalFichiers = FichiersParChemin.Sum(statistique => statistique.Nombre);
        TotalDossiers = DossiersParChemin.Sum(statistique => statistique.NombreAf + statistique.NombrePro);

        RepartitionFichiers = CreerRepartition(
            FichiersParChemin.Select(statistique => (statistique.Libelle, statistique.Nombre)));

        var dossiersParType = DossiersParTypeEtChemin
            .Select(statistique => new
            {
                Type = statistique.Libelle.Split('·', 2)[0].Trim(),
                statistique.Nombre
            })
            .GroupBy(statistique => statistique.Type)
            .Select(groupe => (groupe.Key, groupe.Sum(statistique => statistique.Nombre)));
        RepartitionDossiers = CreerRepartition(dossiersParType);
    }

    private static RepartitionKpi CreerRepartition(IEnumerable<(string Libelle, int Nombre)> donnees)
    {
        var elements = donnees.Where(element => element.Nombre > 0).ToArray();
        var total = elements.Sum(element => element.Nombre);
        if (total == 0) return RepartitionKpi.Vide;

        var segments = new List<SegmentKpi>(elements.Length);
        var arrets = new List<string>(elements.Length);
        var debut = 0d;
        for (var index = 0; index < elements.Length; index++)
        {
            var element = elements[index];
            var fin = debut + (double)element.Nombre / total * 100;
            var couleur = CouleursGraphique[index % CouleursGraphique.Length];
            var pourcentage = (double)element.Nombre / total * 100;
            segments.Add(new SegmentKpi(element.Libelle, element.Nombre, couleur, pourcentage));
            arrets.Add(string.Create(CultureInfo.InvariantCulture, $"{couleur} {debut:F2}% {fin:F2}%"));
            debut = fin;
        }

        return new RepartitionKpi($"conic-gradient({string.Join(", ", arrets)})", segments);
    }
}

public sealed record SegmentKpi(string Libelle, int Nombre, string Couleur, double Pourcentage);

public sealed record RepartitionKpi(string Gradient, IReadOnlyList<SegmentKpi> Segments)
{
    public static RepartitionKpi Vide { get; } = new(
        "conic-gradient(#dce7e5 0% 100%)", Array.Empty<SegmentKpi>());
}
