using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class DisFacture
{
    public long Id { get; set; }

    public int IdEtatFacture { get; set; }

    public string Reference { get; set; } = null!;

    public DateTime DateFacture { get; set; }

    public DateTime DateReceptionFacture { get; set; }

    public string? ReferenceAvoir { get; set; }

    public DateTime? DateReceptionAvoir { get; set; }

    public DateTime? DateAvoir { get; set; }

    public int? IdOfEtablissement { get; set; }

    public int? IdAdhEtablissement { get; set; }

    public int? IdTieEntiteTiers { get; set; }

    public int? IdTransaction { get; set; }

    public int? IdContact { get; set; }

    public int? IdAdresse { get; set; }

    public int? IdModerglt { get; set; }

    public string? OrdreCheque { get; set; }

    public int? IdRibBenef { get; set; }

    public decimal? MontantHt { get; set; }

    public decimal? MontantTtc { get; set; }

    public decimal? MontantAvoirHt { get; set; }

    public decimal? MontantAvoirTtc { get; set; }

    public string CodeUtilisateurCreation { get; set; } = null!;

    public string CodeUtilisateurModification { get; set; } = null!;

    public DateTime DateModification { get; set; }

    public DateTime DateCreation { get; set; }

    public int IdOrgSiteInitiateur { get; set; }

    public int IdOrgSiteAffecte { get; set; }

    public string? Commentaire { get; set; }

    public string? CommentaireExtranet { get; set; }

    public int? IdSource { get; set; }

    public int? IdIndividu { get; set; }

    public string? IdSuiviPar { get; set; }

    public int? IdTransactionCourrier { get; set; }

    public string? IdWeb { get; set; }

    public int? IdTypeFacture { get; set; }

    public long? IdFactureLiee { get; set; }

    public bool? NonPriseEnChargeAcompte { get; set; }

    public long? IdMouvementDetail { get; set; }

    public int? IdAcompte { get; set; }

    public string? IbanGuh { get; set; }

    public string? CompteBancaireSpecifique { get; set; }

    public virtual ICollection<DisDemandeRemboursementFacture> DisDemandeRemboursementFactures { get; set; } = new List<DisDemandeRemboursementFacture>();

    public virtual ICollection<DisDemandeRemboursementFrai> DisDemandeRemboursementFrais { get; set; } = new List<DisDemandeRemboursementFrai>();

    public virtual ICollection<DisFactureDossierChiffrage> DisFactureDossierChiffrages { get; set; } = new List<DisFactureDossierChiffrage>();

    public virtual ICollection<DisReglement> DisReglements { get; set; } = new List<DisReglement>();

    public virtual AdhEtablissement? IdAdhEtablissementNavigation { get; set; }

    public virtual DisFacture? IdFactureLieeNavigation { get; set; }

    public virtual ICollection<DisFacture> InverseIdFactureLieeNavigation { get; set; } = new List<DisFacture>();
}
