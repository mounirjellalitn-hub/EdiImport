using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;

namespace EDIImportSOR.Infrastructure.Consumers;

public sealed class MessageApiClient : IMessageApiClient
{
    private readonly string _baseUri;
    private readonly string _tenantId;
    private readonly string _scope;
    private readonly ILogService _logService;
    private readonly IMessageApiCallLogger _callLogger;
    private readonly HttpClient _httpClient;
    private readonly IConfidentialClientApplication _application;

    public MessageApiClient(
        IConfiguration configuration,
        ILogService logService,
        IMessageApiCallLogger callLogger,
        HttpClient httpClient)
    {
        _logService = logService;
        _callLogger = callLogger;
        _httpClient = httpClient;
        _baseUri = configuration.GetValue<string>("MessageAPIAccess:ApiMessageAbsoluteUri") ?? string.Empty;
        _tenantId = configuration.GetValue<string>("MessageAPIAccess:ApiMessageTenantId") ?? string.Empty;
        var clientId = configuration.GetValue<string>("MessageAPIAccess:ApiMessageClientId") ?? string.Empty;
        var clientSecret = configuration.GetValue<string>("MessageAPIAccess:ApiMessageClientSecret") ?? string.Empty;
        _scope = configuration.GetValue<string>("MessageAPIAccess:ApiMessageScope") ?? string.Empty;

        _application = ConfidentialClientApplicationBuilder
            .Create(clientId)
            .WithClientSecret(clientSecret)
            .WithTenantId(_tenantId)
            .WithAuthority(new Uri($"https://login.microsoftonline.com/{_tenantId}"))
            .Build();
    }

    public async Task<MessageApiResponse> CallAsync(
        string query,
        MessageApiEndpoint endpoint,
        MessageApiMethod method,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var authenticationResult = await _application
                .AcquireTokenForClient(new[] { _scope })
                .ExecuteAsync(cancellationToken)
                .ConfigureAwait(false);

            var endpointPath = GetEndpointPath(endpoint);
            var requestUri = $"{_baseUri}{endpointPath}";
            if (method == MessageApiMethod.Get)
            {
                requestUri += $"?query={Uri.EscapeDataString(query)}";
            }

            using var request = new HttpRequestMessage(
                method == MessageApiMethod.Get ? HttpMethod.Get : HttpMethod.Post,
                requestUri);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authenticationResult.AccessToken);

            if (method == MessageApiMethod.Post)
            {
                request.Content = new StringContent(query, Encoding.UTF8, "application/json");
            }

            using var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
            var responseContent = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();

            await _callLogger.SaveAsync(
                new MessageApiCallLogEntry(
                    DateTime.Now,
                    method.ToString().ToUpperInvariant(),
                    requestUri,
                    method == MessageApiMethod.Post ? query : null,
                    DateTime.Now,
                    response.StatusCode.ToString(),
                    responseContent),
                cancellationToken).ConfigureAwait(false);

            return ParseResponse(responseContent, endpoint);
        }
        catch (MsalServiceException exception)
        {
            _logService.WriteLog(exception.Message);
            return new MessageApiResponse(null, null, null);
        }
        catch (HttpRequestException exception)
        {
            var endpointUrl = $"{_baseUri}{GetEndpointPath(endpoint)}";
            _logService.WriteLog($"{exception.Message} ({endpointUrl})");
            throw new HttpRequestException(
                $"Error while fetching data from endpoint {endpointUrl}: {exception.Message}",
                exception);
        }
        catch (Exception exception)
        {
            _logService.WriteLog($"{exception.Message} ({_baseUri}{GetEndpointPath(endpoint)})");
            throw;
        }
    }

    private static string GetEndpointPath(MessageApiEndpoint endpoint) =>
        endpoint switch
        {
            MessageApiEndpoint.Formation => "af",
            MessageApiEndpoint.Remboursement => "dr",
            MessageApiEndpoint.Status => "statut",
            _ => throw new ArgumentOutOfRangeException(nameof(endpoint), endpoint, null)
        };

    private static MessageApiResponse ParseResponse(string content, MessageApiEndpoint endpoint)
    {
        using var document = JsonDocument.Parse(content);
        var root = document.RootElement;
        var uidProperty = endpoint == MessageApiEndpoint.Status ? "guid" : "uid";

        return new MessageApiResponse(
            GetPropertyValue(root, uidProperty),
            GetPropertyValue(root, "message"),
            GetPropertyValue(root, "numeroDossier"));
    }

    private static string? GetPropertyValue(JsonElement element, string propertyName) =>
        element.TryGetProperty(propertyName, out var value) && value.ValueKind != JsonValueKind.Null
            ? value.ToString()
            : null;
}
