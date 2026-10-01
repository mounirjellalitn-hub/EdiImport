namespace EDIImportSOR.Core.Interfaces;

/// <summary>
/// Performs SFTP file transfers using centrally configured connection
/// details. Each operation opens its own connection (never in a constructor)
/// and disposes it once the operation completes.
/// </summary>
public interface ISftpTransferService
{
    /// <summary>
    /// Uploads a local file to the "Out" counterpart of the given remote
    /// "in" path and sets 777 permissions on the uploaded file.
    /// </summary>
    bool UploadFile(string localFilePath, string remotePath);

    /// <summary>
    /// Compresses the local file to a ZIP archive and uploads it. Falls back
    /// to uploading the original file when the ZIP archive cannot be created.
    /// </summary>
    bool UploadZipFile(string localFilePath, string remotePath);

    Task<bool> UploadFileAsync(string localFilePath, string remotePath, CancellationToken cancellationToken = default);

    Task<bool> UploadZipFileAsync(string localFilePath, string remotePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// Compresses a single file into a sibling ".zip" archive, replacing the
    /// referenced file path with the archive path.
    /// </summary>
    bool CreateZipArchive(ref string fileFullName);

    /// <summary>
    /// Rewrites a remote "…/in/…" path to its "…/Out/…" counterpart.
    /// </summary>
    string BuildRemoteOutputPath(string remotePath);
}
