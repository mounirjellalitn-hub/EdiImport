
using EDIImportSOR.Model.Af.Models;
using EDIImportSOR.Model.Enums;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json.Serialization;

namespace EDIImportSOR.Model;

public class ActionFormationDto : ActionFormation
{
    public string Id { get; set; }
    [JsonIgnore] 
    public required DispositifEnum DispositifE { get; set; }
    public string? Dispositif { get { return DispositifE.ToString(); } }
    [JsonIgnore] 
    public required TypeDemandeEnum TypeDemandeE { get; set; }
    public string? TypeDemande { get { return TypeDemandeE.ToString(); } }
    [JsonIgnore] 
    public required TypePublicEnum TypePublicE { get; set; }
    public string? TypePublic { get { return TypePublicE.ToString(); } }
    [JsonIgnore]
    public required StatutEnum StatutE { get; set; }
    public string? Statut { get { return StatutE.ToString(); } }
    [JsonIgnore] 
    public required NiveauPermissionEnum NiveauPermissionE { get; set; }
    public string? NiveauPermission { get { return NiveauPermissionE.ToString(); } }
    //public List<Fichier>? Fichiers { get; set; }
    public byte[]? RowVersion { get; set; }
    public bool ConsentementTraitementDonnees { get; set; } = false;
    public string? Code { get; set; }
    public required string Intitule { get; set; }
    public string AvecSimplificationAdministrative { get; set; }

