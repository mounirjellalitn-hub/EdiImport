using Renci.SshNet;
using Renci.SshNet.Sftp;

namespace EDIImportSOR.Core.Interfaces;

/// <summary>
/// SFTP operations that run against an already connected <see cref="SftpClient"/>.
/// Used by long-running workflows that keep a single connection open for the
/// duration of a batch (the connection lifecycle itself remains the
/// responsibility of the caller).
/// </summary>
public interface ISftpClientOperations
{
    /// <summary>
    /// Uploads the generated local file to its "Out" remote counterpart and
    /// archives the original remote file into a dated sub-directory.
    /// </summary>
    bool UploadAndArchive(SftpClient sftpClient, string remoteFilePath, string localGeneratedFilePath);

    /// <summary>
    /// Lists all files under <paramref name="directoryName"/>, optionally
    /// recursing into sub-directories.
    /// </summary>
    List<ISftpFile> ListDirectory(SftpClient sftpClient, string directoryName, bool includeFilesInSubDirectories);
}
