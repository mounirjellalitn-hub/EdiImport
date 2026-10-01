using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class DisDossierChiffrageDuree
{
    public long IdDossier { get; set; }

    public int NumVersion { get; set; }

    public long IdDossierModule { get; set; }

    public int IdIndividuAdhEtablissement { get; set; }

    public decimal? DureeDemande { get; set; }

    public decimal? DureeEngage { get; set; }

    public decimal? DureePpDemande { get; set; }

    public decimal? DureePpEngage { get; set; }

    public decimal? DureeDifDemande { get; set; }

    public decimal? DureeDifEngage { get; set; }

    public decimal? DureeHttDemande { get; set; }

    public decimal? DureeHttEngage { get; set; }

    public decimal? TauxCpro { get; set; }

    public decimal? TauxDif { get; set; }

    public decimal? TauxPp { get; set; }

    public decimal? TauxFonctionTutorale { get; set; }

    public decimal? TauxCproAdh { get; set; }

    public decimal? TauxCproOf { get; set; }

    public string? Commentaire { get; set; }

    public bool Actif { get; set; }

    public DateTime DateActif { get; set; }

    public string CodeUtilisateurCreation { get; set; } = null!;

    public string CodeUtilisateurModification { get; set; } = null!;

    public DateTime DateModification { get; set; }

    public DateTime DateCreation { get; set; }

    public int? IdOperation { get; set; }

    public long Id { get; set; }

    public decimal? DureeCpfDemande { get; set; }

    public decimal? DureeCpfEngage { get; set; }

    public decimal? TauxCpf { get; set; }

    public decimal? DureeTotalCpfAbondeeDemande { get; set; }

    public decimal? DureeTotalCpfAbondeeEngage { get; set; }

    public decimal? TauxCpfAbondee { get; set; }

    public decimal? TauxFoad { get; set; }

    public decimal? DureeFoadDemande { get; set; }

    public decimal? DureeFoadEngage { get; set; }

    public int? IdTransactionAjustement { get; set; }

    public decimal? TauxProa { get; set; }

    public decimal? DureeProaDemande { get; set; }

    public decimal? DureeProaEngage { get; set; }

    public decimal? TauxAfest { get; set; }

    public decimal? DureeAfestDemande { get; set; }

    public decimal? DureeAfestEngage { get; set; }

    public decimal? TauxProaAdh { get; set; }

    public decimal? TauxProaOf { get; set; }

    public int? IdOperationSouhaitee { get; set; }

    public decimal? TauxIndemniteTutorale { get; set; }

    public virtual DisDossierModule IdDossierModuleNavigation { get; set; } = null!;
}
