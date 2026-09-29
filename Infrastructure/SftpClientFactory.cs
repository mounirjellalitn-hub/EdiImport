using EDIImportSOR.Core.Interfaces;
using Renci.SshNet;

namespace EDIImportSOR.Infrastructure
{
    public interface ISftpClientFactory
    {
        /// <summary>
        /// Creates a new, unconnected SftpClient instance. Callers are responsible
        /// for connecting, disposing and disconnecting the client (ideally with a
        /// using/try-finally block scoped to a single operation).
        /// </summary>
        SftpClient CreateClient();
    }

    /// <summary>
    /// Creates a new SftpClient per call using centrally configured connection
    /// information. Never connects the client itself and never keeps a
    /// reference to a client instance, so it is safe to use from any service
    /// lifetime.
    /// </summary>
    public class SftpClientFactory : ISftpClientFactory
    {
        private readonly ISftpConnectionInfoProvider _connectionInfoProvider;

        public SftpClientFactory(ISftpConnectionInfoProvider connectionInfoProvider)
        {
            _connectionInfoProvider = connectionInfoProvider;
        }

        public SftpClient CreateClient()
        {
            return new SftpClient(_connectionInfoProvider.CreateConnectionInfo());
        }
    }
}