using EDIImportSOR.Core.Models;

namespace EDIImportSOR.Core.Interfaces;

public interface IMessageApiCallLogger
{
    Task SaveAsync(MessageApiCallLogEntry entry, CancellationToken cancellationToken = default);
}
