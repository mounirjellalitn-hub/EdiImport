using System.ComponentModel.DataAnnotations;

namespace EDIImportSOR.Model.Enums;

public enum BaseCalculEnum
{
    Quantite = 0,
    Montant = 1,
    QuantiteMntGlobal = 2
}
public enum CertificationQualiopiEnum
{

    [Display(Name = "Certification Action Formation")]
    ActionFormation = 1,
    [Display(Name = "Certification Bilan compétence")]
    BilanCompetence = 2,
    [Display(Name = "Certification VAE")]
    Vae = 3,
    [Display(Name = "Certification Action Formation apprentissage")]
    ActionFormationApprentissage = 4
}
public enum DispositifEnum
{
    [Display(Name = "Contrat de professionnalisation")]
    CPRO = 1,
    [Display(Name = "Contrat d'apprentissage")]
    CAPP = 2,
    [Display(Name = "Reconversion ou promotion par alternance")]
    PROA = 3,
    [Display(Name = "Action de formation")]
    AF = 4,
    [Display(Name = "Congé Individuel")]
    CIND = 5,
    [Display(Name = "CIPI ou CDPI")]
    CXPI = 6,
    // [Display(Name = "Drf")]
    // [IdccFilter("1413", "2378")]
    // DRF = 7,
}
public enum EtatAdministratifEnum
{
    [Display(Name = "Actif")]
    A = 1,
    [Display(Name = "Fermé")]
    F = 2,
    [Display(Name = "Cessé")]
    C = 3,
}
public enum ModeFraisNatureEnum
{

    [Display(Name = "Pédagogique")]
    Pedagogique = 1,

    [Display(Name = "Annexes")]
    Annexe = 2,

}

