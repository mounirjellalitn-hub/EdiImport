using System.ComponentModel.DataAnnotations;

namespace EDIImportSOR.Model.Af.Enums;

public enum ResteChargeContributionEnum
{
    [Display(Name = "Investissement")]
    Investissement = 1,
    [Display(Name = "FPE")]
    FPE = 2,
    [Display(Name = "FPE 10% CDII")]
    FPE10PourcentCDII = 3
}