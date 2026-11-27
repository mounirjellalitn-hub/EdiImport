using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace EDIImportSOR.Model.Lov;

public partial class CodeDiplome
{
    private static readonly Regex _regex = CodeDiplomeRegex();
    public string Code { get; private set; }
    public string? Intitule { get; private set; }

    [JsonConstructor]
    public CodeDiplome(string code, string? intitule)
    {
        Code = ValidateCode(code);
        Intitule = intitule;
    }

    private static string ValidateCode(string code)
    {
        if (!_regex.IsMatch(code)) throw new Exception($"Le format du code Formacode {code} n'est pas valide.");

        return code;
    }

    [GeneratedRegex(@"^(\d{7,8}|\d{2}[a-z|A-Z]\d{5}|\d{7}[a-z|A-Z]|\d{2}[a-z|A-Z]\d{4}[a-z|A-Z])$")]
    public static partial Regex CodeDiplomeRegex();
}