namespace EDIImportSOR.Core.Models;

public sealed record EdiDossierListeItem(
    string? Ett,
    string? CodeDossierSor,
    string? RefEttDossier,
    string TypeDossier,
    string? Anomalie,
    string? NomFichier,
    DateTime? DateCreation);
