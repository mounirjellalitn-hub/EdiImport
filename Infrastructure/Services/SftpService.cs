using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Models;
using EDIImportSOR.Model.Contexts.EdiImport;
using ICSharpCode.SharpZipLib.Zip;
using Microsoft.Extensions.Configuration;
using Renci.SshNet;
using static System.Net.WebRequestMethods;

namespace EDIImportSOR.Infrastructure.Services;

/// <summary>
/// SFTP configuration, independent sessions, file operations and transfers.
/// </summary>
public sealed class SftpService : ISftpService
{
    private readonly ILogService _logService;
    private readonly IConfiguration _configuration;
    private readonly Func<Renci.SshNet.ConnectionInfo, ISftpSession> _createSession;

    public SftpService(ILogService logService, IConfiguration configuration)
        : this(logService, configuration, info => new SftpSession(new SftpClient(info)))
    {
    }

    internal SftpService(ILogService logService, IConfiguration configuration, Func<Renci.SshNet.ConnectionInfo, ISftpSession> createSession)
    {
        _logService = logService;
        _configuration = configuration;
        _createSession = createSession;
    }

    public ISftpSession CreateSession() =>
        _createSession(new PasswordConnectionInfo(
            GetRequiredValue("SftpAccess:FtpIP"),
            _configuration.GetValue<int>("SftpAccess:FtpPort"),
            GetRequiredValue("SftpAccess:FtpUser"),
            GetRequiredValue("SftpAccess:FtpPassword")));

    private string GetRequiredValue(string key) =>
        _configuration.GetValue<string>(key)
        ?? throw new InvalidOperationException($"La configuration '{key}' est obligatoire.");

    public bool UploadFile(string localFilePath, string remotePath)
    {
        try
        {
           string fileName = Path.GetFileName(localFilePath);
            var remoteFilePath = (remotePath.Contains("/In") ? BuildRemoteOutputPath(remotePath) : remotePath)
                + "/" + fileName;
            using var sftp = CreateSession();
            try
            {
                sftp.Connect();
                using var fileStream = System.IO.File.OpenRead(localFilePath);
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

    public bool CreateZipArchive(ref string fileFullName)
    {
        try
        {
            var zipName = Path.ChangeExtension(fileFullName, ".zip");

            using (var zipOutputStream = new ZipOutputStream(System.IO.File.Create(zipName)))
            {
                zipOutputStream.SetLevel(3);

                var entry = new ZipEntry(Path.GetFileName(fileFullName))
                {
                    DateTime = DateTime.Now
                };
                zipOutputStream.PutNextEntry(entry);

                using var fileStream = System.IO.File.OpenRead(fileFullName);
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

    }

    public bool UploadAndArchive(string remoteFilePath, string localGeneratedFilePath)
    {
        try
        {
            var remotePathSegments = remoteFilePath.Split('/');
            var localPathSegments = localGeneratedFilePath.Split('\\');
            var generatedFileName = localPathSegments[^1];
            var remoteFileName = remotePathSegments[^1];

            var remoteArchiveDirectory = string.Join("/", remotePathSegments.Take(remotePathSegments.Length - 1)) + "/";

            for (var i = remotePathSegments.Length - 1; i >= 0; i--)
            {
                if (remotePathSegments[i].Equals("in", StringComparison.OrdinalIgnoreCase))
                {
                    remotePathSegments[i] = "Out";
                    break;
                }
            }

            remotePathSegments[^1] = "";
            var remoteDestinationDirectory = string.Join("/", remotePathSegments);
            using var sftpSession = CreateSession();
            sftpSession.Connect();
            using (var file = System.IO.File.OpenRead(localGeneratedFilePath))
            {
                sftpSession.UploadFile(file, remoteDestinationDirectory + generatedFileName);
                sftpSession.ChangePermissions(remoteDestinationDirectory + generatedFileName, 777);
            }

            var archiveSubDirectory = $"{remoteArchiveDirectory}{DateTime.Today:yyyyMMdd}/";

            if (!sftpSession.Exists(archiveSubDirectory))
            {
                sftpSession.CreateDirectory(archiveSubDirectory);
            }

            sftpSession.MoveFile(remoteFilePath, archiveSubDirectory + remoteFileName);
            _logService.WriteLog($"Fichier de retour créé pour : {remoteFileName}");
            
            return true;
        }       
        catch (Exception exc)
        {
            _logService.WriteLog($"KO : {exc.Message}{(exc.StackTrace != null ? $"\n{exc.StackTrace}" : "")}", false);
            return false;
        }
    }

    public List<SftpFileEntry> ListDirectory(ISftpSession sftpSession, string directoryName, bool includeFilesInSubDirectories)
    {
        var files = new List<SftpFileEntry>();
        ListDirectoryInternal(sftpSession, directoryName, includeFilesInSubDirectories, files);
        return files;
    }

    private static void ListDirectoryInternal(ISftpSession sftpSession, string directoryName, bool includeFilesInSubDirectories, List<SftpFileEntry> files)
    {
        foreach (var entry in sftpSession.ListDirectory(directoryName))
        {
            if (entry.IsDirectory && includeFilesInSubDirectories)
            {
                ListDirectoryInternal(sftpSession, entry.FullName, true, files);
            }
            else if (!entry.IsDirectory)
            {
                files.Add(entry);
            }
        }
    }
}