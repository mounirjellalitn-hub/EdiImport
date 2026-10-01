using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class OfEtablissement
{
    public int Id { get; set; }

    public string? IdExterne { get; set; }

    public string Libelle { get; set; } = null!;

    public string? Sigle { get; set; }

    public int IdTypeOf { get; set; }

    public string? Commentaire { get; set; }

    public bool Actif { get; set; }

    public DateTime DateActif { get; set; }

    public string CodeUtilisateurCreation { get; set; } = null!;

    public string CodeUtilisateurModification { get; set; } = null!;

    public DateTime DateModification { get; set; }

    public DateTime DateCreation { get; set; }

    public int IdEntreprise { get; set; }

    public int? IdContactPrincipal { get; set; }

    public string? Nic { get; set; }

    public bool Principal { get; set; }

    public string? NumDeclar { get; set; }

    public int IdAdressePrincipale { get; set; }

    public string? Enseigne { get; set; }

    public bool Tva { get; set; }

    public int? IdEtatEtablissement { get; set; }

    public int? IdGroupe { get; set; }

    public string? NumeroTvaIntracommunautaire { get; set; }

    public int? IdOrigine { get; set; }

    public int? IdSituationEconomique { get; set; }

    public int? IdEtatNumeroActivite { get; set; }

    public string? IdTypePrestataire { get; set; }

    public int? IdTauxTva { get; set; }

    public bool? EligibleTa { get; set; }

    public string? Uai { get; set; }

    public string? UaiSite { get; set; }

    public bool EstEnSimplificationAdministratives { get; set; }

    public bool? ContratConfiance { get; set; }

    public DateTime? DateFermeture { get; set; }

    public int? IdEtatAdministratif { get; set; }

    public DateTime? DateEtatAdministratif { get; set; }

    public DateTime? DateCreationOf { get; set; }

    public DateTime? DateEnregistrementDa { get; set; }

    public virtual ICollection<DisDossierModule> DisDossierModules { get; set; } = new List<DisDossierModule>();

    public virtual OfEntreprise IdEntrepriseNavigation { get; set; } = null!;

    public virtual RefTauxTva? IdTauxTvaNavigation { get; set; }
}
