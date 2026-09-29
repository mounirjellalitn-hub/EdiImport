using EDIImportSOR.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Renci.SshNet;

namespace EDIImportSOR.Infrastructure.Services;

/// <summary>
/// Reads the "SftpAccess" configuration section and builds a
/// <see cref="ConnectionInfo"/> instance. This is the single place where
/// SFTP credentials are read from configuration.
/// </summary>
public sealed class SftpConnectionInfoProvider : ISftpConnectionInfoProvider
{
    private readonly IConfiguration _configuration;

    public SftpConnectionInfoProvider(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public ConnectionInfo CreateConnectionInfo()
    {
        return new PasswordConnectionInfo(
            _configuration.GetValue<string>("SftpAccess:FtpIP"),
            _configuration.GetValue<int>("SftpAccess:FtpPort"),
            _configuration.GetValue<string>("SftpAccess:FtpUser"),
            _configuration.GetValue<string>("SftpAccess:FtpPassword"));
    }
}
