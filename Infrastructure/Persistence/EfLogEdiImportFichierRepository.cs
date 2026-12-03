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
        var normalizedFilePath = NormalizePath(nomFichier);
        var matchingPath = _context.CheminSftps
            .AsEnumerable()
            .Where(x => !string.IsNullOrWhiteSpace(x.CheminRepertoire))
            .Select(x => new { Chemin = x, Repertoire = NormalizePath(x.CheminRepertoire!) })
            .Where(x => normalizedFilePath.StartsWith(x.Repertoire.TrimEnd('/') + "/", StringComparison.OrdinalIgnoreCase)
                || string.Equals(normalizedFilePath, x.Repertoire, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(x => x.Repertoire.Length)
            .FirstOrDefault();

        if (matchingPath == null)
        {
            throw new InvalidOperationException($"Aucun chemin SFTP configuré ne correspond au fichier '{nomFichier}'.");
        }

        return GetOrCreate(nomFichier, matchingPath.Chemin.Id);
    }

    public LogEdiImportFichier GetOrCreate(string nomFichier, int idCheminSftp)
    {
        var local = _context.LogEdiImportFichiers.Local.FirstOrDefault(x => x.NomFichier == nomFichier);
        if (local != null)
        {
            local.IdCheminSftp = idCheminSftp;
            return local;
        }

        var log = _context.LogEdiImportFichiers.SingleOrDefault(x => x.NomFichier == nomFichier);
        if (log != null)
        {
            log.IdCheminSftp = idCheminSftp;
            return log;
        }

        log = new LogEdiImportFichier
        {
            NomFichier = nomFichier,
            DateCreation = DateTime.Now,
            IdCheminSftp = idCheminSftp
        };
        _context.LogEdiImportFichiers.Add(log);
        return log;
    }

    private static string NormalizePath(string path) => path.Replace('\\', '/').TrimEnd('/');
}
