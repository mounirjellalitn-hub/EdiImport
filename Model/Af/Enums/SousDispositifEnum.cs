using System.ComponentModel.DataAnnotations;
namespace EDIImportSOR.Model.Af.Enums;

public enum SousDispositifEnum
{
    [Display(Name = "Bilan de compétences")]
    BilanCompetences = 0,
    [Display(Name = "Validation des acquis d’expérience")]
    ValidationAcquisExperiences = 1,
    [Display(Name = "Abondement CPF")]
    AbondementCpf = 2,
    [Display(Name = "Tuteur / Maître d’apprentissage")]
    TuteurMAitreApprentissage = 3,
    [Display(Name = "Cléa")]
    CleaSocleCompetence = 4,
    [Display(Name = "Plan de développement des compétences")]
    PDC = 5,
    [Display(Name = "Action standard ")]
    ActionStandard = 6,
    [Display(Name = "FNE")]
    Fne = 7,
    [Display(Name = "FSE")]
    Fse = 8,
    [Display(Name = "PIC IAE")]
    PicIae = 9,
    [Display(Name = "AfFpe")]
    AfFpe = 10
}
 