namespace EDIImportSOR.Core.Models;

public sealed record FichierEnAttente(
    string? Ett,
    string? NomFichier,
    int NombreDossiersAf,
    int NombreDossiersPro,
    long? TailleFichier,
    DateTime? DateModificationFichier,
    bool IndErreurLecture);
