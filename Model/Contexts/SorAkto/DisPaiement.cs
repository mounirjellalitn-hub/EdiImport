using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class DisPaiement
{
    public long Id { get; set; }

    public string? ReferencePaiement { get; set; }

    public DateTime? DatePaiement { get; set; }

    public decimal MontantTtc { get; set; }

    public string CodeUtilisateurCreation { get; set; } = null!;

    public string CodeUtilisateurModification { get; set; } = null!;

    public DateTime? DateCreation { get; set; }

    public DateTime? DateModification { get; set; }

    public string? NomFichier { get; set; }

    public long? IdPaiementAnnul { get; set; }

    public DateTime? DateEncaissement { get; set; }

    public string? CodeType { get; set; }

    public string? Commentaire { get; set; }

    public string? IbanEmetteurPaiement { get; set; }

    public virtual ICollection<DisReglement> DisReglements { get; set; } = new List<DisReglement>();

    public virtual DisPaiement? IdPaiementAnnulNavigation { get; set; }

    public virtual ICollection<DisPaiement> InverseIdPaiementAnnulNavigation { get; set; } = new List<DisPaiement>();
}
