using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.Referentiel;

public partial class InseeStockEtablissement
{
    public string EtbIdSiren { get; set; } = null!;

    public string EtbIdNic { get; set; } = null!;

    public string EtbIdSiret { get; set; } = null!;

    public string? StatutDiffusionEtablissement { get; set; }

    public string? DateCreationEtablissement { get; set; }

    public string? TrancheEffectifsEtablissement { get; set; }

    public string? AnneeEffectifsEtablissement { get; set; }

    public string? ActivitePrincipaleRegistreMetiersEtablissement { get; set; }

    public string? DateDernierTraitementEtablissement { get; set; }

    public string? EtablissementSiege { get; set; }

    public string? NombrePeriodesEtablissement { get; set; }

    public string? ComplementAdresseEtablissement { get; set; }

    public string? NumeroVoieEtablissement { get; set; }

    public string? IndiceRepetitionEtablissement { get; set; }

    public string? TypeVoieEtablissement { get; set; }

    public string? LibelleVoieEtablissement { get; set; }

    public string? CodePostalEtablissement { get; set; }

    public string? LibelleCommuneEtablissement { get; set; }

    public string? LibelleCommuneEtrangerEtablissement { get; set; }

    public string? DistributionSpecialeEtablissement { get; set; }

    public string? CodeCommuneEtablissement { get; set; }

    public string? CodeCedexEtablissement { get; set; }

    public string? LibelleCedexEtablissement { get; set; }

    public string? CodePaysEtrangerEtablissement { get; set; }

    public string? LibellePaysEtrangerEtablissement { get; set; }

    public string? ComplementAdresse2Etablissement { get; set; }

    public string? NumeroVoie2Etablissement { get; set; }

    public string? IndiceRepetition2Etablissement { get; set; }

    public string? TypeVoie2Etablissement { get; set; }

    public string? LibelleVoie2Etablissement { get; set; }

    public string? CodePostal2Etablissement { get; set; }

    public string? LibelleCommune2Etablissement { get; set; }

    public string? LibelleCommuneEtranger2Etablissement { get; set; }

    public string? DistributionSpeciale2Etablissement { get; set; }

    public string? CodeCommune2Etablissement { get; set; }

    public string? CodeCedex2Etablissement { get; set; }

    public string? LibelleCedex2Etablissement { get; set; }

    public string? CodePaysEtranger2Etablissement { get; set; }

    public string? LibellePaysEtranger2Etablissement { get; set; }

    public string? DateDebut { get; set; }

    public string? EtatAdministratifEtablissement { get; set; }

    public string? Enseigne1Etablissement { get; set; }

    public string? Enseigne2Etablissement { get; set; }

    public string? Enseigne3Etablissement { get; set; }

    public string? DenominationUsuelleEtablissement { get; set; }

    public string? ActivitePrincipaleEtablissement { get; set; }

    public string? NomenclatureActivitePrincipaleEtablissement { get; set; }

    public string? CaractereEmployeurEtablissement { get; set; }

    public DateTime? DateAlimentation { get; set; }
}
