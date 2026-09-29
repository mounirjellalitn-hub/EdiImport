namespace EDIImportSOR.Core.Models;

public sealed record MessageApiCallLogEntry(
    DateTime RequestDate,
    string RequestMethod,
    string RequestUri,
    string? RequestContent,
    DateTime ResponseDate,
    string ResponseStatusCode,
    string ResponseContent);
