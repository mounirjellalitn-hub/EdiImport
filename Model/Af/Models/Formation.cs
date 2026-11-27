
using EDIImportSOR.Model.Af.Enums;
using System.Text.Json.Serialization;

namespace EDIImportSOR.Model.Af.Models;

public class Formation
{
    [JsonIgnore] 
    public ObjectifFormationEnum? ObjectifFormationE { get; set; } // 10
    public string? ObjectifFormation { get { return ObjectifFormationE != null ? ObjectifFormationE.ToString() : ""; } }
    public string? ReferenceFormationInterneEntreprise { get; set; }    // 14, 64
    public List<Module> Modules { get; set; } = new List<Module>(); // 13
}
