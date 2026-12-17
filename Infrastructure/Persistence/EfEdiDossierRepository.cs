using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Models;
using EDIImportSOR.Model.Contexts.EdiImport;
using Microsoft.EntityFrameworkCore;

namespace EDIImportSOR.Infrastructure.Persistence;

public sealed class EfEdiDossierRepository : IEdiDossierRepository
{
    private readonly ImportEdiContext _context;

    public EfEdiDossierRepository(ImportEdiContext context)
    {
        _context = context;
    }

    public async Task<(IReadOnlyList<EdiDossierListeItem> Elements, int Total)> GetDossiersAsync(
        EdiDossierFiltre filtre,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filtre);
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        var requete = _context.EdiDossiers
            .AsNoTracking()
            .Where(dossier => dossier.TypeDossier != null
                && (dossier.TypeDossier.Contains("Dossier") || dossier.TypeDossier.Contains("Atp")));

        var ett = filtre.Ett?.Trim();
        if (!string.IsNullOrEmpty(ett))
        {
            requete = requete.Where(dossier =>
                dossier.IdImportFichierNavigation != null
                && dossier.IdImportFichierNavigation.IdCheminSftpNavigation != null
                && dossier.IdImportFichierNavigation.IdCheminSftpNavigation.Ett != null
                && dossier.IdImportFichierNavigation.IdCheminSftpNavigation.Ett.Contains(ett));
        }

        var codeDossierSor = filtre.CodeDossierSor?.Trim();
        if (!string.IsNullOrEmpty(codeDossierSor))
        {
            requete = requete.Where(dossier =>
                dossier.CodeDossierSor != null && dossier.CodeDossierSor.Contains(codeDossierSor));
        }

        var refEttDossier = filtre.RefEttDossier?.Trim();
        if (!string.IsNullOrEmpty(refEttDossier))
        {
            requete = requete.Where(dossier =>
                dossier.RefDossierEtt != null && dossier.RefDossierEtt.Contains(refEttDossier));
        }

        if (filtre.TypeDossier == "AF")
        {
            requete = requete.Where(dossier => dossier.TypeDossier!.Contains("Dossier"));
        }
        else if (filtre.TypeDossier == "PRO")
        {
            requete = requete.Where(dossier =>
                dossier.TypeDossier!.Contains("Atp") && !dossier.TypeDossier.Contains("Dossier"));
        }

        if (filtre.DateImportDebut.HasValue)
        {
            var dateDebut = filtre.DateImportDebut.Value.Date;
            requete = requete.Where(dossier =>
                dossier.DateCreation.HasValue && dossier.DateCreation.Value >= dateDebut);
        }

        if (filtre.DateImportFin.HasValue)
        {
            var dateFinExclusive = filtre.DateImportFin.Value.Date.AddDays(1);
            requete = requete.Where(dossier =>
                dossier.DateCreation.HasValue && dossier.DateCreation.Value < dateFinExclusive);
        }

        if (filtre.Rejete == true)
        {
            requete = requete.Where(dossier => dossier.Anomalie != null);
        }
        else if (filtre.Rejete == false)
        {
            requete = requete.Where(dossier => dossier.Anomalie == null);
        }

        var anomalie = filtre.Anomalie?.Trim();
        if (!string.IsNullOrEmpty(anomalie))
        {
            requete = requete.Where(dossier =>
                dossier.Anomalie != null && dossier.Anomalie.Contains(anomalie));
        }

        var nomFichier = filtre.NomFichier?.Trim();
        if (!string.IsNullOrEmpty(nomFichier))
        {
            requete = requete.Where(dossier =>
                dossier.IdImportFichierNavigation != null
                && dossier.IdImportFichierNavigation.NomFichier != null
                && dossier.IdImportFichierNavigation.NomFichier.Contains(nomFichier));
        }

        var total = await requete.CountAsync(cancellationToken);
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Min(page, totalPages);

        var elements = await requete
            .OrderByDescending(dossier => dossier.DateCreation)
            .ThenByDescending(dossier => dossier.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(dossier => new EdiDossierListeItem(
                dossier.IdImportFichierNavigation != null
                    && dossier.IdImportFichierNavigation.IdCheminSftpNavigation != null
                        ? dossier.IdImportFichierNavigation.IdCheminSftpNavigation.Ett
                        : null,
                dossier.CodeDossierSor,
                dossier.RefDossierEtt,
                dossier.TypeDossier!.Contains("Dossier") ? "AF" : "PRO",
                dossier.Anomalie,
                dossier.IdImportFichierNavigation != null
                    ? dossier.IdImportFichierNavigation.NomFichier
                    : null,
                dossier.DateCreation))
            .ToListAsync(cancellationToken);

        return (elements, total);
    }
}
