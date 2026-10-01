using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class FinEnveloppe
{
    public int Id { get; set; }

    public int IdTypeEnveloppe { get; set; }

    public int? IdOrgSite { get; set; }

    public int AnneeFiscale { get; set; }

    public string Libelle { get; set; } = null!;

    public decimal? TotalEngageRessource { get; set; }

    public decimal? TotalEngageEmploi { get; set; }

    public decimal? TotalReelRessource { get; set; }

    public decimal? TotalReelEmploi { get; set; }

    public DateTime DateDebut { get; set; }

    public DateTime DateFin { get; set; }

    public bool Actif { get; set; }

    public DateTime DateActif { get; set; }

    public string? Commentaire { get; set; }

    public string CodeUtilisateurCreation { get; set; } = null!;

    public string CodeUtilisateurModification { get; set; } = null!;

    public DateTime DateCreation { get; set; }

    public DateTime DateModification { get; set; }

    public int? IdTailleEntreprise { get; set; }

    public string? CodeType { get; set; }

    public int? IdBrancheSecteur { get; set; }

    public int? IdBranche { get; set; }

    public DateTime? DateDebutPaiement { get; set; }

    public DateTime? DateFinPaiement { get; set; }

    public bool TraitementSpecifique { get; set; }

    public int? IdPere { get; set; }

    public bool ControleNiveauPere { get; set; }

    public decimal? TauxAutoriseEngage { get; set; }

    public decimal? TauxAutoriseReel { get; set; }

    public virtual ICollection<FinBudget> FinBudgets { get; set; } = new List<FinBudget>();

    public virtual ICollection<FinPlanFinancement> FinPlanFinancements { get; set; } = new List<FinPlanFinancement>();

    public virtual FinEnveloppe? IdPereNavigation { get; set; }

    public virtual RefTypeEnveloppe IdTypeEnveloppeNavigation { get; set; } = null!;

    public virtual ICollection<FinEnveloppe> InverseIdPereNavigation { get; set; } = new List<FinEnveloppe>();
}
