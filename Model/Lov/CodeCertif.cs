using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace Portail.Domain.Lov;

public partial class CodeCertif
{
    private static readonly Regex _regex = CodeCertifRegex();
    public string Code { get; private set; }
    public string? Intitule { get; private set; }

    [JsonConstructor]
    public CodeCertif(string code, string? intitule)
    {
        Code = ValidateCode(code);
        Intitule = intitule;
    }
    private static string ValidateCode(string code)
    {
        if (!_regex.IsMatch(code)) throw new Exception($"Le format du code CodeCertif {code} n'est pas valide.");

        return code;
    }

    [GeneratedRegex(@"^\d{4,6}$")]

    public static partial Regex CodeCertifRegex();
}
