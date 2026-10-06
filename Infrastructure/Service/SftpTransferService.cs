using ICSharpCode.SharpZipLib.Zip;
using EDIImportSOR.Core.Interfaces;
using Renci.SshNet;

namespace EDIImportSOR.Infrastructure.Services;

/// <summary>
/// Infrastructure implementation of <see cref="ISftpTransferService"/>.
/// Every public method opens its own <see cref="SftpClient"/> connection
/// (scoped to the operation) and always disconnects/disposes it, even when
/// the transfer fails, so no session or handle is ever leaked.
/// </summary>
public sealed class SftpTransferService : ISftpTransferService
{
    private readonly ILogService _logService;
    private readonly SftpConnectionInfoProvider _connectionInfoProvider;

    public SftpTransferService(ILogService logService, SftpConnectionInfoProvider connectionInfoProvider)
    {
        _logService = logService;
        _connectionInfoProvider = connectionInfoProvider;
    }

    public bool UploadFile(string localFilePath, string remotePath)
    {
        try
        {
            var remoteFilePath = BuildRemoteOutputPath(remotePath)
                + "/" + Path.GetFileName(localFilePath);
           
           
            //// Récupère "/partenaires/PAR/In"
            //string folderIn = Path.GetDirectoryName(remotePath);

            //// Remplace le dernier dossier "/In" par "/Out"
            //string outputPath = folderIn.Substring(0, folderIn.LastIndexOf("/In")) + "/Out";
            using var sftp = new SftpClient(_connectionInfoProvider.CreateConnectionInfo());
            sftp.Connect();
            try
            {
                using var fileStream = File.OpenRead(localFilePath);
                sftp.UploadFile(fileStream, remoteFilePath);
                sftp.ChangePermissions(remoteFilePath, 777);
            }
            finally
            {
                if (sftp.IsConnected)
                {
                    sftp.Disconnect();
                }
            }

            return true;
        }
        catch (Exception exc)
        {
            _logService.WriteLog(exc);
            return false;
        }
    }

    public bool UploadZipFile(string localFilePath, string remotePath)
    {
        try
        {
            var fileToUpload = localFilePath;
            if (!CreateZipArchive(ref fileToUpload))
            {
                _logService.WriteLog("Impossible de créer l'archive ZIP, dépôt du fichier original.");
                return UploadFile(localFilePath, remotePath);
            }

            var uploaded = UploadFile(fileToUpload, remotePath);
            if (uploaded)
            {
                _logService.WriteLog("Fichier zippé créé : " + Path.GetFileName(fileToUpload));
            }

            return uploaded;
        }
        catch (Exception exc)
        {
            _logService.WriteLog(exc);
            return false;
        }
    }

    public async Task<bool> UploadFileAsync(string localFilePath, string remotePath, CancellationToken cancellationToken = default)
    {
        try
        {
            return await Task.Run(() => UploadFile(localFilePath, remotePath), cancellationToken);
        }
        catch (Exception exc)
        {
            _logService.WriteLog(exc);
            return false;
        }
    }

    public async Task<bool> UploadZipFileAsync(string localFilePath, string remotePath, CancellationToken cancellationToken = default)
    {
        try
        {
            var fileToUpload = localFilePath;
            if (!CreateZipArchive(ref fileToUpload))
            {
                _logService.WriteLog("Failed to create ZIP file");
                return await UploadFileAsync(localFilePath, remotePath, cancellationToken);
            }

            var uploaded = await UploadFileAsync(fileToUpload, remotePath, cancellationToken);
            if (uploaded)
            {
                _logService.WriteLog($"Zipped file created and uploaded: {Path.GetFileName(fileToUpload)}");
            }

            return uploaded;
        }
        catch (Exception exc)
        {
            _logService.WriteLog(exc);
            return false;
        }
    }

    public bool CreateZipArchive(ref string fileFullName)
    {
        try
        {
            var zipName = Path.ChangeExtension(fileFullName, ".zip");

            using (var zipOutputStream = new ZipOutputStream(File.Create(zipName)))
            {
                zipOutputStream.SetLevel(3);

                var entry = new ZipEntry(Path.GetFileName(fileFullName))
                {
                    DateTime = DateTime.Now
                };
                zipOutputStream.PutNextEntry(entry);

                using var fileStream = File.OpenRead(fileFullName);
                var buffer = new byte[4096];
                int bytesRead;
                while ((bytesRead = fileStream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    zipOutputStream.Write(buffer, 0, bytesRead);
                }

                zipOutputStream.Finish();
            }

            fileFullName = zipName;
            return true;
        }
        catch (Exception exc)
        {
            _logService.WriteLog($"Error compressing file {fileFullName}: {exc.Message}");
            return false;
        }
    }

    public string BuildRemoteOutputPath(string remotePath)
    {

        // Récupère "/partenaires/PAR/In"
        string? folderIn = Path.GetDirectoryName(remotePath)?.Replace('\\', '/');

        // Remplace le dernier dossier "/In" par "/Out"
        return folderIn?.Substring(0, folderIn.LastIndexOf("/In")) + "/Out";

        //var pathParts = remotePath.Split('/');

        //for (var i = pathParts.Length - 1; i >= 0; i--)
        //{
        //    if (pathParts[i].Equals("in", StringComparison.OrdinalIgnoreCase))
        //    {
        //        pathParts[i] = "Out";
        //        break;
        //    }
        //}

        //return string.Join("/", pathParts.Where(p => !string.IsNullOrWhiteSpace(p)));
    }
}
