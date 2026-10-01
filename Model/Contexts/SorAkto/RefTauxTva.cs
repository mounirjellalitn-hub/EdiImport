using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class RefTauxTva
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

    public decimal? Taux { get; set; }

    public virtual ICollection<AdhEtablissement> AdhEtablissements { get; set; } = new List<AdhEtablissement>();

    public virtual ICollection<DisDossierModule> DisDossierModules { get; set; } = new List<DisDossierModule>();

    public virtual ICollection<OfEtablissement> OfEtablissements { get; set; } = new List<OfEtablissement>();
}
