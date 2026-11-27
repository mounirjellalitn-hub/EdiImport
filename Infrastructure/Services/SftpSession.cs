using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Models;
using Renci.SshNet;

namespace EDIImportSOR.Infrastructure;

public sealed class SftpSession : ISftpSession
{
    private readonly SftpClient _client;

    public SftpSession(SftpClient client)
    {
        _client = client;
    }

    public bool IsConnected => _client.IsConnected;

    public void Connect() => _client.Connect();

    public void Disconnect() => _client.Disconnect();

    public IReadOnlyList<SftpFileEntry> ListDirectory(string directoryName) =>
        _client.ListDirectory(directoryName)
            .Where(entry => entry.Name != "." && entry.Name != "..")
            .Select(entry => new SftpFileEntry(entry.Name, entry.FullName, entry.IsDirectory))
            .ToList();

    public void DownloadFile(string remotePath, Stream destination) =>
        _client.DownloadFile(remotePath, destination);

    public void UploadFile(Stream source, string remotePath) =>
        _client.UploadFile(source, remotePath);

    public void ChangePermissions(string remotePath, short permissions) =>
        _client.ChangePermissions(remotePath, permissions);

    public bool Exists(string remotePath) => _client.Exists(remotePath);

    public void CreateDirectory(string remotePath) => _client.CreateDirectory(remotePath);

    public void MoveFile(string sourcePath, string destinationPath) =>
        _client.Get(sourcePath).MoveTo(destinationPath);

    public void DeleteFile(string remotePath) => _client.DeleteFile(remotePath);

    public Stream OpenRead(string remotePath) => _client.OpenRead(remotePath);

    public TextReader OpenText(string remotePath) => _client.OpenText(remotePath);

    public void Dispose() => _client.Dispose();
}
