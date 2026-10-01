using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class OfEntreprise
{
    public int Id { get; set; }

    public string? Siren { get; set; }

    public string? Commentaire { get; set; }

    public bool Actif { get; set; }

    public DateTime DateActif { get; set; }

    public string CodeUtilisateurCreation { get; set; } = null!;

    public string CodeUtilisateurModification { get; set; } = null!;

    public DateTime DateModification { get; set; }

    public DateTime DateCreation { get; set; }

    public string? SiteWeb { get; set; }

    public int? IdCategorieInstitutionnelle { get; set; }

    public int? IdSousCategorieInstitutionnelle { get; set; }

    public virtual ICollection<OfEtablissement> OfEtablissements { get; set; } = new List<OfEtablissement>();
}
