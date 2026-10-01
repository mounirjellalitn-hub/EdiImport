using System.ComponentModel.DataAnnotations;

namespace EDIImportSOR.Model.Af.Enums;

public enum NatureContratEnum
{
    [Display(Name = "Contrat à Durée Déterminée")]
    Cdd = 0,
    [Display(Name = "Contrat à Durée Déterminée insertion")]
    CddInsertion = 1,
    [Display(Name = "Contrat à Durée Indéterminée")]
    Cdi = 2,
    [Display(Name = "Contrat à Durée Indéterminée Intérimaire")]
    TravailTemporaireCdi = 4, // Public Intérimaire uniquement
    [Display(Name = "Contrat Travail Temporaire")]
    TravailTemporaire = 3, // Public Intérimaire uniquement
}