
using EDIImportSOR.Model.Af.Models;
using EDIImportSOR.Model.Enums;
using System.Text.Json.Serialization;

namespace EDIImportSOR.Model.DR;

public class DemandeRemboursement
{
    public long IdDossier { get; set; }
    public string? Code { get; set; }
    public string? Reference { get; set; }
    [JsonIgnore]
    public required DispositifEnum DispositifE { get; set; }
    public string? Dispositif { get { return DispositifE.ToString(); } }
    public required EtablissementDR EtablissementPrincipal { get; set; }
    public int? IdGuhDossier { get; set; }
    public List<FraisDR> Frais { get; set; } = new List<FraisDR>();
    public List<AttestationDR> Attestations { get; set; } = new List<AttestationDR>();
    public Financement? Financement { get; set; }
    public string? Commentaire { get; set; }
    public required string Id { get; set; }
    public string AvecSimplificationAdministrative { get; set; } = "";
    [JsonIgnore]
    public bool IndHaveRAC { get; set; }
    public bool VerifierChampsObligatoires(out string message)
    {
        bool champs_obligs_ok = true;
        message = "";
        try
        {
           if(string.IsNullOrEmpty(this.Reference))
            {
                message += "\nLa référence de l'ATP est obligatoire.";
                champs_obligs_ok = false;
            }
            if (IdDossier == 0)
            {
                message += "\nLe numéro du contrat est introuvable.";
                champs_obligs_ok = false;
            }           
            if(Attestations.Any())
            {
                foreach (var attestation in Attestations)
                {
                    if (attestation.IdModule == 0)
                    {
                        message += "\nL'OF ne correspond pas à celui du module.";
                        champs_obligs_ok = false;
                    }
                    if (attestation.IdSalarie == 0)
                    {
                        message += "\nLe salarié ne correspond pas à celui du dossier.";
                        champs_obligs_ok = false;
                    }
                    if (attestation.Duree == 0 && !IndHaveRAC)
                    {
                        message += "\nLa durée est obligatoire.";
                        champs_obligs_ok = false;
                    }
                }
            }
            else
            {
                message += "\nAu moins une attestation est requise.";
                champs_obligs_ok = false;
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