public enum NatureFraisEnum
{
    [Display(Name = "Pédagogique")]
    Pedagogique = 1,
    [Display(Name = "Hébergement")]
    Hebergement = 2,
    [Display(Name = "Repas")]
    Repas = 3,
    [Display(Name = "Premier équipement")]
    PremierEquipement = 4,
    [Display(Name = "Mobilité internationale")]
    MobiliteInternationale = 5,
    [Display(Name = "Divers (Location, documentation pédagogique, abonnement, annuité amortissement, ...)")]
    Divers = 6,
    [Display(Name = "Majoration Travailleur Handicapé")]
    MajorationTravailleurHandicape = 7,
    [Display(Name = "Coût de jury / Frais de certification CQP")]
    JuryFraisCertification = 8,
    [Display(Name = "Autres frais")]
    Autres = 9,
    [Display(Name = "Livrable OFA")]
    LivrableOfa = 10,
    [Display(Name = "Transport")]
    Transport = 11,
    [Display(Name = "Repérage des acquis")]
    ReperageAcquis = 12,
    [Display(Name = "Évaluation des compétences")]
    EvaluationCompetences = 13,
    [Display(Name = "Evaluation de l'entreprise")]
    EvaluateurEntreprise = 14,
    [Display(Name = "Bilan de positionnement / Evaluation initiale")]
    BilanEvaluationInitiale = 15,
    [Display(Name = "Evaluation intermédiaire ou finale")]
    EvaluationIntermediaireFinale = 16,
    [Display(Name = "Coût de jury / Frais de certification CQP")]
    CoutJuryFraisCertification = 17,
    [Display(Name = "Coût d’ingénierie / Prestation / Frais d’audit")]
    IngenieriePrestationFraisAudit = 18,
    [Display(Name = "Frais de garde")]
    FraisGarde = 19,
    [Display(Name = "Achat Matériel")]
    AchatMateriel = 20,
    [Display(Name = "Frais Formateur")]
    FraisFormateur = 21,
    [Display(Name = "Remuneration")]
    Remuneration = 22


}
public enum NiveauPermissionEnum
{
    Aucun = 0,
    Lecture = 4,
    Ecriture = 6,
    NC = 12
}
public enum NomEtapeEnum
{
    [Display(Name = "Validation Fichier")]
    ValidationFichier = 1,
    [Display(Name = "Creation Xml retour Fichier")]
    CreationLogRetour = 2,
    [Display(Name = "Import Dossier")]
    ImportDossier = 3,
    [Display(Name = "Import DR")]
    ImportDR = 4,
    [Display(Name = "Envoi Log")]
    EnvoiLog = 5
}
public enum ModeEdiEnum
{
    Import = 1,
    Export = 2,    
}
public enum NatureEtablissementEnum
{    
    Adherent = 1,
    OF = 2,
}
public enum SexeEnum
{
    Homme = 1,
    Femme = 2
}
public enum SousNatureFraisEnum
{
    [Display(Name = "Montant CP")]
    MontantCp,
    [Display(Name = "Montant CP")]
    RACMontantCp,
    [Display(Name = "Coût d'ingénierie /Prestation/Frais d'audit")]
    CoutIngenieriePrestationxFraisAudit,
    [Display(Name = "Rémunération brute chargée")]
    RemunerationBruteChargee,
    [Display(Name = "Bilan de positionnement / Evaluation initiale")]
    BilanDePositionnementEval,
    [Display(Name = "Transport")]
    Transport,
    [Display(Name = "Hébergement")]
    Hebergement,
    [Display(Name = "Frais de garde")]
    FraisDeGarde,
    [Display(Name = "Coût de jury /Frais de certification")]
    CoutDeJuryCertification,
    [Display(Name = "Coûts pédagogiques")]
    CoutsPedagogiques,
    [Display(Name = "Evaluation intermédiaire ou finale")]
    EvaluationIntermediaireOuFinale,
    [Display(Name = "Montant Mises en situation")]
    MontantMisesEnSituation,
    [Display(Name = "Repas")]
    Repas,
    [Display(Name = "Nbre de mois EFT")]
    NombreMoisEFT,
    [Display(Name = "Divers")]
    Divers,
    [Display(Name = "Prestations")]
    Prestations,
    [Display(Name = " Montant phases réflexives")]
    MontantPhasesReflectives,
    [Display(Name = "Montant évaluations")]
    MontantEvaluations,
    [Display(Name = "Accompagnement AFEST")]
    AccompagnementAFEST,
    [Display(Name = "Repérage des acquis, évaluation des compétences. Evaluateur de l'entreprise")]
    ReperageDesAcquisEntreprise,
    [Display(Name = "Repérage des acquis, évaluation des compétences. Evaluateur externe")]
    ReperageDesAcquisExterne,
    [Display(Name = "Coût de jury / Frais de certification CQP")]
    CoutDeJuryCQP,
    [Display(Name = "Livrable OFA")]
    LivrableOFA,
    [Display(Name = "Financement exceptionnel")]
    FinancementExceptionnel,
    [Display(Name = "Accompagnement social DOM-TOM")]
    AccompagnementSocialDomTom,
    [Display(Name = "Coût d'amorçage")]
    CoutAmorcage,
    [Display(Name = "Coût préfectoral")]
    CoutPrefectoral,
    [Display(Name = "Frais de 1er équipement")]
    Frais1erEquipement,
    [Display(Name = "Mobilité internationale")]
    MobiliteInternationale,
    [Display(Name = "Majoration TH (Aménagement des locaux...)")]
    MajorationTH,
    [Display(Name = "FCTUT (fonction tutorale)")]
    FonctionTutorale,
    [Display(Name = "Coût formation tuteur")]
    CoutFormationTuteur,
    [Display(Name = "Frais d'audit")]
    FraisAudit,
    [Display(Name = "Frais annexes divers")]
    FraisAnnexesDivers,
    [Display(Name = "Coût de jury / Frais d'évaluation")]
    CoutDeJuryEval,
    [Display(Name = "Salaires et charges")]
    SalairesEtCharges,
    [Display(Name = "Rémunération totale chargée")]
    RemunerationTotaleChargee,
    [Display(Name = "Frais formateur (salaire)")]
    FraisFormateur,
    [Display(Name = "Frais annexes formateur (transport/hébergement/repas)")]
    FraisAnnexesFormateur,
    [Display(Name = "Frais de certification")]
    FraisDeCertification,
    [Display(Name = "Frais Travailleur handicapé")]
    FraisTravailleurHandicape,
    [Display(Name = "Frais annexes subrogés OF")]
    FraisAnnexesSubroOf,
    [Display(Name = "Coût pédagogique interne ENT")]
    CoutPedagogiqueInterne,
    [Display(Name = "Heures fonction tutorale")]
    HeuresFonctionTutorale,
    [Display(Name = "Allocation de formation")]
    AllocationDeFormation,
    [Display(Name = "Aide Cofinanceurs")]
    AideCofinanceurs,
    [Display(Name = "Aide à l'embauche")]
    AideALEmbauche,
    [Display(Name = "Heures FOAD")]
    HeuresFOAD,
    [Display(Name = "Dépassement forfait (ppro, vae, cpf,…)")]
    DepassementForfait,
    [Display(Name = "Reliquat forfait adhérent")]
    ReliquatForfaitAdh,
    [Display(Name = "Mois fonction tutorale")]
    MoisFonctionTutorale,
    [Display(Name = "Bilan de positionnement")]
    BilanDePositionnement,
    [Display(Name = "Accompagnement")]
    Accompagnement,
    [Display(Name = "Forfait Handicap")]
    ForfaitHandicap,
    [Display(Name = "Heures formation tuteur")]
    HeuresFormationTuteur,
    [Display(Name = "Nombre de mise en situation")]
    NombreMiseEnSituation,
    [Display(Name = "Nombre de phases reflexives")]
    NombrePhasesReflectives,
    [Display(Name = "Nombre d'évaluations")]
    NombreDEvaluation,
    [Display(Name = "OF ARCHIT")]
    OfArchit,
    [Display(Name = "Prime embauche")]
    PrimeEmbauche,
    [Display(Name = "Mobilité DROM")]
    MobiliteDROM,
    [Display(Name = "Frais Mobilité Formateur")]
    FraisMobiliteFormateur,
    [Display(Name = "Diag Conception et coordination")]
    DiagConceptionEtCoordination,
    [Display(Name = "Accompagnement VAE")]
    AccompagnementVAE,
    [Display(Name = "Formation tuteur")]
    FormationTuteur,
    [Display(Name = "Formation Formateur AFEST")]
    FormationFormateurAFEST,
    [Display(Name = "Nombre Heures bilan")]
    NbHBilan,
    [Display(Name = "Nombre Heures bilan évaluation")]
    NbHBilanEvaluation,
    [Display(Name = "Montant Achat matériel")]
    MontantAchatMateriel,

}

