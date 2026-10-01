using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class TraNomenclatureValeur
{
    public string IdPere { get; set; } = null!;

    public string TypePere { get; set; } = null!;

    public string TypeObjet { get; set; } = null!;

    public int IdObjet { get; set; }

    public string CodeNomenclature { get; set; } = null!;

    public string? ValeurCodeValeur { get; set; }

    public int? ValeurInt { get; set; }

    public string? ValeurVarchar { get; set; }

    public DateTime? ValeurDate { get; set; }

    public decimal? Valeur2Decimal { get; set; }

    public decimal? Valeur4Decimal { get; set; }

    public bool? ValeurBit { get; set; }

    public string? Commentaire { get; set; }

    public string CodeUtilisateurCreation { get; set; } = null!;

    public string CodeUtilisateurModification { get; set; } = null!;

    public DateTime DateModification { get; set; }

    public DateTime DateCreation { get; set; }
}
