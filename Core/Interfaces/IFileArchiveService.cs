namespace EDIImportSOR.Core.Interfaces;

public interface IFileArchiveService
{
    bool EnsureArchiveDirectory(string rootPath, out string archivePath);
    bool CreateFinalDirectory(string initialPath, out string finalPath, bool archiveMode);
    bool BackupFile(string sourceFilePath, string? destinationPath = null);
    bool MoveFile(string sourceFilePath, string destinationFilePath);
    bool DeleteOldFiles(string directoryPath, int maxDays = 90, string filePattern = "*.Log");
}