public enum StatutEnum
{
    [Display(Name = "En cours de saisie adhérent")]
    SaisieAdherent = 1,

    [Display(Name = "En cours de transmission")]
    EnCoursDeTransmission = 2,

    [Display(Name = "Archivé")]
    Archive = 3,

    [Display(Name = "En cours de saisie Prestataire")]
    SaisiePrestataire = 4,

    [Display(Name = "A reprendre par l'adhérent")]
    AReprendreAdherent = 5,

    [Display(Name = "Refusé par l'adhérent")]
    RefusAdherent = 6,

    [Display(Name = "Reprise de la pré-saisie par l'adhérent")]
    RepriseAdherent = 7
}
public enum StatutEtapeEnum
{
    [Display(Name = "Completed")]
    Completed = 1,

    [Display(Name = "Failed")]
    Failed = 2
}
public enum TypeDemandeEnum
{
    [Display(Name = "Demande pour création d'un dossier de formation pour PEC")]
    DossierFormation = 1,
    [Display(Name = "Demande de réservation de fonds en lien avec un dispositif (Pré-saisie d'une demande)")]
    ReservationFonds = 2,
}
public enum TypeEntrepriseEnum
{
    [Display(Name = "Inconnu")]
    Inconnu = 0,
    [Display(Name = "Adherent")]
    Adherent = 1,
    [Display(Name = "Prestataire")]
    Prestataire = 2,
    [Display(Name = "Partenaire")]
    Tiers = 3,
}
public enum TypePublicEnum
{
    [Display(Name = "Permanent")]
    Permanent = 1,

    [Display(Name = "Intérimaire")]
    Interimaire = 2
}
public enum TypeFluxEnum
{
    EXPORT = 1,
    EXPORT_REJET = 2
}
public enum TypeFichierEnum
{
    XML = 1,
    DAT = 2,
    ZIP = 3
}
public enum TypeCoutEnum
{
    REMU = 1,
    CP = 2,
    FA = 3,
    FD = 4
}