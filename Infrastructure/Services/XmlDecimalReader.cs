using System.Xml;

namespace EDIImportSOR.Infrastructure.Services;

/// <summary>
/// Lecture sécurisée des valeurs décimales (montants, durées, nombres) d'un noeud XML.
/// Remplace decimal.Parse / decimal.TryParse : une valeur invalide ne lève plus d'exception,
/// elle ajoute un message d'erreur à la liste fournie pour être exploité plus tard dans le traitement
/// (typiquement : alimentation de EdiDossier.Anomalie et non-envoi du dossier à l'API).
/// </summary>
internal static class XmlDecimalReader
{
    /// <summary>
    /// Retourne la valeur décimale du noeud, ou null si le noeud est absent / vide / invalide.
    /// Si la valeur est renseignée mais invalide, un message est ajouté à <paramref name="erreurs"/>.
    /// </summary>
    /// <param name="node">Noeud XML à lire (peut être null).</param>
    /// <param name="erreurs">Liste qui reçoit le message d'erreur (peut être null).</param>
    /// <param name="contexte">Préfixe facultatif du message (ex. : "Stagiaire DUPONT Jean").</param>
    /// <param name="utiliserInnerXml">Lit InnerXml au lieu d'InnerText.</param>
    public static decimal? Lire(XmlNode? node, ICollection<string>? erreurs, string? contexte = null, bool utiliserInnerXml = false)
    {
        var texte = utiliserInnerXml ? node?.InnerXml : node?.InnerText;
        if (node is null || string.IsNullOrWhiteSpace(texte))
        {
            return null;
        }

        // Même normalisation que l'existant : le séparateur décimal "." est converti en ","
        if (decimal.TryParse(texte.Replace(".", ","), out var valeur))
        {
            return valeur;
        }

        var prefixe = string.IsNullOrEmpty(contexte) ? "" : contexte + " : ";
        erreurs?.Add($"{prefixe}la balise <{node.Name}> contient une valeur numérique invalide : '{texte}'.");
        return null;
    }

    /// <summary>
    /// Comme <see cref="Lire"/>, mais retourne <paramref name="defaut"/> si le noeud est absent / vide / invalide.
    /// </summary>
    public static decimal LireOuDefaut(XmlNode? node, ICollection<string>? erreurs, string? contexte = null, decimal defaut = 0, bool utiliserInnerXml = false)
        => Lire(node, erreurs, contexte, utiliserInnerXml) ?? defaut;
}