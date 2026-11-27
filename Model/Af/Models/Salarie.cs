
using EDIImportSOR.Model.Af.Enums;
using EDIImportSOR.Model.Enums;
using System.Text.Json.Serialization;

namespace EDIImportSOR.Model.Af.Models;

public class Salarie
{
    public Salarie() {
        FraisAnnexesSalarie = new List<Frais>();
        FraisPedagogiques = new List<Frais>();
    }
    public string? NomNaissance { get; set; } // 123, 156
    public string? Nom { get; set; } // 124, 
    public string? Prenom { get; set; } // 125, 157
    public DateOnly? DateNaissance { get; set; } // 126
    [JsonIgnore]
    public SexeEnum? SexeE { get; set; } // 127, 158
    public string? Sexe { get {return SexeE != null ? SexeE.ToString() : ""; } }
    public bool? NirTemporaire { get; set; } // 128
    public string? Nir { get; set; } // 129
    public bool? BeneficieReconnaissanceTravailleurHandicape { get; set; } // 130
    public required Adresse Adresse { get; set; } = new Adresse(); // 131, 132, 133, 134, 135
    public string? Email { get; set; } // 136
    public string? Telephone { get; set; } // 137
    [JsonIgnore] 
    public NatureContratEnum? NatureContratE { get; set; } //138
    public string? NatureContrat { get { return NatureContratE != null ? NatureContratE.ToString() : ""; } }
    [JsonIgnore] 
    public CspEnum? CspE { get; set; } //138 bis
    public string? Csp { get { return CspE != null ? CspE.ToString() : ""; } }
    [JsonIgnore] 
    public StatutSalarieEnum? StatutE { get; set; } // 139, 140
    public string? Statut { get { return StatutE != null ? StatutE.ToString() : ""; } }
    [JsonIgnore] 
    public NiveauDiplomeEnum? NiveauFormationE { get; set; } // 141
    public string? NiveauFormation { get { return NiveauFormationE != null ? CspE.ToString() : ""; } }
    public string? NumeroDossierCpf { get; set; } // 142
    public decimal? TauxHoraireBrut { get; set; } // 143
    [JsonIgnore]
    public decimal? TauxHoraireBrutCalcule { get; set; }
    public decimal? PctTauxCharge { get; set; } // 144

    [JsonIgnore]
    public decimal? TotalRemu { get; set; }
    public decimal? Duree { get; set; }
    public decimal? CoefMajoration { get; set; }
    public string? Matricule { get; set; }
    public List<Frais> FraisPedagogiques { get; set; } // 54, 55, 56, 57, 58, 59, 91, 92, 93, 94, 95, 96
    public List<Frais> FraisAnnexesSalarie { get; set; } // 60, 61, 62, 63, 97, 98, 99, 100
    [JsonIgnore]
    public string? Anomalie { get; set; }
}
