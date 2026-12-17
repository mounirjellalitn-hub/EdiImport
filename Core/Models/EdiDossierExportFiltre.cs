namespace EDIImportSOR.Core.Models;

public sealed record EdiDossierExportFiltre(
    string? CodeDossierSor,
    string? RefDossierEtt,
    string? NomFichier,
    DateTime? DateRemboursementDebut,
    DateTime? DateRemboursementFin,
    string? NumVirement,
    string? TypeDossier,
    string? Siren);
