
using System.ComponentModel.DataAnnotations;

namespace EDIImportSOR.Model.Af.Enums;

public enum TypeFormationEnum
{
    Interne = 1,
    
    [Display(Name = "Intra-Entreprises")]
    ExterneIntra = 2,
    
    [Display(Name = "Inter-Entreprises")]
    ExterneInter = 7,
    
    Externe = 4,
    
    NonCommunique = 0
}

