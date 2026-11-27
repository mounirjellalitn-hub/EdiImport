using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class DisDemandeRemboursementFrai
{
    public long Id { get; set; }

    public string? ReferenceExterne { get; set; }

    public decimal? MontantDemande { get; set; }

    public DateTime? DateDemande { get; set; }

    public string? Libelle { get; set; }

    public int? IdEtablissement { get; set; }

    public bool? Actif { get; set; }

    public DateTime? DateActif { get; set; }

    public string? CodeUtilisateurCreation { get; set; }

    public string? CodeUtilisateurModification { get; set; }

    public DateTime? DateModification { get; set; }

    public DateTime? DateCreation { get; set; }

    public long? IdFacture { get; set; }

    public long? IdLot { get; set; }

    public int? IdEtatDemandeRemboursementFrais { get; set; }

    public int? IdOrgSiteInitiateur { get; set; }

    public int? IdOrgSiteAffecte { get; set; }

    public string? Reference { get; set; }

    public int? IdTransaction { get; set; }

    public string? Commentaire { get; set; }

    public string? CommentaireExtranet { get; set; }

    public int? IdNatureDemandeRemboursementFrais { get; set; }

    public decimal? MontantTtc { get; set; }

    public int? IdSource { get; set; }

    public virtual ICollection<DisDemandeRemboursementFacture> DisDemandeRemboursementFactures { get; set; } = new List<DisDemandeRemboursementFacture>();

    public virtual ICollection<DisDemandeRemboursementFraisAttestation> DisDemandeRemboursementFraisAttestations { get; set; } = new List<DisDemandeRemboursementFraisAttestation>();

    public virtual ICollection<DisDossierDemandeRemboursementFrai> DisDossierDemandeRemboursementFrais { get; set; } = new List<DisDossierDemandeRemboursementFrai>();

    public virtual AdhEtablissement? IdEtablissementNavigation { get; set; }

    public virtual DisFacture? IdFactureNavigation { get; set; }
}
