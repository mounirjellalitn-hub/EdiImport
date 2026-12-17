namespace EDIImportSOR.Core.Models;

public sealed record EdiDossierFiltre(
    string? Ett,
    string? CodeDossierSor,
    string? RefEttDossier,
    string? TypeDossier,
    string? Anomalie,
    string? NomFichier,
    bool? Rejete,
    DateTime? DateImportDebut,
    DateTime? DateImportFin);
