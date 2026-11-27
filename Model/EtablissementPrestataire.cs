using EDIImportSOR.Model.Enums;
using EDIImportSOR.Model.ValueObjects;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace EDIImportSOR.Model;

public class EtablissementPrestataire
{
    [NotMapped]
    [JsonIgnore]
    public TypeEntrepriseEnum TypeEntrepriseE => TypeEntrepriseEnum.Prestataire;
    [NotMapped]
    public string TypeEntreprise => TypeEntrepriseEnum.Prestataire.ToString();
    public required Siret Siret { get; set; }
    public required string Denomination { get; set; }
    public required Adresse Adresse { get; set; } = new Adresse();
    // IMPROVEMENT : Le Nda est un tableau d'objet avec une valeur et CertificationQualiopiEnum[]
    [JsonIgnore]
    public string? Nda { get; set; }
    [JsonIgnore]
    public string? Uai { get; set; }
    // public CertificationQualiopiEnum[] CertificationQualiopi { get; set; } = [];
    [JsonIgnore]
    public CertificationQualiopiEnum[] CertificationQualiopi
    {
        get => _certificationQualiopiStrings?
                  .Select(s => Enum.TryParse<CertificationQualiopiEnum>(s, true, out var v) ? v : default)
                  .Where(v => !EqualityComparer<CertificationQualiopiEnum>.Default.Equals(v, default))
                  .ToArray()
               ?? new List<CertificationQualiopiEnum>().ToArray();

        set => _certificationQualiopiStrings = value?.Select(v => v.ToString()).ToArray() ?? new List<string>().ToArray();
    }

    private string[] _certificationQualiopiStrings = [];
    [JsonIgnore]
    public EtatAdministratifEnum EtatAdministratifE { get; set; }
    public string? EtatAdministratif { get { return EtatAdministratifE.ToString(); } }
    [JsonIgnore]
    public bool? EstEtablissementSiege { get; set; }
    [JsonIgnore]
    public bool? EstInactifEtPrincipalInactif { get; set; }
}

// IMPROVEMENT : Prochaine version de Nda
public class Nda
{
    public required string Valeur { get; set; }
    [JsonIgnore]
    public CertificationQualiopiEnum[] CertificationQualiopi { get; set; } = [];
}
