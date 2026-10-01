namespace EDIImportSOR.Core.Models;

public sealed record MessageApiResponse(
    string? Uid,
    string? Message,
    string? NumeroDossier);
