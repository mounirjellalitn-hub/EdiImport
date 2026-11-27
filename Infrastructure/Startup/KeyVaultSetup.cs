using Azure.Extensions.AspNetCore.Configuration.Secrets;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using System.Security.Cryptography.X509Certificates;

namespace EDIImportSOR.Infrastructure.Startup
{
    internal static class KeyVaultSetup
    {
        /// <summary>
        /// Configure le chargement des secrets depuis Azure Key Vault.
        /// Secrets filtrés par préfixe "{env}--{appName}--" (ex: "Development--extranet-api--").
        /// Local  : DefaultAzureCredential (az login requis).
        /// Serveur : ClientCertificateCredential via KV_CERT_THUMBPRINT.
        /// </summary>
        public static (int Count, string Prefix)? AddOrgKeyVault(this HostApplicationBuilder builder)
        {
            var skipKeyVault = builder.Configuration.GetValue<bool>("KeyVault:Skip");

            if (skipKeyVault)
                return null;

            var kvUri = builder.Configuration["KeyVault:Uri"];

            if (string.IsNullOrEmpty(kvUri))
                return null;

            var appName = builder.Configuration["KeyVault:AppName"]
                ?? throw new InvalidOperationException("KeyVault:AppName manquant");

            var envName = builder.Environment.EnvironmentName;
            var prefix = $"{envName}--{appName.ToLowerInvariant()}--";

            var thumbprint = Environment.GetEnvironmentVariable("KV_CERT_THUMBPRINT");

            SecretClient secretClient;

            if (string.IsNullOrEmpty(thumbprint))
            {
                secretClient = new SecretClient(new Uri(kvUri), new DefaultAzureCredential(new DefaultAzureCredentialOptions
                {
                    ExcludeManagedIdentityCredential = true,
                    ExcludeWorkloadIdentityCredential = true,
                }));
            }
            else
            {
                var tenantId = builder.Configuration["KeyVault:TenantId"]
                    ?? throw new InvalidOperationException("KeyVault:TenantId manquant");
                var clientId = builder.Configuration["KeyVault:ClientId"]
                    ?? throw new InvalidOperationException("KeyVault:ClientId manquant");

                secretClient = new SecretClient(new Uri(kvUri),
                    new ClientCertificateCredential(tenantId, clientId, LoadCertificate(thumbprint)));
            }

            var manager = new PrefixKeyVaultSecretManager(prefix);
            builder.Configuration.AddAzureKeyVault(secretClient, manager);

            return (manager.LoadedCount, prefix);
        }

        private static X509Certificate2 LoadCertificate(string thumbprint)
        {
            thumbprint = thumbprint.Replace(" ", "").ToUpperInvariant();

            using var store = new X509Store(StoreName.My, StoreLocation.LocalMachine);
            store.Open(OpenFlags.ReadOnly);

            var cert = store.Certificates
                .Find(X509FindType.FindByThumbprint, thumbprint, validOnly: false)
                .OfType<X509Certificate2>()
                .FirstOrDefault();

            return cert ?? throw new InvalidOperationException(
                $"Certificat thumbprint '{thumbprint}' introuvable dans LocalMachine\\My. " +
                "Vérifier que le compte de service a accès en lecture à la clé privée du certificat.");
        }
    }

    internal sealed class PrefixKeyVaultSecretManager(string prefix) : KeyVaultSecretManager
    {
        public int LoadedCount { get; private set; }

        public override bool Load(SecretProperties secret)
            => secret.Name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase);

        public override string GetKey(KeyVaultSecret secret)
        {
            LoadedCount++;
            return secret.Name[prefix.Length..].Replace("--", ConfigurationPath.KeyDelimiter);
        }
    }
}