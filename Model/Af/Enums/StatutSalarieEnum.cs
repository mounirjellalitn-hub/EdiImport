using System.ComponentModel.DataAnnotations;

namespace EDIImportSOR.Model.Af.Enums;

public enum StatutSalarieEnum
{
    [Display(Name = "Salarié")]
    Salarie = 0,
    [Display(Name = "Salarié saisonnier")]
    Saisonnier = 1,
    [Display(Name = "Salarié porté")]
    Portage = 2,
    [Display(Name = "Salarié permanent")]
    Permanent = 3,
    [Display(Name = "Salarié en arrêt de travail")]
    ArretTravail = 4,
    [Display(Name = "Salarié en activité partielle")]
    ActivitePartielle = 5,
    [Display(Name = "Salarié CUI")]
    Cui = 6,
    [Display(Name = "Salarié contrat de professionnalisation")]
    Cpro = 7,
    [Display(Name = "Salarié contrat d'apprentissage")]
    Capp = 8,
    [Display(Name = "Salarié contrat aidé")]
    ContratAide = 9,
    [Display(Name = "Gérant")]
    Gerant = 10,
    [Display(Name = "Dirigeant non salarié (DNS)")]
    Dirigeant = 11,
    [Display(Name = "Demandeur d'emploi")]
    DemandeurEmploi = 12,
    [Display(Name = "Contrat à Durée Déterminée en insertion")]
    CddInsertion = 13,
    [Display(Name = "Bénévole")]
    Benevole = 14,
    [Display(Name = "Activité partielle de longue durée")]
    ActivitezPartielleLongueDuree = 15
}


