using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace EDIImportSOR.Model.Lov;

public partial class RepertoireSpecifique
{
    private static readonly Regex _regex = RsRegex();
    public string Code { get; private set; }
    public string? Intitule { get; private set; }

    [JsonConstructor]
    public RepertoireSpecifique(string code, string? intitule)
    {
        Code = ValidateCode(code);
        Intitule = intitule;
    }

   private static string ValidateCode(string code)
    {
        code = code.StartsWith("RS") ? code : $"RS{code}";

        if (!_regex.IsMatch(code)) throw new Exception($"Le format du code RS {code} n'est pas valide.");

        return code;
    }

    [GeneratedRegex(@"^(RS\d{3,5}|\d{3,5})$")]
    public static partial Regex RsRegex();
}
