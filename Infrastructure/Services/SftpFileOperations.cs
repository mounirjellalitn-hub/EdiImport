using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Models;

namespace EDIImportSOR.Infrastructure.Services;

public sealed class SftpFileOperations : ISftpFileOperations
{
    private readonly ILogService _logService;

    public SftpFileOperations(ILogService logService)
    {
        _logService = logService;
    }

    public bool UploadAndArchive(ISftpSession sftpSession, string remoteFilePath, string localGeneratedFilePath)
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
