

using EDIImportSOR.Model.Enums;
using System.Text.Json.Serialization;

namespace EDIImportSOR.Model;

public class Frais
{
    [JsonIgnore]
    public required ModeFraisNatureEnum ModeE { get; set; }
    public string? Mode { get { return ModeE.ToString(); } }
    [JsonIgnore]
    public required NatureFraisEnum NatureE { get; set; }
    public string? Nature { get { return NatureE.ToString(); } }
    [JsonIgnore] 
    public required BaseCalculEnum BaseCalculE { get; set; }
    public string? BaseCalcul { get { return BaseCalculE.ToString(); } }
    public int? Quantite { get; set; }
    public decimal? Montant { get; set; }
}
