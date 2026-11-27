using System.ComponentModel.DataAnnotations;

namespace EDIImportSOR.Model.Af.Enums;

public enum ObjectifPrestataireEnum
{
    [Display(Name = "(Re)Mobilisation, aide à l'élaboration d'un projet professionnel")]
    MobilisationRemobiliationAideProjetProfessionnel = 0,
    [Display(Name = "Certification")]
    Certification = 1,
    [Display(Name = "Création d’entreprise")]
    CreationEntreprise = 2,
    [Display(Name = "Perfectionnement, élargissement des compétences")]
    DeveloppementCompetencesProfessionnelles = 3,
    [Display(Name = "Professionnalisation")]
    Professionnalisation = 4,
    [Display(Name = "Remise à niveau, maîtrise des savoirs de base, initiation")]
    RemiseNiveauSavoirsBaseInitiation = 5,
}
