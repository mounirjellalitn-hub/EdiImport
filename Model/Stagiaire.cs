
using EDIImportSOR.Model.Enums;
using System.Text.Json.Serialization;

namespace EDIImportSOR.Model;

public class Stagiaire
{
    public string? Nom { get; set; }
    public string? Prenom { get; set; }
    [JsonIgnore]
    public SexeEnum? SexeE { get; set; }
    public string? Sexe { get { return SexeE != null ? SexeE.ToString() : ""; } }
    public DateOnly? DateNaissance { get; set; }
}
