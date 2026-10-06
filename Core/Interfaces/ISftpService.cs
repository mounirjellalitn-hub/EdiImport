using EDIImportSOR.Core.Models;

namespace EDIImportSOR.Core.Interfaces;

/// <summary>
/// Creates independent SFTP sessions and performs file operations using
/// centrally configured connection details. Standalone uploads own their
/// session; operations accepting a session leave its lifecycle to the caller.
/// </summary>
public interface ISftpService
{
    ISftpSession CreateSession();

    /// <summary>
    /// Uploads the generated file to "Out" and archives the original remote
    /// file into a dated sub-directory using the caller's connected session.
    /// </summary>
    bool UploadAndArchive(ISftpSession sftpSession, string remoteFilePath, string localGeneratedFilePath);

    /// <summary>
    /// Lists files using the caller's session, optionally recursing into sub-directories.
    /// </summary>
    List<SftpFileEntry> ListDirectory(ISftpSession sftpSession, string directoryName, bool includeFilesInSubDirectories);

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
