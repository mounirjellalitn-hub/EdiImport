using EDIImportSOR.Model.Contexts.EdiImport;

namespace EDIImportSOR.Core.Interfaces;

public interface ILogEdiImportFichierRepository
{
    /// <summary>
    /// Returns the existing log or tracks a new one without saving changes.
    /// </summary>
    LogEdiImportFichier GetOrCreate(string nomFichier);

    /// <summary>
    /// Returns the existing log or tracks a new one, associating it with the SFTP path being processed.
    /// </summary>
    LogEdiImportFichier GetOrCreate(string nomFichier, int idCheminSftp);
}
