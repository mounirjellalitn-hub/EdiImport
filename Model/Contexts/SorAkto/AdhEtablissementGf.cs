using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class AdhEtablissementGf
{
    public int IdEtablissement { get; set; }

    public int IdGroupeFinancier { get; set; }

    public int AnneeFisc { get; set; }

    public int IdVolet { get; set; }

    public int IdTailleEntreprise { get; set; }

    public decimal? Montant { get; set; }

    public decimal? Taux { get; set; }

    public int OrdreGroupe { get; set; }

    public int OrdreVolet { get; set; }

    public string? Commentaire { get; set; }

    public string CodeUtilisateurCreation { get; set; } = null!;

    public string CodeUtilisateurModification { get; set; } = null!;

    public DateTime DateCreation { get; set; }

    public DateTime DateModification { get; set; }

    public bool Actif { get; set; }

    public int Id { get; set; }
}
