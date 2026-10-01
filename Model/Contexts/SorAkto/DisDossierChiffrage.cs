using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class DisDossierChiffrage
{
    public long IdDossier { get; set; }

    public int NumVersion { get; set; }

    public long IdDossierModule { get; set; }

    public int IdTypeCout { get; set; }

    public decimal? MntDemande { get; set; }

    public string? Commentaire { get; set; }

    public bool Actif { get; set; }

    public DateTime DateActif { get; set; }

    public string CodeUtilisateurCreation { get; set; } = null!;

    public string CodeUtilisateurModification { get; set; } = null!;

    public DateTime DateModification { get; set; }

    public DateTime DateCreation { get; set; }

    public string? IdTypeDestinataire { get; set; }

    public decimal? MntValeurHt { get; set; }

    public decimal? MntValeurTtc { get; set; }

    public decimal? MntTauxHt { get; set; }

    public decimal? DureeDemandee { get; set; }

    public decimal? DureeCalculee { get; set; }

    public decimal? DureePec { get; set; }

    public decimal? TauxHtDemande { get; set; }

    public decimal? TauxHtCalcule { get; set; }

    public decimal? TauxHtPec { get; set; }

    public decimal? TauxTtcDemande { get; set; }

    public decimal? TauxTtcCalcule { get; set; }

    public decimal? TauxTtcPec { get; set; }

    public decimal? MntValeurHtDemande { get; set; }

    public decimal? MntValeurHtCalcule { get; set; }

    public decimal? MntValeurHtPec { get; set; }

    public decimal? MntValeurTtcDemande { get; set; }

    public decimal? MntValeurTtcCalcule { get; set; }

    public decimal? MntValeurTtcPec { get; set; }

    public decimal? TauxTva { get; set; }

    public decimal? DureeJour { get; set; }

    public decimal? DureeJourCalculee { get; set; }

    public virtual DisDossierModule IdDossierModuleNavigation { get; set; } = null!;
}
