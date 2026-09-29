

namespace EDIImportSOR.Model;

public class Adresse
{
    public string? Complement { get; set; } // lib1
    public string? Voie { get; set; } // lib3
    public string? MentionsSpeciales { get; set; } // lib2
    public string? CodePostal { get; set; }
    public string? Commune { get; set; }
}