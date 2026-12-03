using System.Reflection;

namespace EDIImportSOR.Core.Xml;

/// <summary>
/// Builds the combined set of "known" inbound XML tag names from the
/// strongly typed tag enums, replacing the single flat list of
/// <c>Constants.*</c> members that used to live in
/// <c>XmlImportService.EstBaliseConnue</c>.
/// </summary>
public static class KnownXmlTags
{
    private static readonly Type[] ImportTagEnums =
    {
        typeof(FileTypeTag),
        typeof(DossierXmlTag),
        typeof(AdherentXmlTag),
        typeof(PrestataireXmlTag),
        typeof(StagiaireXmlTag),
        typeof(ContactXmlTag),
        typeof(AdresseXmlTag),
        typeof(AtpXmlTag),
        typeof(EtablissementXmlTag),
        typeof(EnvelopeXmlTag)
    };

    private static readonly Lazy<HashSet<string>> ImportTags = new(() => BuildTagSet(ImportTagEnums));

    /// <summary>
    /// All tag names known by the dossier import flow (used to detect
    /// unrecognised XML elements during inbound validation).
    /// </summary>
    public static bool IsKnownImportTag(string tagName) => ImportTags.Value.Contains(tagName);

    private static HashSet<string> BuildTagSet(IEnumerable<Type> enumTypes)
    {
        var tags = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var enumType in enumTypes)
        {
            foreach (var field in enumType.GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                var attribute = field.GetCustomAttribute<XmlTagNameAttribute>();
                if (attribute is not null)
                {
                    tags.Add(attribute.TagName);
                }
            }
        }

        return tags;
    }
}
