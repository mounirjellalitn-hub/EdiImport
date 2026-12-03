using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Models;
using EDIImportSOR.Model;
using EDIImportSOR.Model.Contexts.EdiImport;
using Microsoft.EntityFrameworkCore;

namespace EDIImportSOR.Infrastructure.Persistence;

public sealed class EfMessageApiCallLogger : IMessageApiCallLogger
{
    private readonly ImportEdiContext _context;

    public EfMessageApiCallLogger(ImportEdiContext context)
    {
        _context = context;
    }

    public async Task SaveAsync(
        MessageApiCallLogEntry entry,
        CancellationToken cancellationToken = default)
    {
        _context.Add(new HttpApiCall
        {
            RequestDate = entry.RequestDate,
            RequestMethod = entry.RequestMethod,
            RequestUri = entry.RequestUri,
            RequestContent = entry.RequestContent,
            ResponseDate = entry.ResponseDate,
            ResponseStatusCode = entry.ResponseStatusCode,
            ResponseContent = entry.ResponseContent
        });

        await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
