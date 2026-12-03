using System.Collections.Concurrent;
using System.Reflection;

namespace EDIImportSOR.Core.Xml;

/// <summary>
/// Resolves the literal XML tag name (or log label) carried by an
/// <see cref="XmlTagNameAttribute"/> on an enum member.
/// </summary>
public static class XmlTagNameExtensions
{
    private static readonly ConcurrentDictionary<Enum, string> Cache = new();

    public static string ToTagName(this Enum value)
    {
        return Cache.GetOrAdd(value, static v =>
        {
            var field = v.GetType().GetField(v.ToString());
            var attribute = field?.GetCustomAttribute<XmlTagNameAttribute>();
            return attribute?.TagName ?? v.ToString();
        });
    }
}
