using Renci.SshNet;
using Renci.SshNet.Sftp;

namespace EDIImportSOR.Services
{
    public interface IUtilsService
    {
        int GetNombreJoursOuvres(DateTime dateDebut, DateTime dateFin);
        bool CreateFinalDir(string sCheminInitial, ref string r_sCheminFinal, bool archiver);
        bool GenFilesEttFtp(SftpClient sftpClient, string sCheminFTP, string msFichierGenere);
        void ListDirectory(SftpClient client, string dirName, bool indFilesInSubDirectory, ref List<ISftpFile> files);
        StringReader readFileAsUtf8Text(StreamReader text);
        StringReader readFileAsUtf8(string fileName);
        bool BackUp(string sFileFullName, string? cheminDestination);
        /// <summary>
        /// Creates a final directory with optional date-based subdirectory
        /// </summary>
        bool CreateFinalDirectory(string initialPath, out string finalPath, bool archiveMode);

        /// <summary>
        /// Gets the current date formatted as YYYYMMDD
        /// </summary>
        bool GetFormattedDate(out string date);

        /// <summary>
        /// Backs up a file to a destination directory
        /// </summary>
        bool BackupFile(string fileFullName, string? destinationPath);

        /// <summary>
        /// Reads a file and converts it to UTF-8
        /// </summary>
        StringReader ReadFileAsUtf8(string fileName);
        string? ToUpperWithoutAccents(string? text);
        /// <summary>
        /// Uploads a file via SFTP asynchronously
        /// </summary>
        Task<bool> UploadFileViaSftpAsync(string localFilePath, string remotePath, Renci.SshNet.ConnectionInfo connectionInfo, CancellationToken cancellationToken = default);

        /// <summary>
        /// Uploads a zipped file via SFTP asynchronously
        /// </summary>
        Task<bool> UploadZippedFileViaSftpAsync(string localFilePath, string remotePath, Renci.SshNet.ConnectionInfo connectionInfo, CancellationToken cancellationToken = default);

        /// <summary>
        /// Creates a zip file from a source file
        /// </summary>
        bool CreateZipFile(ref string fileFullName);       
        bool GenFilesEttFtp(string sCheminFTP, string msFichierGenere, Renci.SshNet.ConnectionInfo connectionInfo);
        bool GenFilesEttZipFtp(string sCheminFTP, string msFichierGenere, Renci.SshNet.ConnectionInfo connectionInfo);
    }
}