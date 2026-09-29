using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Interfaces;

namespace EDIImportSOR.Infrastructure.Services;

public sealed class FileArchiveService : IFileArchiveService
{
    private readonly ILogService _logService;

    public FileArchiveService(ILogService logService)
    {
        _logService = logService;
    }

    public bool EnsureArchiveDirectory(string rootPath, out string archivePath)
    {
        archivePath = rootPath;
        if (string.IsNullOrWhiteSpace(rootPath))
        {
            return false;
        }

        var dateDirectory = DateTime.Today.ToString("yyyyMMdd");
        archivePath = Path.Combine(rootPath, dateDirectory);

        if (!Directory.Exists(archivePath))
        {
            Directory.CreateDirectory(archivePath);
        }

        return true;
    }

    public bool CreateFinalDirectory(string initialPath, out string finalPath, bool archiveMode)
    {
        finalPath = initialPath;

        try
        {
            if (!Directory.Exists(initialPath))
            {
                return false;
            }

            if (archiveMode)
            {
                return EnsureArchiveDirectory(initialPath, out finalPath);
            }

            return true;
        }
        catch (Exception exc)
        {
            _logService.WriteLog(exc);
            return false;
        }
    }

    public bool BackupFile(string sourceFilePath, string? destinationPath = null)
    {
        try
        {
            if (!File.Exists(sourceFilePath))
            {
                _logService.WriteLog($"Source file not found for backup: {sourceFilePath}");
                return false;
            }

            destinationPath ??= Path.Combine(Path.GetDirectoryName(sourceFilePath) ?? string.Empty, "Archive");
            var finalDestination = Path.Combine(destinationPath, DateTime.Now.ToString("yyyyMMdd"));

            if (!Directory.Exists(finalDestination))
            {
                Directory.CreateDirectory(finalDestination);
            }

            var targetFile = Path.Combine(finalDestination, Path.GetFileName(sourceFilePath));
            File.Copy(sourceFilePath, targetFile, overwrite: true);
            return true;
        }
        catch (Exception exc)
        {
            _logService.WriteLog(exc);
            return false;
        }
    }

    public bool MoveFile(string sourceFilePath, string destinationFilePath)
    {
        try
        {
            var destinationDirectory = Path.GetDirectoryName(destinationFilePath);
            if (!string.IsNullOrEmpty(destinationDirectory))
            {
                Directory.CreateDirectory(destinationDirectory);
            }

            File.Move(sourceFilePath, destinationFilePath);
            return true;
        }
        catch (Exception exc)
        {
            _logService.WriteLog(exc);
            return false;
        }
    }

    public bool DeleteOldFiles(string directoryPath, int maxDays = 90, string filePattern = "*.Log")
    {
        if (string.IsNullOrWhiteSpace(directoryPath) || !Directory.Exists(directoryPath))
        {
            return false;
        }

        foreach (var file in Directory.EnumerateFiles(directoryPath, filePattern))
        {
            var fileInfo = new FileInfo(file);
            if ((DateTime.Now - fileInfo.CreationTime).TotalDays > maxDays)
            {
                fileInfo.Delete();
            }
        }

        return true;
    }
}
