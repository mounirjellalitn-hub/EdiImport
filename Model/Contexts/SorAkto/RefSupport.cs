using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class RefSupport
{
    public int Id { get; set; }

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

    public bool? Comptable { get; set; }

    public bool? Alerte { get; set; }

    public int IdTypeDossier { get; set; }

    public bool AccesCreation { get; set; }

    public bool AccesVisualisation { get; set; }

    public bool AccesVisualisationOf { get; set; }

    public string? LienExtranet { get; set; }

    public string? TitreLien { get; set; }

    public string? IdIndicateurValeur { get; set; }

    public bool Consultation { get; set; }

    public string? Code { get; set; }

    public virtual ICollection<DisDossier> DisDossiers { get; set; } = new List<DisDossier>();
}
