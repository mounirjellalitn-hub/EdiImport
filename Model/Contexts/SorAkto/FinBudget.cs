using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class FinBudget
{
    public long Id { get; set; }

    public int IdTypeBudget { get; set; }

    public int IdPere { get; set; }

    public string TypePere { get; set; } = null!;

    public int IdTailleEntreprise { get; set; }

    public int AnneeFiscale { get; set; }

    public decimal? TotalEngageRessource { get; set; }

    public decimal? TotalEngageEmploi { get; set; }

    public decimal? TotalReelRessource { get; set; }

    public decimal? TotalReelEmploi { get; set; }

    public bool Actif { get; set; }

    public DateTime DateActif { get; set; }

    public string? Commentaire { get; set; }

    public string CodeUtilisateurCreation { get; set; } = null!;

    public string CodeUtilisateurModification { get; set; } = null!;

    public DateTime DateCreation { get; set; }

    public DateTime DateModification { get; set; }

    public decimal? MontantDu { get; set; }

    public decimal? TauxApplique { get; set; }

    public decimal? AutorisationDecouvertReelle { get; set; }

    public decimal? AutorisationDecouvertEngagee { get; set; }

    public int? IdEnveloppeControle { get; set; }

    public decimal? PlafondAutorise { get; set; }

    public long? IdBudgetControle { get; set; }

    public decimal? MontantDuAutre { get; set; }

    public decimal? MontantDuCalcule { get; set; }

    public virtual ICollection<DisFactureDossierChiffrage> DisFactureDossierChiffrages { get; set; } = new List<DisFactureDossierChiffrage>();

    public virtual ICollection<DisReglement> DisReglements { get; set; } = new List<DisReglement>();

    public virtual ICollection<FinPlanFinancement> FinPlanFinancements { get; set; } = new List<FinPlanFinancement>();

    public virtual FinEnveloppe? IdEnveloppeControleNavigation { get; set; }

    public virtual RefTypeBudget IdTypeBudgetNavigation { get; set; } = null!;
}
