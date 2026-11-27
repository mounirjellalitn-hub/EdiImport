

using EDIImportSOR.Model.Af.Enums;
using EDIImportSOR.Model.Lov;
using System.Text.Json.Serialization;

namespace EDIImportSOR.Model.Af.Models;

public class Module
{
    public Module()
    {
        FraisAnnexesSalarie = new List<Frais>();
        FraisPedagogiques = new List<Frais>();
    }
    [JsonIgnore]
    public required TypeModuleEnum TypeModuleE { get; set; } // 12, 13
    public string? TypeModule { get { return TypeModuleE.ToString(); } }
    [JsonIgnore] 
    public TypeSanctionEnum? TypeQualificationE { get; set; } // 30, 37, 70
    public string? TypeQualification { get { return TypeQualificationE != null ? TypeQualificationE.ToString() : ""; } }
    [JsonIgnore] 
    public ModalitePedagogiqueEnum? ModalitePedagogiqueE { get; set; } // 24, 65
    public string? ModalitePedagogique { get { return ModalitePedagogiqueE != null ? ModalitePedagogiqueE.ToString() : ""; } }
    public Adresse? LieuFormation { get; set; } // 26, 27, 28, 29, 66, 67, 68, 69
    public Rncp? Rncp { get; set; } // 33, 73
    [JsonIgnore]
    public bool? Certifiant { get; set; }
    public Formacode? Formacode { get; set; } // 32, 72
    public RepertoireSpecifique? RepertoireSpecifique { get; set; } // 33, 73
    [JsonIgnore] 
    public NiveauDiplomeEnum? NiveauCertificationViseeE { get; set; } // 46, 86
    public string? NiveauCertificationVisee { get { return NiveauCertificationViseeE != null ? NiveauCertificationViseeE.ToString() : ""; } }
    public DateOnly? DateDebut { get; set; } // 47, 87
    public DateOnly? DateFin { get; set; } // 48, 88
    public decimal? Duree { get; set; } // 49, 50, 89, 90 A déterminer le fonctionnement du Jours / Heures
    public decimal? DureeJours { get; set; } // 49, 50, 89, 90 A déterminer le fonctionnement du Jours / Heures
    public List<Frais> FraisPedagogiques { get; set; } // 54, 55, 56, 57, 58, 59, 91, 92, 93, 94, 95, 96
    public List<Frais> FraisAnnexesSalarie { get; set; } // 60, 61, 62, 63, 97, 98, 99, 100

    [JsonIgnore] 
    public TypeReferentielFormationEnum? TypeReferentielFormationE { get; set; }
    public string? TypeReferentielFormation { get { return TypeReferentielFormationE != null ? TypeReferentielFormationE.ToString() : ""; } }
    public string? Intitule { get; set; }

    #region Externe
    public EtablissementPrestataire? Etablissement { get; set; } // 16, 17, 18, 19, 20, 21, 22, 23
    [JsonIgnore] 
    public ObjectifPrestataireEnum? ObjectifPrestataireE { get; set; } // 52
    public string? ObjectifPrestataire { get { return ObjectifPrestataireE != null ? ObjectifPrestataireE.ToString() : ""; } }
    public bool? AvecSubrogation { get; set; } // 53
   
    [JsonIgnore] 
    public TypeFormationEnum? TypeFormationE { get; set; } // 51
    public string? TypeFormation { get { return TypeFormationE != null ? TypeFormationE.ToString() : ""; } }
    public decimal? DureeFoad { get; set; } // 25
    public bool? LieuFormationIdentiqueOf { get; set; }
    #endregion

    #region Technique
    public bool IsPreSaisieOf { get; set; } = false;
    #endregion
}
