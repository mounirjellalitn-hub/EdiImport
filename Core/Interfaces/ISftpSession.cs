using EDIImportSOR.Core.Models;

namespace EDIImportSOR.Core.Interfaces;

public interface ISftpSession : IDisposable
{
    bool IsConnected { get; }
    void Connect();
    void Disconnect();
    IReadOnlyList<SftpFileEntry> ListDirectory(string directoryName);
    void DownloadFile(string remotePath, Stream destination);
    void UploadFile(Stream source, string remotePath);
    void ChangePermissions(string remotePath, short permissions);
    bool Exists(string remotePath);
    void CreateDirectory(string remotePath);
    void MoveFile(string sourcePath, string destinationPath);
    void DeleteFile(string remotePath);
    Stream OpenRead(string remotePath);
    TextReader OpenText(string remotePath);
}
