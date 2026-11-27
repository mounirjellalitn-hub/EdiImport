using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace EDIImportSOR.Model.Lov;

public partial class Rncp
{
    private static readonly Regex _regex = RncpRegex();
    public string Code { get; private set; }  
    public string? Intitule { get; private set; }

    [JsonConstructor]
    public Rncp(string code, string? intitule)
    {
        Code = ValidateCode(code);
        Intitule = intitule;
    }

    

    private static string ValidateCode(string code)
    {
        code = code.StartsWith("RNCP") ? code : $"RNCP{code}";

        if (!_regex.IsMatch(code)) throw new Exception($"Le format du code RNCP {code} n'est pas valide.");

        return code;
    }

    [GeneratedRegex(@"^(RNCP\d{3,5}|\d{3,5})$")]
    public static partial Regex RncpRegex();
}
