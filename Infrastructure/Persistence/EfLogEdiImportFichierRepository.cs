using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Model.Contexts.EdiImport;

namespace EDIImportSOR.Infrastructure.Persistence;

public sealed class EfLogEdiImportFichierRepository : ILogEdiImportFichierRepository
{
    private readonly ImportEdiContext _context;

    public EfLogEdiImportFichierRepository(ImportEdiContext context)
    {
        _context = context;
    }

    public LogEdiImportFichier GetOrCreate(string nomFichier)
    {
        var local = _context.LogEdiImportFichiers.Local.FirstOrDefault(x => x.NomFichier == nomFichier);
        if (local != null)
            return local;

        var log = _context.LogEdiImportFichiers.SingleOrDefault(x => x.NomFichier == nomFichier);
        if (log != null)
            return log;

        log = new LogEdiImportFichier { NomFichier = nomFichier, DateCreation = DateTime.Now};
        _context.LogEdiImportFichiers.Add(log);
        return log;
    }
}