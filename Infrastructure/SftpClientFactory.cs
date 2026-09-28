using Microsoft.Extensions.Configuration;
using Renci.SshNet;

namespace EDIImportSOR.Infrastructure
{
    public interface ISftpClientFactory
    {
        SftpClient CreateClient();
    }

    public class SftpClientFactory : ISftpClientFactory
    {
        private readonly IConfiguration _configuration;
      

        public SftpClientFactory(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public SftpClient CreateClient()
        {
            var connectionInfo = new PasswordConnectionInfo(
                _configuration.GetValue<string>("SftpAccess:FtpIP"),
                _configuration.GetValue<int>("SftpAccess:FtpPort"),
                _configuration.GetValue<string>("SftpAccess:FtpUser"),
                _configuration.GetValue<string>("SftpAccess:FtpPassword")
            );
            
            return new SftpClient(connectionInfo);
        }
    }
}