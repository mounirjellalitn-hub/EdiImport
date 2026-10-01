using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class DisReglement
{
    public long Id { get; set; }

    public long? IdPaiement { get; set; }

    public long IdFacture { get; set; }

    public long? IdDossierModule { get; set; }

    public int? IdFinancement { get; set; }

    public int? IdIndividuAdhEtablissement { get; set; }

    public int? IdTransaction { get; set; }

    public int? IdContact { get; set; }

    public int? IdAdresse { get; set; }

    public int? IdModerglt { get; set; }

    public string? OrdreCheque { get; set; }

    public int? IdRibBenef { get; set; }

    public decimal MontantHt { get; set; }

    public decimal MontantTtc { get; set; }

    public string CodeUtilisateurCreation { get; set; } = null!;

    public string CodeUtilisateurModification { get; set; } = null!;

    public DateTime? DateCreation { get; set; }

    public DateTime? DateModification { get; set; }

    public string? TypeBenef { get; set; }

    public int? IdBenef { get; set; }

    public long? IdBudget { get; set; }

    public decimal? TauxTva { get; set; }

    public virtual FinBudget? IdBudgetNavigation { get; set; }

    public virtual DisDossierModule? IdDossierModuleNavigation { get; set; }

    public virtual DisFacture IdFactureNavigation { get; set; } = null!;

    public virtual FinPlanFinancement? IdFinancementNavigation { get; set; }

    public virtual IndIndividuAdhEtablissement? IdIndividuAdhEtablissementNavigation { get; set; }

    public virtual DisPaiement? IdPaiementNavigation { get; set; }
}
