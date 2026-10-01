using System.ComponentModel.DataAnnotations;

namespace EDIImportSOR.Model.Af.Enums;

public enum ModalitePedagogiqueEnum
{

    [Display(Name = "Présentielle")]
    Presentielle = 0,

    [Display(Name = "Mixte")]
    Mixte = 1,

    [Display(Name = "A distance (présence d’un formateur)")]
    Distance = 2,

    [Display(Name = "FOAD (e-learning sans formateur)")]
    Foad = 3,

    [Display(Name = "AFEST")]
    Afest = 4,


}
