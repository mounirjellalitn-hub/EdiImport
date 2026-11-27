using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class DisFactureDossierChiffrage
{
    public long Id { get; set; }

    public long IdFacture { get; set; }

    public long IdDossierModule { get; set; }

    public int IdFinancement { get; set; }

    public int? IdIndividuAdhEtablissement { get; set; }

    public decimal? MontantHt { get; set; }

    public decimal? MontantTtc { get; set; }

    public string CodeUtilisateurCreation { get; set; } = null!;

    public string CodeUtilisateurModification { get; set; } = null!;

    public DateTime DateModification { get; set; }

    public DateTime DateCreation { get; set; }

    public long? IdBudget { get; set; }

    public decimal? TauxTva { get; set; }

    public virtual FinBudget? IdBudgetNavigation { get; set; }

    public virtual DisDossierModule IdDossierModuleNavigation { get; set; } = null!;

    public virtual DisFacture IdFactureNavigation { get; set; } = null!;

    public virtual FinPlanFinancement IdFinancementNavigation { get; set; } = null!;

    public virtual IndIndividuAdhEtablissement? IdIndividuAdhEtablissementNavigation { get; set; }
}
