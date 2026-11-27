using System.ComponentModel.DataAnnotations;

namespace EDIImportSOR.Model.Af.Enums;

public enum ObjectifFormationEnum
{
    [Display(Name = "Acquisition de compétences préalable à l’emploi")]
    AcquisitionCompetencesPrealableEmploi = 0,
    [Display(Name = "Adaptation au poste / maintien dans l’emploi")]
    AdaptationMaintienEmploi = 1,
    [Display(Name = "Appui à la création / reprise d’entreprise")]
    CreationRepriseEntreprise = 2,
    [Display(Name = "Autres")]
    Autres = 3,
    [Display(Name = "Compétences clés, illettrisme, savoirs de base")]
    CompetencesClesIlletrisementSavoirsBase = 4,
    [Display(Name = "Développement des compétences professionnelles des salariés")]
    DeveloppementCompetencesProfessionnelles = 5,
    [Display(Name = "Formations qualifiantes / certifiantes au service du retour à l’emploi")]
    FormationsQualifiantesCertifiantes = 6,
    [Display(Name = "Mobilisation, remobilisation, aide à l'élaboration d'un projet professionnel")]
    MobilisationRemobiliationAideProjetProfessionnel = 7,
    [Display(Name = "Préparation à l’accès à la qualification")]
    PreparationAccesQualification = 8,
    [Display(Name = "Reconversion")]
    Reconversion = 9
}