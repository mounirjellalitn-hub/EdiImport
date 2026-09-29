using EDIImportSOR.Core.Interfaces;
using Renci.SshNet;
using Renci.SshNet.Sftp;

namespace EDIImportSOR.Infrastructure.Services;

public sealed class SftpClientOperations : EDIImportSOR.Core.Interfaces.ISftpClientOperations
{
    private readonly ILogService _logService;

    public SftpClientOperations(ILogService logService)
    {
        _logService = logService;
    }

    public bool UploadAndArchive(SftpClient sftpClient, string remoteFilePath, string localGeneratedFilePath)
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

            using (var file = File.OpenRead(localGeneratedFilePath))
            {
                sftpClient.UploadFile(file, remoteDestinationDirectory + generatedFileName);
                sftpClient.ChangePermissions(remoteDestinationDirectory + generatedFileName, 777);
            }

            var archiveSubDirectory = $"{remoteArchiveDirectory}{DateTime.Today:yyyyMMdd}/";

            if (!sftpClient.Exists(archiveSubDirectory))
            {
                sftpClient.CreateDirectory(archiveSubDirectory);
            }

            sftpClient.Get(remoteFilePath).MoveTo(archiveSubDirectory + remoteFileName);
            _logService.WriteLog($"Fichier de retour créé pour : {remoteFileName}");

            return true;
        }
        catch (Exception exc)
        {
            _logService.WriteLog($"KO : {exc.Message}{(exc.StackTrace != null ? $"\n{exc.StackTrace}" : "")}", false);
            return false;
        }
    }

    public List<ISftpFile> ListDirectory(SftpClient sftpClient, string directoryName, bool includeFilesInSubDirectories)
    {
        var files = new List<ISftpFile>();
        ListDirectoryInternal(sftpClient, directoryName, includeFilesInSubDirectories, files);
        return files;
    }

    private static void ListDirectoryInternal(SftpClient sftpClient, string directoryName, bool includeFilesInSubDirectories, List<ISftpFile> files)
    {
        foreach (var entry in sftpClient.ListDirectory(directoryName)
                     .Where(a => a.Name.Replace(directoryName, "") != "." && a.Name.Replace(directoryName, "") != ".."))
        {
            if (entry.IsDirectory && includeFilesInSubDirectories)
            {
                ListDirectoryInternal(sftpClient, entry.FullName, true, files);
            }
            else if (!entry.IsDirectory)
            {
                files.Add(entry);
            }
        }
    }
}
