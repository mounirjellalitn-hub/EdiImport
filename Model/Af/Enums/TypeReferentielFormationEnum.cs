using System.ComponentModel.DataAnnotations;


namespace EDIImportSOR.Model.Af.Enums;

public enum TypeReferentielFormationEnum
{
    [Display(Name = "RNCP")]
    Rncp = 1,
    [Display(Name = "Formacode")]
    Formacode = 2
}
