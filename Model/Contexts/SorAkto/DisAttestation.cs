using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class DisAttestation
{
    public long Id { get; set; }

    public long IdDossierModule { get; set; }

    public int? IdIndividuAdhEtablissement { get; set; }

    public DateTime? DateDebut { get; set; }

    public DateTime? DateFin { get; set; }

    public decimal? Duree { get; set; }

    public decimal? DureePp { get; set; }

    public decimal? DureeDif { get; set; }

    public string CodeUtilisateurCreation { get; set; } = null!;

    public string CodeUtilisateurModification { get; set; } = null!;

    public DateTime? DateCreation { get; set; }

    public DateTime? DateModification { get; set; }

    public decimal? DureeCpf { get; set; }

    public decimal? DureeCpfAbondee { get; set; }

    public decimal? DureeAbs { get; set; }

    public decimal? DureeFoad { get; set; }

    public decimal? DureeProa { get; set; }

    public decimal? DureeMoisFctTut { get; set; }

    public decimal? DureeAfest { get; set; }

    public virtual ICollection<DisDemandeRemboursementFraisAttestation> DisDemandeRemboursementFraisAttestations { get; set; } = new List<DisDemandeRemboursementFraisAttestation>();

    public virtual DisDossierModule IdDossierModuleNavigation { get; set; } = null!;

    public virtual IndIndividuAdhEtablissement? IdIndividuAdhEtablissementNavigation { get; set; }
}
