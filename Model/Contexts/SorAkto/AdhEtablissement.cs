using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class AdhEtablissement
{
    public int Id { get; set; }

    public string Libelle { get; set; } = null!;

    public string? IdExterne { get; set; }

    public string IdNaf { get; set; } = null!;

    public bool Principal { get; set; }

    public bool Actif { get; set; }

    public DateTime DateActif { get; set; }

    public string? Commentaire { get; set; }

    public string CodeUtilisateurCreation { get; set; } = null!;

    public string CodeUtilisateurModification { get; set; } = null!;

    public DateTime DateCreation { get; set; }

    public DateTime DateModification { get; set; }

    public string? Sigle { get; set; }

    public int IdEntreprise { get; set; }

    public string? Nic { get; set; }

    public int? IdContactPrincipal { get; set; }

    public int? IdAdressePrincipale { get; set; }

    public int? IdEtatEtablissement { get; set; }

    public int? IdGroupe { get; set; }

    public string? Enseigne { get; set; }

    public string? NumeroTvaIntracommunautaire { get; set; }

    public string? IdIdcc { get; set; }

    public int? IdTauxTva { get; set; }

    public bool Tva { get; set; }

    public string? MotDePasseWeb { get; set; }

    public int? IdFederationProfessionnelle { get; set; }

    public bool? Particulier { get; set; }

    public bool EstEnSimplificationAdministratives { get; set; }

    public string? NumeroUrssaf { get; set; }

    public int? IdBranche { get; set; }

    public int? IdBrancheSecteur { get; set; }

    public decimal? TauxTvaApplique { get; set; }

    public decimal? CoefficientApplique { get; set; }

    public DateTime? DateFermeture { get; set; }

    public string? IdIdccApplique { get; set; }

    public DateTime? DateEtatEtablissement { get; set; }

    public int? IdOrigine { get; set; }

    public int? IdOpcoBranche { get; set; }

    public virtual ICollection<DisDemandeRemboursementFrai> DisDemandeRemboursementFrais { get; set; } = new List<DisDemandeRemboursementFrai>();

    public virtual ICollection<DisFacture> DisFactures { get; set; } = new List<DisFacture>();

    public virtual AdhEntreprise IdEntrepriseNavigation { get; set; } = null!;

    public virtual ICollection<IndIndividuAdhEtablissement> IndIndividuAdhEtablissements { get; set; } = new List<IndIndividuAdhEtablissement>();
}
