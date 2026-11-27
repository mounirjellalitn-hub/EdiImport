using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class DisDemandeRemboursementFacture
{
    public long Id { get; set; }

    public string? Libelle { get; set; }

    public string? LibelleReduit { get; set; }

    public bool? Actif { get; set; }

    public DateTime? DateActif { get; set; }

    public string? CodeUtilisateurCreation { get; set; }

    public string? CodeUtilisateurModification { get; set; }

    public DateTime? DateModification { get; set; }

    public DateTime? DateCreation { get; set; }

    public string? Commentaire { get; set; }

    public long? IdFacture { get; set; }

    public long? IdDemandeRemboursementFrais { get; set; }

    public virtual DisDemandeRemboursementFrai? IdDemandeRemboursementFraisNavigation { get; set; }

    public virtual DisFacture? IdFactureNavigation { get; set; }
}
