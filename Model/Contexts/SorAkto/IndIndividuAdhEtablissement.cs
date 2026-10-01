using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class IndIndividuAdhEtablissement
{
    public int Id { get; set; }

    public int IdIndividu { get; set; }

    public int IdEtablissement { get; set; }

    public int? IdNatureContrat { get; set; }

    public int? IdCsp { get; set; }

    public int? IdFonction { get; set; }

    public DateTime DateEntree { get; set; }

    public DateTime? DateSortie { get; set; }

    public decimal? SalaireChargeHoraire { get; set; }

    public string? Commentaire { get; set; }

    public bool Actif { get; set; }

    public DateTime DateActif { get; set; }

    public string CodeUtilisateurCreation { get; set; } = null!;

    public string CodeUtilisateurModification { get; set; } = null!;

    public DateTime DateCreation { get; set; }

    public DateTime DateModification { get; set; }

    public string? Matricule { get; set; }

    public decimal? TauxChargePatronale { get; set; }

    public int? IdService { get; set; }

    public int? IdFamilleMetier { get; set; }

    public int? IdStatutSalarie { get; set; }

    public string? NomService { get; set; }

    public string? CommuneNaissance { get; set; }

    public string? CodePostalNaissance { get; set; }

    public string? Metier { get; set; }

    public string? Rome { get; set; }

    public DateTime? DateDebutChomagePartiel { get; set; }

    public DateTime? DateFinChomagePartiel { get; set; }

    public DateTime? SalaireDateReference { get; set; }

    public string? FonctionLibre { get; set; }

    public virtual ICollection<DisAttestation> DisAttestations { get; set; } = new List<DisAttestation>();

    public virtual ICollection<DisDemandeRemboursementFraisAttestation> DisDemandeRemboursementFraisAttestations { get; set; } = new List<DisDemandeRemboursementFraisAttestation>();

    public virtual ICollection<DisDossierStagiaire> DisDossierStagiaires { get; set; } = new List<DisDossierStagiaire>();

    public virtual ICollection<DisFactureDossierChiffrage> DisFactureDossierChiffrages { get; set; } = new List<DisFactureDossierChiffrage>();

    public virtual ICollection<DisReglement> DisReglements { get; set; } = new List<DisReglement>();

    public virtual AdhEtablissement IdEtablissementNavigation { get; set; } = null!;
}
