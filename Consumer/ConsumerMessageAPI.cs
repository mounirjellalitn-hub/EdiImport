using EDIImportSOR.Model;
using EDIImportSOR.Services;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using Newtonsoft.Json.Linq;
using Microsoft.Identity.Client;
using System.Net;
using System.Text;
using EDIImportSOR.Model.Contexts.EdiImport;

namespace EDIImportSOR.Consumer
{
    public class ConsumerMessageAPI : IConsumerMessageAPI
    {
        private const string METHOD_GET = "GET";
        private const string METHOD_POST = "POST";
        private readonly string _baseUri;
        private readonly int _timeout;
        private readonly string _tenantId;
        private readonly string _clientId;
        private readonly string _clientSecret;
        private readonly string _scope;
        private readonly ILogService _logService;
        private readonly HttpClient _httpClient;
        private string? _accessToken;
        private readonly ImportEdiContext _contextImportEDI;

        public ConsumerMessageAPI(
            IConfiguration config,
            ImportEdiContext contextImportEDI,
            ILogService logService,
            HttpClient httpClient)
        {
            _contextImportEDI = contextImportEDI;
            _logService = logService;
            _httpClient = httpClient;
            _baseUri = config.GetValue<string>("MessageAPIAccess:ApiMessageAbsoluteUri") ?? "";
            _timeout = config.GetValue<int>("MessageAPIAccess:TimeOutApiMessage");

            // Configure HttpClient
            //_httpClient.Timeout = TimeSpan.FromMilliseconds(_timeout);
            _tenantId = config.GetValue<string>("MessageAPIAccess:ApiMessageTenantId") ?? "";
            _clientId = config.GetValue<string>("MessageAPIAccess:ApiMessageClientId") ?? "";
            _clientSecret = config.GetValue<string>("MessageAPIAccess:ApiMessageClientSecret") ?? "";
            _scope = config.GetValue<string>("MessageAPIAccess:ApiMessageScope") ?? "";

            //if (_timeout <= 0 || _timeout > 60000)
            //{
            //    throw new TimeoutException(nameof(_timeout));
            //}

            var authResult = GetAuthenticationResult().GetAwaiter().GetResult();
            if (authResult != null)
            {
                authResult.TryGetValue("AccessToken", out _accessToken);
            }
        }
        private async Task<Dictionary<string, string?>> GetAuthenticationResult()
        {
            string[] scopes = new[] { _scope };
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;

                IConfidentialClientApplication app = ConfidentialClientApplicationBuilder
                    .Create(_clientId)
                    .WithClientSecret(_clientSecret)
                    .WithTenantId(_tenantId)
                    .WithAuthority(new Uri($"https://login.microsoftonline.com/{_tenantId}"))
                    .Build();

                var result = await app.AcquireTokenForClient(scopes)
                    .ExecuteAsync()
                    .ConfigureAwait(false);

                return new Dictionary<string, string?>
                {
                    { "AccessToken", result.AccessToken }
                };
            }
            catch (MsalServiceException ex)
            {
                _logService.WriteLog(ex.Message);
                return null;
            }
        }
        public async Task<Dictionary<string, string?>> CallApiMessage(string queryToSend, string endPoint, string method)
        {
            string attrJsonUid = endPoint == "statut" ? "guid" : "uid";

            try
            {
                string? retour = null;

                if (!string.IsNullOrEmpty(_accessToken))
                {
                    retour = await GetOrPost(queryToSend, $"{_baseUri}{endPoint}", _accessToken, method);
                }

                if (string.IsNullOrEmpty(retour))
                {
                    return new Dictionary<string, string?>
                    {
                        { "uid", null },
                        { "message", null },
                        { "numeroDossier", null }
                    };
                }

                var json = JObject.Parse(retour);
                var uid = json.SelectToken($"$.{attrJsonUid}")?.ToString();
                var message = json.SelectToken("$.message")?.ToString();
                var numeroDossier = json.SelectToken("$.numeroDossier")?.ToString();

                return new Dictionary<string, string?>
                {
                    { "uid", uid },
                    { "message", message },
                    { "numeroDossier", numeroDossier }
                };
            }
            catch (MsalServiceException ex)
            {
                _logService.WriteLog(ex.Message);
                return null;
            }
        }


        private async Task<string?> GetOrPost(string json, string webApiUrl, string accessToken, string method)
        {

            try
            {
                var httpApiCall = new HttpApiCall
                {
                    RequestDate = DateTime.Now,
                    RequestMethod = method
                };

                HttpResponseMessage httpResponse;

                if (method == METHOD_GET)
                {
                    var requestUri = $"{webApiUrl}?query={json}";
                    httpApiCall.RequestUri = requestUri;
                    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                    httpResponse = await _httpClient.GetAsync(requestUri);
                }
                else if (method == METHOD_POST)
                {
                    httpApiCall.RequestUri = webApiUrl;
                    httpApiCall.RequestContent = json;

                    using var content = new StringContent(json, Encoding.UTF8, "application/json");
                    var request = new HttpRequestMessage(HttpMethod.Post, webApiUrl)
                    {
                        Content = content,
                        Headers = { Authorization = new AuthenticationHeaderValue("Bearer", accessToken) }
                    };
                    httpResponse = await _httpClient.SendAsync(request);
                }
                else
                {
                    throw new ArgumentException($"Unsupported HTTP method: {method}", nameof(method));
                }

                httpApiCall.ResponseDate = DateTime.Now;
                httpApiCall.ResponseStatusCode = httpResponse.StatusCode.ToString();

                httpResponse.EnsureSuccessStatusCode();

                var result = await httpResponse.Content.ReadAsStringAsync();
                httpApiCall.ResponseContent = result;
                _contextImportEDI.Add(httpApiCall);
                _contextImportEDI.SaveChanges();
                return result;
            }
            catch (HttpRequestException ex)
            {
                _logService.WriteLog($"{ex.Message} ({webApiUrl})");
                throw new HttpRequestException($"Error while fetching data from endpoint {webApiUrl}: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                _logService.WriteLog($"{ex.Message} ({webApiUrl})");
                throw;
            }
        }
    }
}