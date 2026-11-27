using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class DisDemandeRemboursementFraisAttestation
{
    public long IdDemandeRemboursementFrais { get; set; }

    public long IdDossierModule { get; set; }

    public int IdIndividuAdhEtablissement { get; set; }

    public long IdAttestation { get; set; }

    public string? Commentaire { get; set; }

    public virtual DisAttestation IdAttestationNavigation { get; set; } = null!;

    public virtual DisDemandeRemboursementFrai IdDemandeRemboursementFraisNavigation { get; set; } = null!;

    public virtual DisDossierModule IdDossierModuleNavigation { get; set; } = null!;

    public virtual IndIndividuAdhEtablissement IdIndividuAdhEtablissementNavigation { get; set; } = null!;
}
