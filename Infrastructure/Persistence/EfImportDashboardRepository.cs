using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Models;
using EDIImportSOR.Model.Contexts.EdiImport;
using Microsoft.EntityFrameworkCore;

namespace EDIImportSOR.Infrastructure.Persistence;

public sealed class EfImportDashboardRepository : IImportDashboardRepository
{
    private readonly ImportEdiContext _context;

    public EfImportDashboardRepository(ImportEdiContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<StatistiqueImport>> GetFichiersParCheminAsync(
        CancellationToken cancellationToken)
    {
        return await (
            from fichier in _context.LogEdiImportFichiers.AsNoTracking()
            where fichier.IdCheminSftp.HasValue
            join chemin in _context.CheminSftps.AsNoTracking()
                on fichier.IdCheminSftp equals (int?)chemin.Id
            group fichier by new { chemin.Ett, chemin.CheminRepertoire } into groupe
            orderby groupe.Key.CheminRepertoire
            select new StatistiqueImport(
                $"{groupe.Key.Ett ?? "Émetteur inconnu"} — {groupe.Key.CheminRepertoire ?? "Chemin non renseigné"}",
                groupe.Count())
        ).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<StatistiqueFichierParChemin>> GetFichiersParTypeEtCheminAsync(
        CancellationToken cancellationToken)
    {
        var statistiquesParType = await (
            from dossier in _context.EdiDossiers.AsNoTracking()
            where dossier.IdImportFichier.HasValue
                && dossier.TypeDossier != null
                && (dossier.TypeDossier.Contains("Dossier") || dossier.TypeDossier.Contains("Atp"))
            join fichier in _context.LogEdiImportFichiers.AsNoTracking()
                on dossier.IdImportFichier equals (int?)fichier.Id
            where fichier.IdCheminSftp.HasValue
            join chemin in _context.CheminSftps.AsNoTracking()
                on fichier.IdCheminSftp equals (int?)chemin.Id
            group dossier by new
            {
                TypeGlobal = dossier.TypeDossier!.Contains("Dossier") ? "AF" : "PRO",
                chemin.Ett,
                chemin.CheminRepertoire
            } into groupe
            orderby groupe.Key.CheminRepertoire
            select new
            {
                groupe.Key.TypeGlobal,
                groupe.Key.Ett,
                groupe.Key.CheminRepertoire,
                Nombre = groupe.Count()
            }
        ).ToListAsync(cancellationToken);

        return statistiquesParType
            .GroupBy(statistique => new { statistique.Ett, statistique.CheminRepertoire })
            .Select(groupe => new StatistiqueFichierParChemin(
                $"{groupe.Key.Ett ?? "Émetteur inconnu"} — {groupe.Key.CheminRepertoire ?? "Chemin non renseigné"}",
                groupe.Where(statistique => statistique.TypeGlobal == "AF").Sum(statistique => statistique.Nombre),
                groupe.Where(statistique => statistique.TypeGlobal == "PRO").Sum(statistique => statistique.Nombre)))
            .OrderBy(statistique => statistique.Libelle)
            .ToList();
    }

    public async Task<IReadOnlyList<StatistiqueImport>> GetDossiersParTypeEtCheminAsync(
        CancellationToken cancellationToken)
    {
        return await (
            from dossier in _context.EdiDossiers.AsNoTracking()
            where dossier.IdImportFichier.HasValue
                && dossier.TypeDossier != null
                && dossier.Anomalie == null
                && (dossier.TypeDossier.Contains("Dossier") || dossier.TypeDossier.Contains("Atp"))
            join fichier in _context.LogEdiImportFichiers.AsNoTracking()
                on dossier.IdImportFichier equals (int?)fichier.Id
            where fichier.IdCheminSftp.HasValue
            join chemin in _context.CheminSftps.AsNoTracking()
                on fichier.IdCheminSftp equals (int?)chemin.Id
            group dossier by new
            {
                TypeGlobal = dossier.TypeDossier!.Contains("Dossier") ? "AF" : "PRO",
                chemin.Ett,
                chemin.CheminRepertoire
            } into groupe
            orderby groupe.Key.TypeGlobal, groupe.Key.CheminRepertoire
            select new StatistiqueImport(
                $"{groupe.Key.TypeGlobal} · {groupe.Key.Ett ?? "Émetteur inconnu"} — {groupe.Key.CheminRepertoire ?? "Chemin non renseigné"}",
                groupe.Count())
        ).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<StatistiqueDossierParChemin>> GetDossiersParCheminAsync(
        CancellationToken cancellationToken)
    {
        var statistiques = await (
            from dossier in _context.EdiDossiers.AsNoTracking()
            where dossier.IdImportFichier.HasValue
                && dossier.TypeDossier != null
                && (dossier.TypeDossier.Contains("Dossier") || dossier.TypeDossier.Contains("Atp"))
            join fichier in _context.LogEdiImportFichiers.AsNoTracking()
                on dossier.IdImportFichier equals (int?)fichier.Id
            where fichier.IdCheminSftp.HasValue
            join chemin in _context.CheminSftps.AsNoTracking()
                on fichier.IdCheminSftp equals (int?)chemin.Id
            group dossier by new { chemin.Ett, chemin.CheminRepertoire } into groupe
            select new
            {
                groupe.Key.Ett,
                groupe.Key.CheminRepertoire,
                NombreAf = groupe.Count(dossier =>
                    dossier.Anomalie == null && dossier.TypeDossier!.Contains("Dossier")),
                NombrePro = groupe.Count(dossier =>
                    dossier.Anomalie == null && dossier.TypeDossier!.Contains("Atp")),
                NombreRejets = groupe.Count(dossier => dossier.Anomalie != null)
            }
        ).OrderBy(statistique => statistique.Ett)
        .ThenBy(statistique => statistique.CheminRepertoire)
        .ToListAsync(cancellationToken);

        return statistiques.Select(statistique => new StatistiqueDossierParChemin(
            $"{statistique.Ett ?? "Émetteur inconnu"} — {statistique.CheminRepertoire ?? "Chemin non renseigné"}",
            statistique.NombreAf,
            statistique.NombrePro,
            statistique.NombreRejets))
        .ToList();
    }

    public async Task<(IReadOnlyList<FichierEnAttente> Elements, int Total)> GetFichiersEnAttenteAsync(
        string? ett,
        string? typeDossier,
        string? nomFichier,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        var requete = _context.EdiSuiviFichiers
            .AsNoTracking()
            .Where(fichier => !fichier.IndFichierImporte);

        var ettFiltre = ett?.Trim();
        if (!string.IsNullOrEmpty(ettFiltre))
        {
            requete = requete.Where(fichier =>
                fichier.IdImportFichierNavigation.IdCheminSftpNavigation != null
                && fichier.IdImportFichierNavigation.IdCheminSftpNavigation.Ett != null
                && fichier.IdImportFichierNavigation.IdCheminSftpNavigation.Ett.Contains(ettFiltre));
        }

        if (typeDossier == "AF")
        {
            requete = requete.Where(fichier => fichier.NombreDossiersAf > 0);
        }
        else if (typeDossier == "PRO")
        {
            requete = requete.Where(fichier => fichier.NombreDossiersPro > 0);
        }

        var nomFichierFiltre = nomFichier?.Trim();
        if (!string.IsNullOrEmpty(nomFichierFiltre))
        {
            requete = requete.Where(fichier =>
                fichier.IdImportFichierNavigation.NomFichier != null
                && fichier.IdImportFichierNavigation.NomFichier.Contains(nomFichierFiltre));
        }

        var total = await requete.CountAsync(cancellationToken);

        var elements = await requete
            .OrderByDescending(fichier => fichier.DateModificationFichier)
            .ThenByDescending(fichier => fichier.DateAnalyse)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(fichier => new FichierEnAttente(
                fichier.IdImportFichierNavigation.IdCheminSftpNavigation != null
                    ? fichier.IdImportFichierNavigation.IdCheminSftpNavigation.Ett
                    : null,
                fichier.IdImportFichierNavigation.NomFichier,
                fichier.NombreDossiersAf,
                fichier.NombreDossiersPro,
                fichier.TailleFichier,
                fichier.DateModificationFichier,
                fichier.IndErreurLecture))
            .ToListAsync(cancellationToken);

        return (elements, total);
    }
}
