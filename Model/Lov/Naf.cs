using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace EDIImportSOR.Model.Lov;

public partial class Naf
{
    private static readonly Regex _regex = NafRegex();
    public string? Code { get; private set; }
    public string? Intitule { get; private set; }

    [JsonConstructor]
    public Naf(string code, string? intitule)
    {
        Code = ValidateCode(code);
        Intitule = intitule;
    }

    
    private static string? ValidateCode(string code)
    {
        code = code.Replace(".", "");

        if (!_regex.IsMatch(code)) return null;

        return code;
    }

    [GeneratedRegex(@"^\d{4}[a-zA-Z]$")]
    public static partial Regex NafRegex();
}

