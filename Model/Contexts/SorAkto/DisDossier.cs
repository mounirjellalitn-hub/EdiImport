using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class DisDossier
{
    public long Id { get; set; }

    public int NumVersion { get; set; }

    public string IdExterne { get; set; } = null!;

    public int IdTypeDossier { get; set; }

    public bool VersionCourante { get; set; }

    public string? IdWeb { get; set; }

    public int IdEtat { get; set; }

    public int? IdAdhEtablissementPrincipal { get; set; }

    public int? IdOfEtablissementPrincipal { get; set; }

    public int? IdAdhEtablissementDossier { get; set; }

    public int? IdOfEtablissementDossier { get; set; }

    public int? IdIndividuPrincipal { get; set; }

    public string? IntituleQualification { get; set; }

    public string? LieuFormation { get; set; }

    public string? CodePostalFormation { get; set; }

    public string? LieuSignature { get; set; }

    public DateTime? DateSignature { get; set; }

    public string? NomSignataire { get; set; }

    public string? FonctionSignataire { get; set; }

    public string? Commentaire { get; set; }

    public string CodeUtilisateurCreation { get; set; } = null!;

    public string CodeUtilisateurModification { get; set; } = null!;

    public DateTime DateModification { get; set; }

    public DateTime DateCreation { get; set; }

    public int? NbrOf { get; set; }

    public int IdOrgSiteInitiateur { get; set; }

    public int IdOrgSiteAffecte { get; set; }

    public int? IdFormationInterne { get; set; }

    public int? AttestationEmpFormInterne { get; set; }

    public long? IdDossierModule { get; set; }

    public int? IdSupport { get; set; }

    public string? IdExterneImport { get; set; }

    public DateTime? DatePremierEngagement { get; set; }

    public string? CommentaireExtranet { get; set; }

    public DateTime? DateReception { get; set; }

    public int? IdSource { get; set; }

    public long? IdDossierPrincipal { get; set; }

    public int? NumVersionPrincipal { get; set; }

    public long? IdDossierOrigine { get; set; }

    public int? NumVersionOrigine { get; set; }

    public int? Compteur { get; set; }

    public string? IdOrgUtilisateurGestionnaire { get; set; }

    public int? IdLotTraitementEnMasse { get; set; }

    public string? NumArchivage { get; set; }

    public bool? DossierAnticipeChiffrageAuto { get; set; }

    public long? IdCommission { get; set; }

    public DateTime? DateDebutModule { get; set; }

    public DateTime? DateFinModule { get; set; }

    public int? DateReceptionAnnee { get; set; }

    public int? DateDebutModuleAnnee { get; set; }

    public int? IdRefTypeAction { get; set; }

    public virtual ICollection<DisDossierDemandeRemboursementFrai> DisDossierDemandeRemboursementFrais { get; set; } = new List<DisDossierDemandeRemboursementFrai>();

    public virtual ICollection<DisDossierModule> DisDossierModules { get; set; } = new List<DisDossierModule>();

    public virtual ICollection<DisDossierStagiaire> DisDossierStagiaires { get; set; } = new List<DisDossierStagiaire>();
    public virtual ICollection<DisDossierEvenementAdministratif> DisDossierEvenementAdministratifs { get; set; } = new List<DisDossierEvenementAdministratif>();

    public virtual DisDossierModule? IdDossierModuleNavigation { get; set; }

    public virtual RefSupport? IdSupportNavigation { get; set; }
}
