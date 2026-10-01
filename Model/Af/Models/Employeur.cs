

using EDIImportSOR.Model.Af.Enums;
using System.Text.Json.Serialization;

namespace EDIImportSOR.Model.Af.Models;

public class Employeur
{    
    public required EtablissementAdherent Etablissement { get; set; } // 1, 2, 3, 4, 5, 6, 8, 9    
    public Contact? Contact { get; set; } // 7
    [JsonIgnore]
    public TailleEntrepriseEnum? TailleEntrepriseE { get; set; } // 20
    public string? TailleEntreprise { get { return TailleEntrepriseE != null ? TailleEntrepriseE.ToString() : ""; } }
}