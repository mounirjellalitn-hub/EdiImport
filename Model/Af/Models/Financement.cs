using EDIImportSOR.Model.Af.Enums;
using System.Text.Json.Serialization;

namespace EDIImportSOR.Model.Af.Models;

public class Financement
{
    public bool AttestationResteChargeContribution { get; set; } = false;
    [JsonIgnore] 
    public ResteChargeContributionEnum? ModePriseEnChargeResteE { get; set; }
    public string? ModePriseEnChargeReste { get { return ModePriseEnChargeResteE != null ? ModePriseEnChargeResteE.ToString() : ""; } }
}
