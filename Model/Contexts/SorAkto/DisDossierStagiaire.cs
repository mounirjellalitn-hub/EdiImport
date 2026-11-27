using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class DisDossierStagiaire
{
    public long IdDossier { get; set; }

    public int NumVersion { get; set; }

    public int IdIndividu { get; set; }

    public int IdIndividuAdhEtablissement { get; set; }

    public int? IdIndividuTuteur { get; set; }

    public int? IdCategorieAction { get; set; }

    public string? Nom { get; set; }

    public string? Prenom { get; set; }

    public string? Adresse1 { get; set; }

    public string? Adresse2 { get; set; }

    public string? Adresse3 { get; set; }

    public string? Adresse4 { get; set; }

    public string? CodePostal { get; set; }

    public string? BureauDistrib { get; set; }

    public string? Telephone { get; set; }

    public string? EMail { get; set; }

    public string? IntituleDerniereCertification { get; set; }

    public string? NumeroIde { get; set; }

    public int? IdSexe { get; set; }

    public int? IdNationalite { get; set; }

    public DateTime? DateNaissance { get; set; }

    public int? IdNiveauFormation { get; set; }

    public int? IdDiplomeObtenu { get; set; }

    public int? IdSituation { get; set; }

    public int? IdHandicape { get; set; }

    public DateTime? DateDebutHandicape { get; set; }

    public DateTime? DateFinHandicape { get; set; }

    public DateTime? DateDebutContrat { get; set; }

    public DateTime? DateFinContrat { get; set; }

    public decimal? DureeHebdomadaireTravailHeures { get; set; }

    public decimal? DureePeriodeEssai { get; set; }

    public string? NiveauCcn { get; set; }

    public string? CoefficientCcn { get; set; }

    public decimal? MontantSalaire { get; set; }

    public string? EmploiOccupe { get; set; }

    public int? IdCsp { get; set; }

    public string? LibelleFonction { get; set; }

    public string? Commentaire { get; set; }

    public bool Actif { get; set; }

    public DateTime DateActif { get; set; }

    public string CodeUtilisateurCreation { get; set; } = null!;

    public string CodeUtilisateurModification { get; set; } = null!;

    public DateTime DateCreation { get; set; }

    public DateTime DateModification { get; set; }

    public int? IdNatureContrat { get; set; }

    public int? IdBeneficiaireHandicape { get; set; }

    public int? IdInscritPoleEmploi { get; set; }

    public decimal? Duree { get; set; }

    public decimal? DureeDif { get; set; }

    public decimal? DureePp { get; set; }

    public decimal? DureeHtt { get; set; }

    public string? NumInscriptionPoleEmploi { get; set; }

    public decimal? DureeMoisPoleEmploi { get; set; }

    public int? IdTypeMinimumSocial { get; set; }

    public decimal? DureeHebdomadaireTravailMinutes { get; set; }

    public int? IdDiplomeVise { get; set; }

    public int? IdFamilleMetier { get; set; }

    public int? IdStatutSalarie { get; set; }

    public decimal? SalaireChargeHoraire { get; set; }

    public decimal? TauxChargePatronale { get; set; }

    public DateTime? DateDebut { get; set; }

    public DateTime? DateFin { get; set; }

    public string? TuteurEmploi { get; set; }

    public string? NomService { get; set; }

    public long Id { get; set; }

    public string? CommuneNaissance { get; set; }

    public string? CodePostalNaissance { get; set; }

    public string? Metier { get; set; }

    public string? Rome { get; set; }

    public decimal? DureeCpf { get; set; }

    public string? Nir { get; set; }

    public int? IdTypeDuree { get; set; }

    public string? NomNaissance { get; set; }

    public int? IdPays { get; set; }

    public string? Gsm { get; set; }

    public int? IdTiersAccompagnateur { get; set; }

    public int? IdSituationSpecifique { get; set; }

    public string? PrecisionSituationSpecifique { get; set; }

    public DateTime? DateDebutVieActive { get; set; }

    public bool? ObtenuDiplomePlusEleve { get; set; }

    public int? IdNationaliteDiplomePlusEleve { get; set; }

    public string? IdDossierCpf { get; set; }

    public int? IdEtatDossierCpf { get; set; }

    public DateTime? DateDebutIndemnisation { get; set; }

    public DateTime? DateFinIndemnisation { get; set; }

    public decimal? DureeTotalCpfAbondee { get; set; }

    public decimal? MontantTotalTtcCpfAbonde { get; set; }

    public string? GuidDiplomePlusEleve { get; set; }

    public bool? Boeth { get; set; }

    public decimal? DureeFoad { get; set; }

    public string? IdRomeDetail { get; set; }

    public DateTime? DateDebutChomagePartiel { get; set; }

    public DateTime? DateFinChomagePartiel { get; set; }

    public int? IdNiveauDiplomePlusEleveObtenu { get; set; }

    public int? IdTypeStagiaire { get; set; }

    public string? IdNaf { get; set; }

    public string? IdExterneIndividu { get; set; }

    public DateTime? SalaireDateReference { get; set; }

    public decimal? DureeProa { get; set; }

    public string? DepartementTravailCpf { get; set; }

    public byte[]? NomEncoded { get; set; }

    public byte[]? PrenomEncoded { get; set; }

    public DateTime? DateNaissanceEncoded { get; set; }

    public int? NombreStagiairesFictifs { get; set; }

    public int? IdSituationHandicap { get; set; }

    public int? IdMetier { get; set; }

    public string? ClassificationEmploi { get; set; }

    public decimal? DureeAfest { get; set; }

    public DateTime? DateDebutExecutionContrat { get; set; }

    public string? NomRecherche { get; set; }

    public string? PrenomRecherche { get; set; }

    public string? NomNaissanceRecherche { get; set; }

    public string? Nir13 { get; set; }

    public bool? EquivalenceJeune { get; set; }

    public bool? ExtensionBoe { get; set; }

    public bool? EstDpc { get; set; }

    public string? NumRpps { get; set; }

    public int? IdPublicSpecifique { get; set; }

    public virtual DisDossier DisDossier { get; set; } = null!;

    public virtual IndIndividuAdhEtablissement IdIndividuAdhEtablissementNavigation { get; set; } = null!;
}
