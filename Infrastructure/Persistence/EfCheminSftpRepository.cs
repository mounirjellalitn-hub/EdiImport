using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Model.Contexts.EdiImport;
using Microsoft.EntityFrameworkCore;

namespace EDIImportSOR.Infrastructure.Persistence;

public sealed class EfCheminSftpRepository : ICheminSftpRepository
{
    private readonly ImportEdiContext _context;

    public EfCheminSftpRepository(ImportEdiContext context) => _context = context;

    public async Task<IReadOnlyList<CheminSftp>> GetAllAsync(CancellationToken cancellationToken)
        => await _context.CheminSftps
            .AsNoTracking()
            .OrderBy(chemin => chemin.Id)
            .ToListAsync(cancellationToken);

    public async Task<bool> UpdateAsync(CheminSftp chemin, CancellationToken cancellationToken)
    {
        var existing = await _context.CheminSftps
            .SingleOrDefaultAsync(element => element.Id == chemin.Id, cancellationToken);
        if (existing is null) return false;

        existing.Ett = chemin.Ett;
        existing.Emetteur = chemin.Emetteur;
        existing.CheminRepertoire = chemin.CheminRepertoire;
        existing.TypeFichier = chemin.TypeFichier;
        existing.CheminRetour = chemin.CheminRetour;
        existing.IndActif = chemin.IndActif;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
