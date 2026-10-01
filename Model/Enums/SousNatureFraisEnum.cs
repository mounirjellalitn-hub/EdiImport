//using System.ComponentModel.DataAnnotations;


//namespace EDIImportSOR.Model.Enums;

//public enum SousNatureFraisEnum
//{
//    [Display(Name = "Montant CP")]
//    MontantCp,
//    [Display(Name = "Coût d'ingénierie /Prestation/Frais d'audit")]
//    CoutIngenieriePrestationxFraisAudit,
//    [Display(Name = "Rémunération brute chargée")]
//    RemunerationBruteChargee,
//    [Display(Name = "Bilan de positionnement / Evaluation initiale")]
//    BilanDePositionnementEval,
//    [Display(Name = "Transport")]
//    Transport,
//    [Display(Name = "Hébergement")]
//    Hebergement,
//    [Display(Name = "Frais de garde")]
//    FraisDeGarde,
//    [Display(Name = "Coût de jury /Frais de certification")]
//    CoutDeJuryCertification,
//    [Display(Name = "Coûts pédagogiques")]
//    CoutsPedagogiques,
//    [Display(Name = "Evaluation intermédiaire ou finale")]
//    EvaluationIntermediaireOuFinale,
//    [Display(Name = "Montant Mises en situation")]
//    MontantMisesEnSituation,
//    [Display(Name = "Repas")]
//    Repas,
//    [Display(Name = "Nbre de mois EFT")]
//    NombreMoisEFT,
//    [Display(Name = "Divers")]
//    Divers,
//    [Display(Name = "Prestations")]
//    Prestations,
//    [Display(Name = " Montant phases réflexives")]
//    MontantPhasesReflectives,
//    [Display(Name = "Montant évaluations")]
//    MontantEvaluations,
//    [Display(Name = "Accompagnement AFEST")]
//    AccompagnementAFEST,
//    [Display(Name = "Repérage des acquis, évaluation des compétences. Evaluateur de l'entreprise")]
//    ReperageDesAcquisEntreprise,
//    [Display(Name = "Repérage des acquis, évaluation des compétences. Evaluateur externe")]
//    ReperageDesAcquisExterne,
//    [Display(Name = "Coût de jury / Frais de certification CQP")]
//    CoutDeJuryCQP,
//    [Display(Name = "Livrable OFA")]
//    LivrableOFA,
//    [Display(Name = "Financement exceptionnel")]
//    FinancementExceptionnel,
//    [Display(Name = "Accompagnement social DOM-TOM")]
//    AccompagnementSocialDomTom,
//    [Display(Name = "Coût d'amorçage")]
//    CoutAmorcage,
//    [Display(Name = "Coût préfectoral")]
//    CoutPrefectoral,
//    [Display(Name = "Frais de 1er équipement")]
//    Frais1erEquipement,
//    [Display(Name = "Mobilité internationale")]
//    MobiliteInternationale,
//    [Display(Name = "Majoration TH (Aménagement des locaux...)")]
//    MajorationTH,
//    [Display(Name = "FCTUT (fonction tutorale)")]
//    FonctionTutorale,
//    [Display(Name = "Coût formation tuteur")]
//    CoutFormationTuteur,
//    [Display(Name = "Frais d'audit")]
//    FraisAudit,
//    [Display(Name = "Frais annexes divers")]
//    FraisAnnexesDivers,
//    [Display(Name = "Coût de jury / Frais d'évaluation")]
//    CoutDeJuryEval,
//    [Display(Name = "Salaires et charges")]
//    SalairesEtCharges,
//    [Display(Name = "Rémunération totale chargée")]
//    RemunerationTotaleChargee,
//    [Display(Name = "Frais formateur (salaire)")]
//    FraisFormateur,
//    [Display(Name = "Frais annexes formateur (transport/hébergement/repas)")]
//    FraisAnnexesFormateur,
//    [Display(Name = "Frais de certification")]
//    FraisDeCertification,
//    [Display(Name = "Frais Travailleur handicapé")]
//    FraisTravailleurHandicape,
//    [Display(Name = "Frais annexes subrogés OF")]
//    FraisAnnexesSubroOf,
//    [Display(Name = "Coût pédagogique interne ENT")]
//    CoutPedagogiqueInterne,
//    [Display(Name = "Heures fonction tutorale")]
//    HeuresFonctionTutorale,
//    [Display(Name = "Allocation de formation")]
//    AllocationDeFormation,
//    [Display(Name = "Aide Cofinanceurs")]
//    AideCofinanceurs,
//    [Display(Name = "Aide à l'embauche")]
//    AideALEmbauche,
//    [Display(Name = "Heures FOAD")]
//    HeuresFOAD,
//    [Display(Name = "Dépassement forfait (ppro, vae, cpf,…)")]
//    DepassementForfait,
//    [Display(Name = "Reliquat forfait adhérent")]
//    ReliquatForfaitAdh,
//    [Display(Name = "Mois fonction tutorale")]
//    MoisFonctionTutorale,
//    [Display(Name = "Bilan de positionnement")]
//    BilanDePositionnement,
//    [Display(Name = "Accompagnement")]
//    Accompagnement,
//    [Display(Name = "Forfait Handicap")]
//    ForfaitHandicap,
//    [Display(Name = "Heures formation tuteur")]
//    HeuresFormationTuteur,
//    [Display(Name = "Nombre de mise en situation")]
//    NombreMiseEnSituation,
//    [Display(Name = "Nombre de phases reflexives")]
//    NombrePhasesReflectives,
//    [Display(Name = "Nombre d'évaluations")]
//    NombreDEvaluation,
//    [Display(Name = "OF ARCHIT")]
//    OfArchit,
//    [Display(Name = "Prime embauche")]
//    PrimeEmbauche,
//    [Display(Name = "Mobilité DROM")]
//    MobiliteDROM,
//    [Display(Name = "Frais Mobilité Formateur")]
//    FraisMobiliteFormateur,
//    [Display(Name = "Diag Conception et coordination")]
//    DiagConceptionEtCoordination,
//    [Display(Name = "Accompagnement VAE")]
//    AccompagnementVAE,
//    [Display(Name = "Formation tuteur")]
//    FormationTuteur,
//    [Display(Name = "Formation Formateur AFEST")]
//    FormationFormateurAFEST,
//    [Display(Name = "Nombre Heures bilan")]
//    NbHBilan,
//    [Display(Name = "Nombre Heures bilan évaluation")]
//    NbHBilanEvaluation,
//    [Display(Name = "Montant Achat matériel")]
//    MontantAchatMateriel,

//}
