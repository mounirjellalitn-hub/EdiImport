using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class RefTypeEnveloppe
{
    public int Id { get; set; }

    public int? IdDispositif { get; set; }

    public string LibelleReduit { get; set; } = null!;

    public string Libelle { get; set; } = null!;

    public bool Priorite { get; set; }

    public bool Actif { get; set; }

    public DateTime DateActif { get; set; }

    public string? Commentaire { get; set; }

    public string CodeUtilisateurCreation { get; set; } = null!;

    public string CodeUtilisateurModification { get; set; } = null!;

    public DateTime DateCreation { get; set; }

    public DateTime DateModification { get; set; }

    public string? CodeType { get; set; }

    public int IdTypeFinancementCourrier { get; set; }

    public bool? Conventionnel { get; set; }

    public bool? Subvention { get; set; }

    public int? IdSourceFinancementAgora { get; set; }

    public virtual ICollection<FinEnveloppe> FinEnveloppes { get; set; } = new List<FinEnveloppe>();
}
