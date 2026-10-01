using System.ComponentModel.DataAnnotations;

namespace EDIImportSOR.Model.Af.Enums;

public enum TypeSanctionEnum
{
    [Display(Name = "Attestation de stage")]
    AttestationStage = 0,
    [Display(Name = "Certification enregistrée au RNCP (Hors CQP)")]
    Rncp = 1,
    [Display(Name = "Certificat de qualification professionnelle (CQP)")]
    Cqp = 2,
    [Display(Name = "Certificat de compétence professionnel (Bloc de compétences)")]
    BlocCompetences = 3,
    [Display(Name = "Certification inscrite au sein du répertoire spécifique")]
    Rs = 4,
}
