using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class AdhEntreprise
{
    public int Id { get; set; }

    public string? Siren { get; set; }

    public int IdTypeEntreprise { get; set; }

    public string? Commentaire { get; set; }

    public bool? Actif { get; set; }

    public DateTime DateActif { get; set; }

    public string CodeUtilisateurCreation { get; set; } = null!;

    public string CodeUtilisateurModification { get; set; } = null!;

    public DateTime DateCreation { get; set; }

    public DateTime DateModification { get; set; }

    public string? SiteWeb { get; set; }

    public int IdSituationEconomique { get; set; }

    public int? IdSegment { get; set; }

    public int? IdOrigine { get; set; }

    public bool IdAssujettissementTa { get; set; }

    public int? IdBranche { get; set; }

    public int? IdOpcaBranche { get; set; }

    public int? IdBrancheSecteur { get; set; }

    public bool GestionEntreprise { get; set; }

    public DateTime? DateAdhesion { get; set; }

    public DateTime? DateSituationEconomique { get; set; }

    public int? IdOpacifRattachement { get; set; }

    public bool? AdhOpca { get; set; }

    public int? IdGroupe { get; set; }

    public bool? ConditionsGenerales { get; set; }

    public virtual ICollection<AdhEtablissement> AdhEtablissements { get; set; } = new List<AdhEtablissement>();
}
