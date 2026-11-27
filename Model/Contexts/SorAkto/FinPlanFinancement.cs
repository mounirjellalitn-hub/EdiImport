using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class FinPlanFinancement
{
    public int Id { get; set; }

    public int? IdOperation { get; set; }

    public int? IdTypeCout { get; set; }

    public int? IdEnveloppe { get; set; }

    public int? IdTypeBudget { get; set; }

    public string? IdBaseCalcul { get; set; }

    public string? IdChoixCalcul { get; set; }

    public int? Ordre { get; set; }

    public int? OrdreCout { get; set; }

    public decimal? PourcentagePlafond { get; set; }

    public decimal? MontantPlafond { get; set; }

    public bool? Solde { get; set; }

    public bool Actif { get; set; }

    public DateTime DateActif { get; set; }

    public string? Commentaire { get; set; }

    public string CodeUtilisateurCreation { get; set; } = null!;

    public string CodeUtilisateurModification { get; set; } = null!;

    public DateTime DateCreation { get; set; }

    public DateTime DateModification { get; set; }

    public int? AnneeFiscale { get; set; }

    public long? IdBudget { get; set; }

    public virtual ICollection<DisFactureDossierChiffrage> DisFactureDossierChiffrages { get; set; } = new List<DisFactureDossierChiffrage>();

    public virtual ICollection<DisReglement> DisReglements { get; set; } = new List<DisReglement>();

    public virtual FinBudget? IdBudgetNavigation { get; set; }

    public virtual FinEnveloppe? IdEnveloppeNavigation { get; set; }

    public virtual RefTypeBudget? IdTypeBudgetNavigation { get; set; }
}
