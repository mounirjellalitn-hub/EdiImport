namespace EDIImportSOR.Core.Models;

/// <summary>Nombre réel de dossiers AF et PRO importés par chemin SFTP.</summary>
public sealed record StatistiqueDossierParChemin(
    string Libelle,
    int NombreAf,
    int NombrePro,
    int NombreRejets);
