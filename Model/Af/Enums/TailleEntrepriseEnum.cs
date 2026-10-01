using System.ComponentModel.DataAnnotations;

namespace EDIImportSOR.Model.Af.Enums;

public enum TailleEntrepriseEnum
{
    [Display(Name = "Petite entreprise")]
    PE = 1,

    [Display(Name = "Moyenne entreprise")]
    ME = 2,

    [Display(Name = "Grande entreprise")]
    GE = 3
}

