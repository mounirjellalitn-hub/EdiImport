

using EDIImportSOR.Model.Af.Enums;
using System.Text.Json.Serialization;

namespace EDIImportSOR.Model.Af.Models;

public class ActionFormation
{

    [JsonIgnore] 
    public required SousDispositifEnum SousDispositifE { get; set; } // 167
    public string? SousDispositif { get { return SousDispositifE.ToString(); } }
    public bool ValidationNotice { get; set; } // 168
    public required Employeur Employeur { get; set; } // 1, 2, 3, 4, 5, 6, 7, 8, 9
    public Formation? Formation { get; set; }
    public List<Salarie> Salaries { get; set; } = new List<Salarie>();
    public string? ReferenceProjet { get; set; }
    public string? Commentaire { get; set; }
    public string? LieuSignature { get; set; } // 
    public bool AttestationSurHonneur { get; set; } = false; // 
    public bool AttestationPiecesJustificatives { get; set; } = false; // 
    public bool AcceptationCg { get; set; } = false;
    public bool AttestationSalariesSaisies { get; set; } = false; // Dans le cas de la présaisie seulement
    public Financement? Financement { get; set; }
}
