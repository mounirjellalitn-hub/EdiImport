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

    public async Task<IReadOnlyList<StatistiqueImport>> GetDossiersParTypeEtCheminAsync(
        CancellationToken cancellationToken)
    {
        return await (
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
            orderby groupe.Key.TypeGlobal, groupe.Key.CheminRepertoire
            select new StatistiqueImport(
                $"{groupe.Key.TypeGlobal} · {groupe.Key.Ett ?? "Émetteur inconnu"} — {groupe.Key.CheminRepertoire ?? "Chemin non renseigné"}",
                groupe.Count())
        ).ToListAsync(cancellationToken);
    }
}
