using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Model.Contexts.EdiImport;
using Microsoft.EntityFrameworkCore;

namespace EDIImportSOR.Infrastructure.Persistence;

public sealed class EfCheminSftpExportRepository : ICheminSftpExportRepository
{
    private readonly ImportEdiContext _context;

    public EfCheminSftpExportRepository(ImportEdiContext context) => _context = context;

    public async Task<IReadOnlyList<CheminSftpExport>> GetAllAsync(CancellationToken cancellationToken)
        => await _context.CheminSftpExports
            .AsNoTracking()
            .OrderBy(chemin => chemin.Id)
            .ToListAsync(cancellationToken);

    public async Task<bool> UpdateAsync(CheminSftpExport chemin, CancellationToken cancellationToken)
    {
        var existing = await _context.CheminSftpExports
            .SingleOrDefaultAsync(element => element.Id == chemin.Id, cancellationToken);
        if (existing is null) return false;

        existing.Ett = chemin.Ett;
        existing.Siren = chemin.Siren;
        existing.GroupeFin = chemin.GroupeFin;
        existing.TypeFlux = chemin.TypeFlux;
        existing.CheminRepertoire = chemin.CheminRepertoire;
        existing.TypeFichier = chemin.TypeFichier;
        existing.IndActif = chemin.IndActif;
        existing.IdGroupe = chemin.IdGroupe;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
