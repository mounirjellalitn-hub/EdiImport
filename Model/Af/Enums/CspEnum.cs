using System.ComponentModel.DataAnnotations;

namespace EDIImportSOR.Model.Af.Enums;

public enum CspEnum
{
    [Display(Name = "Agriculteurs exploitants")]
    AgriculteurExploitant = 16,
    [Display(Name = "Artisans, commercants et chefs d'entreprise")]
    ArtisanCommercantChefEntreprise = 17,
    [Display(Name = "Cadres et professions intellectuelles supérieures")]
    Cadre = 18,
    [Display(Name = "Employés")]
    Employe = 5,
    [Display(Name = "Professions Intermédiaires")]
    ProfessionsIntermediaires = 19,
    [Display(Name = "Ouvriers")]
    Ouvrier = 27
}