    public bool VerifierChampsObligatoires(out string message)
    {
        bool champs_obligs_ok = true;
        message = "";
        try
        {
            if (string.IsNullOrEmpty(Intitule))
            {
                champs_obligs_ok = false;
                message += "\nL'intitulé du dossier est obligatoire.";
            }
            if (Employeur != null && Employeur.Etablissement != null)
            {
                if(Employeur.Etablissement.Siret!=null)
                {
                    if (string.IsNullOrEmpty(Employeur.Etablissement.Siret.Valeur)|| string.IsNullOrEmpty(Employeur.Etablissement.Siret.Nic))
                    {
                        champs_obligs_ok = false;
                        message += "\nLe siret de l'établissement est obligatoire.";
                    }
                    else if(Employeur.Etablissement.EstInactif)
                    {
                        champs_obligs_ok = false;
                        message += "\nLe siret de l'établissement est inactif.";
                    }
                }
                else
                {
                    champs_obligs_ok = false;
                    message += "\nLe siret de l'établissement est obligatoire.";
                }                
            }
            else
            {
                champs_obligs_ok = false;
                message += "\nL'établissement est obligatoire.";
            }
            if (string.IsNullOrEmpty(TypePublic))
            {
                champs_obligs_ok = false;
                message += "\nLe type du public est obligatoire.";
            }
            
            if (Formation != null)
            {
                if(Formation.Modules == null || !Formation.Modules.Any())
                {
                    champs_obligs_ok = false;
                    message += "\nAu moins un module est requis.";
                }
                else
                {
                    foreach(Module module in Formation.Modules)
                    {
                        if(module.DateDebut == null || module.DateFin == null)
                        {
                            champs_obligs_ok = false;
                            message += "\nLes dates de début et de fin de la formation sont obligatoires.";
                        }
                        if (module.Duree == null || module.Duree.Value <= 0)
                        {
                            champs_obligs_ok = false;
                            message += "\nLa durée de la formation est obligatoire.";
                        }
                        if (module.TypeFormation == null)
                        {
                            champs_obligs_ok = false;
                            message += "\nLe type de la formation est obligatoire.";
                        }
                        if (module.ModalitePedagogique == null)
                        {
                            champs_obligs_ok = false;
                            message += "\nLa modalité pédagogique est obligatoire.";
                        }
                        else if (module.ModalitePedagogiqueE == Af.Enums.ModalitePedagogiqueEnum.Mixte && (!module.DureeFoad.HasValue || module.DureeFoad.Value == 0))
                        {
                            champs_obligs_ok = false;
                            message += "\nLa durée FOAD est obligatoire si la modalité pédagogique est mixte.";
                        }
                        if (!module.AvecSubrogation.HasValue)
                        {
                            champs_obligs_ok = false;
                            message += "\nLe champ IndFactureDirecte est obligatoire.";
                        }
                        else if(module.AvecSubrogation.Value && module.RegimeTVA == null)
                        {
                            champs_obligs_ok = false;
                            message += "\n Le régime TVA est obligatoire si c'est une facture directe.";
                        }
                        if (module.Etablissement == null)
                        {
                            champs_obligs_ok = false;
                            message += "\nLe prestataire est obligatoire.";
                        }
                        else
                        {
                            if (module.Etablissement.Siret != null)
                            {
                                if (string.IsNullOrEmpty(module.Etablissement.Siret.Valeur) || string.IsNullOrEmpty(module.Etablissement.Siret.Nic))
                                {
                                    champs_obligs_ok = false;
                                    message += "\nLe siret du prestataire est obligatoire.";
                                }
                            }
                            else
                            {
                                champs_obligs_ok = false;
                                message += "\nLe siret du prestataire est obligatoire.";
                            }
                        }
                        if(module.Certifiant.HasValue && module.Certifiant.Value && module.Rncp == null)
                        {
                            champs_obligs_ok = false;
                            message += "\nLe code RNCP est obligatoire quand le champ Certifiant est à vrai.";
                        }
                    }
                }                                                                             
            }
            else
            {
                champs_obligs_ok = false;
                message += "\nLa formation est obligatoire.";
            }
            if (Formation == null || string.IsNullOrEmpty(Formation.ReferenceFormationInterneEntreprise))
            {
                champs_obligs_ok = false;
                message += "\nLa référence interne est obligatoire.";
            }
            if (Salaries == null || !Salaries.Any())
            {
                champs_obligs_ok = false;
                message += "\nAu moins un salarié est requis.";
            }
            else if (Salaries.Count() > 30)
            {
                champs_obligs_ok = false;
                message += "\nUn dossier ne peut contenir plus de 30 stagiaires.";
            }
            else
            {
                foreach (Salarie salarie in Salaries)
                {
                    if (string.IsNullOrEmpty(salarie.Nom) || string.IsNullOrEmpty(salarie.Prenom))
                    {
                        champs_obligs_ok = false;
                        message += "\nLe nom et le prénom du salarié sont obligatoires.";
                    }
                    if (!salarie.DateNaissance.HasValue)
                    {
                        champs_obligs_ok = false;
                        message += "\nLa date de naissance du salarié est obligatoire.";
                    }
                    if (string.IsNullOrEmpty(salarie.NatureContrat))
                    {
                        champs_obligs_ok = false;
                        message += "\nLe type du contrat de travail est obligatoire.";
                    }
                    if (string.IsNullOrEmpty(salarie.Nir))
                    {
                        champs_obligs_ok = false;
                        message += "\nLe numéro de sécurité sociale du salarié est obligatoire.";
                    }
                    //else if (salarie.Nir.Length < 13)
                    //{
                    //    champs_obligs_ok = false;
                    //    message += "\nLe numéro de sécurité sociale du salarié doit avoir au moins 13 caractères.";
                    //}
                    if (string.IsNullOrEmpty(salarie.Csp))
                    {
                        champs_obligs_ok = false;
                        message += "\nLa catégorie socio-professionnelle du salarié est obligatoire.";
                    }
                    if (!string.IsNullOrEmpty(salarie.Anomalie))
                    {
                        champs_obligs_ok = false;
                        message += "\n" + salarie.Anomalie;
                    }
                }
            }
            if (Salaries != null &&
                Salaries.SelectMany(x => x.FraisPedagogiques, (x, frais) => new { x, frais }).Select(x => x.frais).Sum(x => x.Montant) == 0
                && Salaries.SelectMany(x => x.FraisAnnexesSalarie, (x, frais) => new { x, frais }).Select(x => x.frais).Sum(x => x.Montant) == 0
                && Salaries != null && Salaries.Any() && Salaries.Select(x => x.TotalRemu).Sum() == 0)
            {
                champs_obligs_ok = false;
                message += "\nAucun coût demandé sur le dossier.";
            }            
        }
        catch (Exception ex)
        {
            champs_obligs_ok = false;
            message = ex.Message;
        }
        return champs_obligs_ok;
    }

}