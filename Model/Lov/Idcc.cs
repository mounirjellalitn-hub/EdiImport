using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace EDIImportSOR.Model.Lov;

public partial class Idcc
{
    private static readonly Regex _regex = IdccRegex();
    public string Code { get; private set; }
    public string? Intitule { get; private set; }

    [JsonConstructor]
    public Idcc(string code, string? intitule)
    {
        Code = ValidateCode(code);
        Intitule = intitule;
    }

    private static string ValidateCode(string code)
    {
        if (!_regex.IsMatch(code)) throw new Exception($"Le format de l'IDCC {code} n'est pas valide.");

        return code;
    }

    [GeneratedRegex(@"^\d{4}$")]
    public static partial Regex IdccRegex();
}
