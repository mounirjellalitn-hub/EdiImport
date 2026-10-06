using Microsoft.Extensions.Configuration;
using Renci.SshNet;

namespace EDIImportSOR.Infrastructure.Services;

/// <summary>
/// Reads the "SftpAccess" configuration section and builds a
/// <see cref="ConnectionInfo"/> instance. This is the single place where
/// SFTP credentials are read from configuration.
/// </summary>
public sealed class SftpConnectionInfoProvider
{
    private readonly IConfiguration _configuration;

    public SftpConnectionInfoProvider(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public Renci.SshNet.ConnectionInfo CreateConnectionInfo()
    {
        return new PasswordConnectionInfo(
            GetRequiredValue("SftpAccess:FtpIP"),
            _configuration.GetValue<int>("SftpAccess:FtpPort"),
            GetRequiredValue("SftpAccess:FtpUser"),
            GetRequiredValue("SftpAccess:FtpPassword"));
    }

    private string GetRequiredValue(string key) =>
        _configuration.GetValue<string>(key)
        ?? throw new InvalidOperationException($"La configuration '{key}' est obligatoire.");
}
