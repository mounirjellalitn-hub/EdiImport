using System.IO.Compression;
using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Models;
using EDIImportSOR.Infrastructure;
using EDIImportSOR.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Renci.SshNet;

namespace EdiImport.Tests;

public sealed class SftpServiceTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
    private readonly RecordingLogService _log = new();

    public SftpServiceTests() => Directory.CreateDirectory(_directory);

    [Fact]
    public void CreateSession_reads_configuration_and_creates_independent_sessions()
    {
        var connections = new List<ConnectionInfo>();
        var service = new SftpService(_log, Configuration(), connection =>
        {
            connections.Add(connection);
            return new RecordingSession();
        });

        using var first = service.CreateSession();
        using var second = service.CreateSession();

        Assert.NotSame(first, second);
        Assert.NotSame(connections[0], connections[1]);
        Assert.All(connections, connection =>
        {
            Assert.Equal("example.invalid", connection.Host);
            Assert.Equal(2222, connection.Port);
            Assert.Equal("test-user", connection.Username);
            var authentication = Assert.IsType<PasswordAuthenticationMethod>(
                Assert.Single(connection.AuthenticationMethods));
            Assert.Equal("password", authentication.Name);
        });
        Assert.Empty(_log.Messages);
    }

    [Fact]
    public void CreateSession_returns_disconnected_independent_adapters()
    {
        var service = new SftpService(_log, Configuration());
        using var first = service.CreateSession();
        using var second = service.CreateSession();

        Assert.IsType<SftpSession>(first);
        Assert.NotSame(first, second);
        Assert.False(first.IsConnected);
        Assert.False(second.IsConnected);
    }

    [Theory]
    [InlineData("SftpAccess:FtpIP")]
    [InlineData("SftpAccess:FtpUser")]
    [InlineData("SftpAccess:FtpPassword")]
    public void CreateSession_rejects_missing_required_configuration(string key)
    {
        var configuration = Configuration();
        configuration[key] = null;
        var service = new SftpService(_log, configuration);

        var exception = Assert.Throws<InvalidOperationException>(() => service.CreateSession());

        Assert.Equal($"La configuration '{key}' est obligatoire.", exception.Message);
        Assert.Empty(_log.Messages);
    }

    [Fact]
    public void UploadFile_uses_output_path_permissions_and_releases_resources()
    {
        var session = new RecordingSession();
        var service = CreateService(session);
        var file = WriteFile();

        Assert.True(service.UploadFile(file, "/partenaires/PAR/In/input.xml"));

        Assert.Equal("/partenaires/PAR/Out/response.xml", session.UploadPath);
        Assert.Equal("response contents", System.Text.Encoding.UTF8.GetString(session.UploadedBytes!));
        Assert.Equal((session.UploadPath, (short)777), Assert.Single(session.Permissions));
        Assert.Equal(["Connect", "Upload", "Permissions", "Disconnect", "Dispose"], session.Calls);
        Assert.False(session.UploadStream!.CanRead);
        Assert.False(session.IsConnected);
    }

    [Fact]
    public void UploadFile_creates_a_fresh_session_for_each_transfer()
    {
        var sessions = new List<RecordingSession>();
        var service = new SftpService(_log, Configuration(), _ =>
        {
            var session = new RecordingSession();
            sessions.Add(session);
            return session;
        });
        var file = WriteFile();

        Assert.True(service.UploadFile(file, "/partenaires/PAR/In/first.xml"));
        Assert.True(service.UploadFile(file, "/partenaires/PAR/In/second.xml"));

        Assert.Equal(2, sessions.Count);
        Assert.NotSame(sessions[0], sessions[1]);
        Assert.All(sessions, session => Assert.Equal("Dispose", session.Calls[^1]));
    }

    [Fact]
    public void UploadFile_invalid_remote_path_returns_false_before_creating_session()
    {
        var session = new RecordingSession();

        Assert.False(CreateService(session).UploadFile(WriteFile(), "/partenaires/PAR/other/input.xml"));

        Assert.Empty(session.Calls);
        Assert.Single(_log.Messages);
    }

    [Theory]
    [InlineData("Connect")]
    [InlineData("Upload")]
    [InlineData("Permissions")]
    [InlineData("Disconnect")]
    public void UploadFile_returns_false_and_disposes_session_even_when_an_operation_fails(string failingOperation)
    {
        var session = new RecordingSession { FailingOperation = failingOperation };
        var service = CreateService(session);

        Assert.False(service.UploadFile(WriteFile(), "/partenaires/PAR/In/input.xml"));

        Assert.Contains("Disconnect", session.Calls);
        Assert.Equal("Dispose", session.Calls[^1]);
        Assert.False(session.IsConnected);
        if (session.UploadStream is not null)
        {
            Assert.False(session.UploadStream.CanRead);
        }
        Assert.Single(_log.Messages);
    }

    [Fact]
    public void UploadFile_missing_local_file_disconnects_and_returns_false()
    {
        var session = new RecordingSession();

        Assert.False(CreateService(session).UploadFile(
            Path.Combine(_directory, "missing.xml"), "/partenaires/PAR/In/input.xml"));

        Assert.Equal(["Connect", "Disconnect", "Dispose"], session.Calls);
        Assert.Single(_log.Messages);
    }

    [Fact]
    public void UploadFile_configuration_failure_returns_false_without_logging_credentials()
    {
        var configuration = Configuration();
        configuration["SftpAccess:FtpIP"] = null;
        var service = new SftpService(_log, configuration);

        Assert.False(service.UploadFile(WriteFile(), "/partenaires/PAR/In/input.xml"));

        var message = Assert.Single(_log.Messages);
        Assert.Contains("SftpAccess:FtpIP", message);
        Assert.DoesNotContain("test-only-placeholder", message);
    }

    [Fact]
    public void UploadZipFile_uploads_valid_archive_and_logs_success()
    {
        var session = new RecordingSession();
        var file = WriteFile();

        Assert.True(CreateService(session).UploadZipFile(file, "/partenaires/PAR/In/input.xml"));

        Assert.Equal("/partenaires/PAR/Out/response.zip", session.UploadPath);
        using var archive = new ZipArchive(new MemoryStream(session.UploadedBytes!));
        var entry = Assert.Single(archive.Entries);
        Assert.Equal("response.xml", entry.FullName);
        using var reader = new StreamReader(entry.Open());
        Assert.Equal("response contents", reader.ReadToEnd());
        Assert.Contains("Fichier zippé créé : response.zip", _log.Messages);
    }

    [Fact]
    public void UploadZipFile_falls_back_to_original_when_archive_cannot_be_created()
    {
        var session = new RecordingSession();
        var file = WriteFile();
        Directory.CreateDirectory(Path.ChangeExtension(file, ".zip"));

        Assert.True(CreateService(session).UploadZipFile(file, "/partenaires/PAR/In/input.xml"));

        Assert.Equal("/partenaires/PAR/Out/response.xml", session.UploadPath);
        Assert.Equal("response contents", System.Text.Encoding.UTF8.GetString(session.UploadedBytes!));
        Assert.Contains("Impossible de créer l'archive ZIP, dépôt du fichier original.", _log.Messages);
    }

    [Fact]
    public void UploadZipFile_returns_false_without_success_log_when_upload_fails()
    {
        var session = new RecordingSession { FailingOperation = "Upload" };

        Assert.False(CreateService(session).UploadZipFile(WriteFile(), "/partenaires/PAR/In/input.xml"));

        Assert.DoesNotContain(_log.Messages, message => message.StartsWith("Fichier zippé créé"));
        Assert.Equal("Dispose", session.Calls[^1]);
    }

    [Fact]
    public void CreateZipArchive_failure_keeps_original_path_and_releases_archive_stream()
    {
        var file = Path.Combine(_directory, "missing.xml");
        var original = file;
        var service = CreateService(new RecordingSession());

        Assert.False(service.CreateZipArchive(ref file));

        Assert.Equal(original, file);
        using var stream = File.Open(Path.ChangeExtension(file, ".zip"), FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        Assert.Single(_log.Messages);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void UploadAndArchive_preserves_paths_permissions_and_caller_owned_session(bool archiveExists)
    {
        var session = new RecordingSession { ArchiveExists = archiveExists };
        var file = WriteFile();
        var archiveDirectory = $"/partenaires/PAR/in/{DateTime.Today:yyyyMMdd}/";

        Assert.True(CreateService(session).UploadAndArchive(session, "/partenaires/PAR/in/input.xml", file));

        Assert.Equal("/partenaires/PAR/Out/" + file.Split('\\')[^1], session.UploadPath);
        Assert.Equal((session.UploadPath, (short)777), Assert.Single(session.Permissions));
        Assert.Equal(archiveDirectory, session.ExistsPath);
        Assert.Equal(archiveExists ? null : archiveDirectory, session.CreatedDirectory);
        Assert.Equal(("/partenaires/PAR/in/input.xml", archiveDirectory + "input.xml"), session.MovedFile);
        Assert.False(session.UploadStream!.CanRead);
        Assert.DoesNotContain("Dispose", session.Calls);
        Assert.DoesNotContain("Disconnect", session.Calls);
        Assert.Contains("Fichier de retour créé pour : input.xml", _log.Messages);
    }

    [Fact]
    public void UploadAndArchive_failure_does_not_archive_or_dispose_caller_session()
    {
        var session = new RecordingSession { FailingOperation = "Permissions" };

        Assert.False(CreateService(session).UploadAndArchive(session, "/partenaires/PAR/In/input.xml", WriteFile()));

        Assert.Null(session.MovedFile);
        Assert.Null(session.CreatedDirectory);
        Assert.False(session.UploadStream!.CanRead);
        Assert.DoesNotContain("Dispose", session.Calls);
        Assert.StartsWith("KO : ", Assert.Single(_log.Messages));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ListDirectory_optionally_recurses_without_owning_session(bool recursive)
    {
        var session = new RecordingSession();
        var rootFile = new SftpFileEntry("input.xml", "/In/input.xml", false);
        var nestedFile = new SftpFileEntry("nested.xml", "/In/sub/nested.xml", false);
        session.Directories["/In"] = [rootFile, new SftpFileEntry("sub", "/In/sub", true)];
        session.Directories["/In/sub"] = [nestedFile];

        var files = CreateService(session).ListDirectory(session, "/In", recursive);

        Assert.Equal(recursive ? [rootFile, nestedFile] : new[] { rootFile }, files);
        Assert.Equal(recursive ? ["/In", "/In/sub"] : new[] { "/In" }, session.ListedDirectories);
        Assert.Empty(session.Calls);
    }

    private SftpService CreateService(RecordingSession session) =>
        new(_log, Configuration(), _ => session);

    private static IConfigurationRoot Configuration() => new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["SftpAccess:FtpIP"] = "example.invalid",
            ["SftpAccess:FtpPort"] = "2222",
            ["SftpAccess:FtpUser"] = "test-user",
            ["SftpAccess:FtpPassword"] = "test-only-placeholder"
        }).Build();

    private string WriteFile()
    {
        var file = Path.Combine(_directory, "response.xml");
        File.WriteAllText(file, "response contents");
        return file;
    }

    public void Dispose() => Directory.Delete(_directory, true);

    private sealed class RecordingLogService : ILogService
    {
        public List<string> Messages { get; } = [];
        public void WriteLog(string message) => Messages.Add(message);
        public void WriteLog(string message, string fichier) => WriteLog(message);
        public void WriteLog(Exception exception) => WriteLog(exception.Message);
        public void WriteLog(string message, bool display) => WriteLog(message);
    }

    private sealed class RecordingSession : ISftpSession
    {
        public List<string> Calls { get; } = [];
        public string? FailingOperation { get; init; }
        public bool IsConnected { get; private set; }
        public Stream? UploadStream { get; private set; }
        public string? UploadPath { get; private set; }
        public byte[]? UploadedBytes { get; private set; }
        public List<(string Path, short Permissions)> Permissions { get; } = [];
        public bool ArchiveExists { get; init; }
        public string? ExistsPath { get; private set; }
        public string? CreatedDirectory { get; private set; }
        public (string Source, string Destination)? MovedFile { get; private set; }
        public Dictionary<string, IReadOnlyList<SftpFileEntry>> Directories { get; } = [];
        public List<string> ListedDirectories { get; } = [];

        private void Record(string operation)
        {
            Calls.Add(operation);
            if (operation == FailingOperation)
                throw new InvalidOperationException("Test failure: " + operation);
        }

        public void Connect()
        {
            IsConnected = true;
            Record("Connect");
        }

        public void Disconnect()
        {
            Record("Disconnect");
            IsConnected = false;
        }

        public void Dispose()
        {
            Calls.Add("Dispose");
            IsConnected = false;
        }

        public void UploadFile(Stream source, string remotePath)
        {
            UploadStream = source;
            UploadPath = remotePath;
            Record("Upload");
            using var contents = new MemoryStream();
            source.CopyTo(contents);
            UploadedBytes = contents.ToArray();
        }

        public void ChangePermissions(string remotePath, short permissions)
        {
            Record("Permissions");
            Permissions.Add((remotePath, permissions));
        }

        public bool Exists(string remotePath)
        {
            ExistsPath = remotePath;
            return ArchiveExists;
        }

        public void CreateDirectory(string remotePath) => CreatedDirectory = remotePath;
        public void MoveFile(string sourcePath, string destinationPath) => MovedFile = (sourcePath, destinationPath);
        public IReadOnlyList<SftpFileEntry> ListDirectory(string directoryName)
        {
            ListedDirectories.Add(directoryName);
            return Directories[directoryName];
        }

        public void DownloadFile(string remotePath, Stream destination) => throw new NotSupportedException();
        public void DeleteFile(string remotePath) => throw new NotSupportedException();
        public Stream OpenRead(string remotePath) => throw new NotSupportedException();
        public TextReader OpenText(string remotePath) => throw new NotSupportedException();
    }
}
