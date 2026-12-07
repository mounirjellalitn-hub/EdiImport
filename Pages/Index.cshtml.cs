using EDIImportSOR.Model.Contexts.EdiImport;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EDIImportSOR.Pages;

public sealed class IndexModel : PageModel
{
    private readonly ImportEdiContext _context;

    public IndexModel(ImportEdiContext context)
    {
        _context = context;
    }

    public int TotalFichiers { get; private set; }
    public int TotalDossiers { get; private set; }
    public IReadOnlyList<StatistiqueImport> FichiersParChemin { get; private set; } = [];
    public IReadOnlyList<StatistiqueImport> DossiersParTypeEtChemin { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        FichiersParChemin = await (
            from fichier in _context.LogEdiImportFichiers.AsNoTracking()
            where fichier.IdCheminSftp.HasValue
            join chemin in _context.CheminSftps.AsNoTracking()
                on fichier.IdCheminSftp.Value equals chemin.Id
            group fichier by new { chemin.Ett, chemin.CheminRepertoire } into groupe
            orderby groupe.Key.CheminRepertoire
            select new StatistiqueImport(
                $"{groupe.Key.Ett ?? "Émetteur inconnu"} — {groupe.Key.CheminRepertoire ?? "Chemin non renseigné"}",
                groupe.Count())
        ).ToListAsync(cancellationToken);

        DossiersParTypeEtChemin = await (
            from dossier in _context.EdiDossiers.AsNoTracking()
            where dossier.IdImportFichier.HasValue
            join fichier in _context.LogEdiImportFichiers.AsNoTracking()
                on dossier.IdImportFichier.Value equals fichier.Id
            where fichier.IdCheminSftp.HasValue
            join chemin in _context.CheminSftps.AsNoTracking()
                on fichier.IdCheminSftp.Value equals chemin.Id
            group dossier by new { dossier.TypeDossier, chemin.Ett, chemin.CheminRepertoire } into groupe
            orderby groupe.Key.TypeDossier, groupe.Key.CheminRepertoire
            select new StatistiqueImport(
                $"{groupe.Key.TypeDossier ?? "Type non renseigné"} · {groupe.Key.Ett ?? "Émetteur inconnu"} — {groupe.Key.CheminRepertoire ?? "Chemin non renseigné"}",
                groupe.Count())
        ).ToListAsync(cancellationToken);

        TotalFichiers = FichiersParChemin.Sum(statistique => statistique.Nombre);
        TotalDossiers = DossiersParTypeEtChemin.Sum(statistique => statistique.Nombre);
    }
}

public sealed record StatistiqueImport(string Libelle, int Nombre);
