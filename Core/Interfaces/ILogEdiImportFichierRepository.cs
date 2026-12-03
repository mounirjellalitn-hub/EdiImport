using EDIImportSOR.Model.Contexts.EdiImport;

namespace EDIImportSOR.Core.Interfaces;

public interface ILogEdiImportFichierRepository
{
    /// <summary>
    /// Returns the existing log or tracks a new one without saving changes.
    /// </summary>
    LogEdiImportFichier GetOrCreate(string nomFichier, int idCheminSftp);
}
