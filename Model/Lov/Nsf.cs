using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace EDIImportSOR.Model.Lov;

public partial class Nsf
{
    private static readonly Regex _regex = NsfRegex();
    public string Code { get; private set; }
    public string? Intitule { get; private set; }

    [JsonConstructor]
    public Nsf(string code, string? intitule)
    {
        Code = ValidateCode(code);
        Intitule = intitule;
    }

    private static string ValidateCode(string code)
    {
        if (!_regex.IsMatch(code)) throw new Exception($"Le format du NSF {code} n'est pas valide.");

        return code;
    }
    [GeneratedRegex(@"^(\d{3}[a-zA-Z]|\d{3})$")]
    public static partial Regex NsfRegex();
}
