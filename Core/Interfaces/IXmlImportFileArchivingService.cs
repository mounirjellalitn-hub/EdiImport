namespace EDIImportSOR.Core.Interfaces;

/// <summary>
/// Archiving operations specific to the dossier-import flow, composed on
/// top of the generic <see cref="IFileArchiveService"/>.
/// </summary>
public interface IXmlImportFileArchivingService
{
    /// <summary>
    /// Moves an already-processed file into a dated sub-directory of its own
    /// containing folder.
    /// </summary>
    bool ArchiverFichierCourant(string fileFullName);

    /// <summary>
    /// Moves <paramref name="nomFichierAArchiver"/> from
    /// <paramref name="cheminSource"/> into a dated sub-directory of
    /// <paramref name="cheminDestination"/>.
    /// </summary>
    bool Archiver(string cheminSource, string cheminDestination, string nomFichierAArchiver);

    /// <summary>
    /// Moves an "Etablissement" file into its dedicated archive directory
    /// (no dated sub-directory).
    /// </summary>
    bool ArchiverFichierEtablissement(string cheminSource, string cheminDestination, string nomFichierAArchiver);
}
