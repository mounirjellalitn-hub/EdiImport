using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace EDIImportSOR.Model.Lov;

public partial class Formacode
{
    private static readonly Regex _regex = FormacodeRegex();
    public string Code { get; private set; }  
    public string? Intitule { get; private set; }
    public string? Domaine { get;  set; }
    public string? GrandDomaine { get; private set; }

    [JsonConstructor]
    public Formacode(string code, string? intitule)
    {
        Code = ValidateCode(code);
        Intitule = intitule;
    }

    private static string ValidateCode(string code)
    {
        if (!_regex.IsMatch(code)) throw new Exception($"Le format du code Formacode {code} n'est pas valide.");

        return code;
    }

    [GeneratedRegex(@"^\d{5}$")]
    public static partial Regex FormacodeRegex();
}

