using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class DisDossierDemandeRemboursementFrai
{
    public long Id { get; set; }

    public long? IdDemandeRemboursementFrais { get; set; }

    public long? IdDossier { get; set; }

    public int? IdTypeCout { get; set; }

    public int? NumVersion { get; set; }

    public long? IdDossierModule { get; set; }

    public decimal? MontantEngage { get; set; }

    public decimal? MontantPaye { get; set; }

    public decimal? ResteAPaye { get; set; }

    public decimal? MontantSaisie { get; set; }

    public bool? Actif { get; set; }

    public DateTime? DateActif { get; set; }

    public string? CodeUtilisateurCreation { get; set; }

    public string? CodeUtilisateurModification { get; set; }

    public DateTime? DateModification { get; set; }

    public DateTime? DateCreation { get; set; }

    public decimal? MontantTtc { get; set; }

    public virtual DisDossier? DisDossier { get; set; }

    public virtual DisDemandeRemboursementFrai? IdDemandeRemboursementFraisNavigation { get; set; }

    public virtual DisDossierModule? IdDossierModuleNavigation { get; set; }
}
