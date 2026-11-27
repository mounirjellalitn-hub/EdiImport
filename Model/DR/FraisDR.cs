
using EDIImportSOR.Model.Enums;
using System.Text.Json.Serialization;

namespace EDIImportSOR.Model.DR;

public class FraisDR
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public long? IdFrais { get; set; }
    public int? IdModule { get; set; }
    public int? IdSalarie { get; set; }
    [JsonIgnore]
    public required SousNatureFraisEnum SousNatureFraisE { get; set; }
    public string? SousNatureFrais { get { return SousNatureFraisE.ToString(); } }
    public decimal? MontantDemande { get; set; }
    public decimal? MontantEngage { get; set; }
    public decimal? MontantRegle { get; set; }
    public decimal? MontantDemandeRemboursement { get; set; }
    public decimal? TauxTva { get; set; }
    public string? NatureFrais { get; set; }
    public decimal? MontantDemandeRemboursementTTC { get { return MontantDemandeRemboursement * (1 + TauxTva ?? 0); } }
}