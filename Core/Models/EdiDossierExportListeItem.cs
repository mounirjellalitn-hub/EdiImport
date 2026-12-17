namespace EDIImportSOR.Core.Models;

public sealed record EdiDossierExportListeItem(
    string? CodeDossierSor,
    string? RefDossierEtt,
    string? NomFichier,
    DateTime? DateRemboursement,
    string? NumVirement,
    string? TypeDossier,
    string? Siren);
