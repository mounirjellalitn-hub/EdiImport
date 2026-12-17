using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Models;
using EDIImportSOR.Model.Contexts.EdiImport;
using Microsoft.EntityFrameworkCore;

namespace EDIImportSOR.Infrastructure.Persistence;

public sealed class EfEdiDossierExportRepository : IEdiDossierExportRepository
{
    private readonly ImportEdiContext _context;

    public EfEdiDossierExportRepository(ImportEdiContext context)
    {
        _context = context;
    }

    public async Task<(IReadOnlyList<EdiDossierExportListeItem> Elements, int Total)> GetDossiersExportAsync(
        EdiDossierExportFiltre filtre,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filtre);
        page = Math.Max(1, page);
        pageSize = Math.Max(1, pageSize);

        var requete = _context.EdiDossierExports.AsNoTracking();

        var codeDossierSor = filtre.CodeDossierSor?.Trim();
        if (!string.IsNullOrEmpty(codeDossierSor))
        {
            requete = requete.Where(dossier =>
                dossier.CodeDossierSor != null && dossier.CodeDossierSor.Contains(codeDossierSor));
        }

        var refDossierEtt = filtre.RefDossierEtt?.Trim();
        if (!string.IsNullOrEmpty(refDossierEtt))
        {
            requete = requete.Where(dossier =>
                dossier.RefDossierEtt != null && dossier.RefDossierEtt.Contains(refDossierEtt));
        }

        var nomFichier = filtre.NomFichier?.Trim();
        if (!string.IsNullOrEmpty(nomFichier))
        {
            requete = requete.Where(dossier =>
                dossier.NomFichier != null && dossier.NomFichier.Contains(nomFichier));
        }

        if (filtre.DateRemboursementDebut.HasValue)
        {
            var debut = filtre.DateRemboursementDebut.Value.Date;
            requete = requete.Where(dossier =>
                dossier.DateRemboursement.HasValue && dossier.DateRemboursement.Value >= debut);
        }

        if (filtre.DateRemboursementFin.HasValue)
        {
            var finExclusive = filtre.DateRemboursementFin.Value.Date.AddDays(1);
            requete = requete.Where(dossier =>
                dossier.DateRemboursement.HasValue && dossier.DateRemboursement.Value < finExclusive);
        }

        var numVirement = filtre.NumVirement?.Trim();
        if (!string.IsNullOrEmpty(numVirement))
        {
            requete = requete.Where(dossier =>
                dossier.NumVirement != null && dossier.NumVirement.Contains(numVirement));
        }

        if (filtre.TypeDossier == "AF")
        {
            requete = requete.Where(dossier =>
                dossier.TypeDossier != null && dossier.TypeDossier.Contains("Dossier"));
        }
        else if (filtre.TypeDossier == "PRO")
        {
            requete = requete.Where(dossier =>
                dossier.TypeDossier != null && dossier.TypeDossier.Contains("Atp"));
        }

        var siren = filtre.Siren?.Trim();
        if (!string.IsNullOrEmpty(siren))
        {
            requete = requete.Where(dossier =>
                dossier.Siren != null && dossier.Siren.Contains(siren));
        }

        var total = await requete.CountAsync(cancellationToken);
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Min(page, totalPages);

        var elements = await requete
            .OrderByDescending(dossier => dossier.DateRemboursement)
            .ThenByDescending(dossier => dossier.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(dossier => new EdiDossierExportListeItem(
                dossier.CodeDossierSor,
                dossier.RefDossierEtt,
                dossier.NomFichier,
                dossier.DateRemboursement,
                dossier.NumVirement,
                dossier.TypeDossier == null
                    ? null
                    : dossier.TypeDossier.Contains("Atp") ? "PRO" : "AF",
                dossier.Siren))
            .ToListAsync(cancellationToken);

        return (elements, total);
    }
}
