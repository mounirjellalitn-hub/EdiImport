using EDIImportSOR.Core.Models;

namespace EDIImportSOR.Core.Interfaces;

public interface IMessageApiClient
{
    Task<MessageApiResponse> CallAsync(
        string query,
        MessageApiEndpoint endpoint,
        MessageApiMethod method,
        CancellationToken cancellationToken = default);
}
