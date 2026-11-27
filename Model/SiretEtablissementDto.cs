
using EDIImportSOR.Model.Af.Models;
using EDIImportSOR.Model.Contexts.SorAkto;
using EDIImportSOR.Model.Enums;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json.Serialization;

namespace EDIImportSOR.Model;
/// <summary>
/// Classe qui contient les adresses des nouveaux siret et les établissements inactifs trouvés dans un fichier d'import
/// </summary>
public class SiretEtablissementDto
{
    public Dictionary<string, Adresse?> AdressesNouveauxSirets { get; set; } = new Dictionary<string, Adresse?>();
    public List<string> InactifEtablissements { get; set; } = new List<string>();
    public List<string> InactifEtablissementsReferentiel { get; set; } = new List<string>();
    public NatureEtablissementEnum natureEtablissement { get; set; }
}
