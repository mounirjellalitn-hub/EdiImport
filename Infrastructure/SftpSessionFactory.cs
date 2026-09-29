using EDIImportSOR.Core.Interfaces;
using Renci.SshNet;

namespace EDIImportSOR.Infrastructure
{
    /// <summary>
    /// Creates a new SFTP session per call using centrally configured
    /// connection information.
    /// </summary>
    public sealed class SftpSessionFactory : ISftpSessionFactory
    {
        private readonly Services.SftpConnectionInfoProvider _connectionInfoProvider;

        public SftpSessionFactory(Services.SftpConnectionInfoProvider connectionInfoProvider)
        {
            _connectionInfoProvider = connectionInfoProvider;
        }

        public ISftpSession CreateSession()
        {
            return new SftpSession(new SftpClient(_connectionInfoProvider.CreateConnectionInfo()));
        }
    }
}