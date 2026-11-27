using Org.BouncyCastle.Bcpg;

namespace EDIImportSOR.Model.ValueObjects;

public partial class Siret(string valeur)
{
    public string Valeur { get; set; } = valeur;
    public string Siren { get; set; } = valeur[..9];
    public string Nic { get; set; } = valeur.Substring(9, 5);
}