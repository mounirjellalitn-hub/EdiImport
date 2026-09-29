using Renci.SshNet;

namespace EDIImportSOR.Core.Interfaces;

/// <summary>
/// Builds Renci.SshNet connection information from configuration, so that
/// application services never have to read SFTP settings from IConfiguration
/// or build ConnectionInfo instances themselves.
/// </summary>
public interface ISftpConnectionInfoProvider
{
    ConnectionInfo CreateConnectionInfo();
}
