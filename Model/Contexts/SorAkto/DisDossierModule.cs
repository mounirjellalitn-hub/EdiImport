using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class DisDossierModule
{
    public long Id { get; set; }

    public long IdDossier { get; set; }

    public int NumVersion { get; set; }

    public int? IdTypeFormation { get; set; }

    public int? IdCategorieAction { get; set; }

    public string? Libelle { get; set; }

    public int? IdSubro { get; set; }

    public int? IdOfStageFormation { get; set; }

    public int? IdOfEtablissement { get; set; }

    public int? IdSanction { get; set; }

    public string? IdFormacode { get; set; }

    public int? IdNiveauFormationActuel { get; set; }

    public int? IdNiveauFormationVise { get; set; }

    public string? IdSpecialiteFormation { get; set; }

    public string? IdSpecialiteFormationDetail { get; set; }

    public int? IdDomaineFormation { get; set; }

    public int? IdTypeQualification { get; set; }

    public string? IdRncp { get; set; }

    public bool? Rncp { get; set; }

    public decimal? CoutFormation { get; set; }

    public bool? Imputable { get; set; }

    public bool? ImputablePp { get; set; }

    public bool? FormationOuverteADistance { get; set; }

    public bool? AccessibleWeb { get; set; }

    public DateTime? DateDebut { get; set; }

    public DateTime? DateFin { get; set; }

    public decimal? DureeHeure { get; set; }

    public bool Principal { get; set; }

    public string CodeUtilisateurCreation { get; set; } = null!;

    public string CodeUtilisateurModification { get; set; } = null!;

    public DateTime DateCreation { get; set; }

    public DateTime DateModification { get; set; }

    public decimal? DureeJour { get; set; }

    public decimal? NbrGroupe { get; set; }

    public decimal? NbrStagiaire { get; set; }

    public int? IdOfEtablissementEnAttente { get; set; }

    public int? IdOfStageFormationEnAttente { get; set; }

    public int? IdIndicateurModule { get; set; }

    public string? Reference { get; set; }

    public int? NumeroModuleDossier { get; set; }

    public int? IdTypePeojet { get; set; }

    public decimal? MontantFaSubroges { get; set; }

    public int? IdTypePrestataire { get; set; }

    public string? CommentairePec { get; set; }

    public int? IdAdresseRealisation { get; set; }

    public int? IdContactReferent { get; set; }

    public string? Commentaire { get; set; }

    public int? IdTypeCertificateur { get; set; }

    public bool? CandidatLibre { get; set; }

    public bool? PassageDiplome { get; set; }

    public int? IdMotivation { get; set; }

    public bool? AllegementParcours { get; set; }

    public bool? AppliquerBareme { get; set; }

    public decimal? MontantMin { get; set; }

    public decimal? MontantMax { get; set; }

    public decimal? TauxHoraireMin { get; set; }

    public decimal? TauxHoraireMax { get; set; }

    public decimal? HeuresTheoriquesMin { get; set; }

    public decimal? HeuresTheoriquesMax { get; set; }

    public decimal? HeuresPratiquesMin { get; set; }

    public decimal? HeuresPratiquesMax { get; set; }

    public string? CodeCpf { get; set; }

    public string? CodePostalLieu { get; set; }

    public string? BureauDistribLieu { get; set; }

    public int? IdTauxTva { get; set; }

    public decimal? NbrKilometre { get; set; }

    public long? IdDossierModuleOrigine { get; set; }

    public string? NomFormateur { get; set; }

    public string? PrenomFormateur { get; set; }

    public string? DatadockStatut { get; set; }

    public DateTime? DatadockDateStatut { get; set; }

    public bool? DatadockReference { get; set; }

    public DateTime? DatadockDateReference { get; set; }

    public bool? DatadockReferencable { get; set; }

    public DateTime? DatadockDateReferencable { get; set; }

    public string? AdresseLieu { get; set; }

    public decimal? MontantSupport { get; set; }

    public decimal? MontantCertification { get; set; }

    public int? DatadockIdReferenceOpca { get; set; }

    public long? IdPere { get; set; }

    public string? CodeDiplome { get; set; }

    public string? UaiOfEtablissementDossier { get; set; }

    public int? IdContexteSpecifique { get; set; }

    public string? CodeRncp { get; set; }

    public decimal? MntMajorationHandicap { get; set; }

    public int? MobiliteInternationale { get; set; }

    public int? MobiliteLieu { get; set; }

    public decimal? CoutMobilite { get; set; }

    public int? NbRepas { get; set; }

    public decimal? CoutRepas { get; set; }

    public int? NbNuite { get; set; }

    public decimal? CoutNuite { get; set; }

    public string? EquipementNature { get; set; }

    public decimal? CoutEquipement { get; set; }

    public decimal? MntDeductionContrat { get; set; }

    public int? IdConditionRealisation { get; set; }

    public string? FormationUaiSite { get; set; }

    public int? IdMotifReduction { get; set; }

    public decimal? CoutPedagogique { get; set; }

    public string? FormationContactNom { get; set; }

    public string? FormationContactPrenom { get; set; }

    public string? FormationContactTelephone { get; set; }

    public string? FormationContactEmail { get; set; }

    public int? PoursuiteFormationSuiteRupture { get; set; }

    public DateTime? ContratDateConclusion { get; set; }

    public string? NumDeclarDossier { get; set; }

    public decimal? MontantNpec { get; set; }

    public string? DatadockCertificationActionDeFormation { get; set; }

    public string? DatadockCertificationBilanDeCompetence { get; set; }

    public string? DatadockCertificationVae { get; set; }

    public string? DatadockCertificationActionDeFormationParApprentissage { get; set; }

    public DateTime? DatadockDateEnCoursActionDeFormation { get; set; }

    public DateTime? DatadockDateEnCoursBilanDeCompetence { get; set; }

    public DateTime? DatadockDateEnCoursVae { get; set; }

    public DateTime? DatadockDateEnCoursActionDeFormationParApprentissage { get; set; }

    public DateTime? DatadockDerniereDatePassageACertifieActionDeFormation { get; set; }

    public DateTime? DatadockDerniereDatePassageACertifieBilanDeCompetence { get; set; }

    public DateTime? DatadockDerniereDatePassageACertifieVae { get; set; }

    public DateTime? DatadockDerniereDatePassageACertifieActionDeFormationParApprentissage { get; set; }

    public DateTime? DatadockDerniereDatePassageANonCertifieActionDeFormation { get; set; }

    public DateTime? DatadockDerniereDatePassageANonCertifieBilanDeCompetence { get; set; }

    public DateTime? DatadockDerniereDatePassageANonCertifieVae { get; set; }

    public DateTime? DatadockDerniereDatePassageANonCertifieActionDeFormationParApprentissage { get; set; }

    public DateTime? DateSortieFormation { get; set; }

    public DateTime? DateSignatureNouveauContrat { get; set; }

    public DateTime? DateExecutionNouveauContrat { get; set; }

    public string? SiretEmployeur { get; set; }

    public string? CodeCertifInfo { get; set; }

    public int? IdSousDomaineFormation { get; set; }

    public string? NiveauOuEchelon { get; set; }

    public string? CoefficientHierarchique { get; set; }

    public int? AnneeFormationEntreeContrat { get; set; }

    public bool? MajorationOutremer { get; set; }

    public bool? AttestationConventionSigneeCfa { get; set; }

    public bool? AttestationConventionSigneeEntreprise { get; set; }

    public bool? MandatEmployeur { get; set; }

    public decimal? MontantRqthAnnee1 { get; set; }

    public decimal? MontantRqthAnnee2 { get; set; }

    public decimal? MontantRqthAnnee3 { get; set; }

    public decimal? MontantRqthAnnee4 { get; set; }

    public bool? AttestationConventionSignatureProbante { get; set; }

    public DateTime? DateSignatureConvention { get; set; }

    public bool? BypassEcheanceSolde { get; set; }

    public bool? AttestationConventionConformeJson { get; set; }

    public int? IdNatureModule { get; set; }

    public decimal? MobiliteDrom { get; set; }

    public bool? DatadockDesactive { get; set; }

    public DateTime? DatadockDateDesactive { get; set; }

    public decimal? DureeFoad { get; set; }

    public int? IdTypeCritere { get; set; }

    public decimal? DontCoutMobiliteForfaitObligatoire { get; set; }

    public decimal? DontCoutMobiliteForfaitFacultatif { get; set; }

    public bool? PublicPrioritaire { get; set; }

    public decimal? ParticipationObligatoireEmployeur { get; set; }

    public decimal? MontantAChargeEmployeur { get; set; }

    public int? NombreHeuresEnDistanciel { get; set; }

    public decimal? RatioHeuresEnDistanciel { get; set; }

    public string? CodePrestaCollective { get; set; }

    public string? IdsCadreModule { get; set; }

    public virtual ICollection<DisAttestation> DisAttestations { get; set; } = new List<DisAttestation>();

    public virtual ICollection<DisDemandeRemboursementFraisAttestation> DisDemandeRemboursementFraisAttestations { get; set; } = new List<DisDemandeRemboursementFraisAttestation>();

    public virtual DisDossier DisDossier { get; set; } = null!;

    public virtual ICollection<DisDossierDemandeRemboursementFrai> DisDossierDemandeRemboursementFrais { get; set; } = new List<DisDossierDemandeRemboursementFrai>();

    public virtual ICollection<DisDossier> DisDossiers { get; set; } = new List<DisDossier>();

    public virtual ICollection<DisFactureDossierChiffrage> DisFactureDossierChiffrages { get; set; } = new List<DisFactureDossierChiffrage>();

    public virtual ICollection<DisReglement> DisReglements { get; set; } = new List<DisReglement>();
    public virtual ICollection<DisDossierChiffrageDuree> DisDossierChiffrageDurees { get; set; } = new List<DisDossierChiffrageDuree>();

    public virtual ICollection<DisDossierChiffrage> DisDossierChiffrages { get; set; } = new List<DisDossierChiffrage>();

    public virtual OfEtablissement? IdOfEtablissementNavigation { get; set; }

    public virtual RefTauxTva? IdTauxTvaNavigation { get; set; }
}
