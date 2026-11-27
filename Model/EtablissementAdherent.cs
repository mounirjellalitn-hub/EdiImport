using EDIImportSOR.Model.Enums;
using EDIImportSOR.Model.Lov;
using EDIImportSOR.Model.ValueObjects;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace EDIImportSOR.Model;

public class EtablissementAdherent
{
    [NotMapped]
    [JsonIgnore]
    public TypeEntrepriseEnum TypeEntrepriseE => TypeEntrepriseEnum.Adherent;
    [NotMapped]
    public string TypeEntreprise => TypeEntrepriseEnum.Adherent.ToString();
    public required Siret Siret { get; set; }
    public required string Denomination { get; set; }
    public required Adresse Adresse { get; set; } = new Adresse();
    public Naf? Naf { get; set; }
    public Idcc? Idcc { get; set; }
    [JsonIgnore]
    public EtatAdministratifEnum EtatAdministratifE { get; set; }
    public string? EtatAdministratif { get { return EtatAdministratifE.ToString(); } }
    public bool EstEtablissementSiege { get; set; }
    [JsonIgnore]
    public bool EstInactif { get; set; }
}
