using System.Xml.Linq;

namespace Polaris.Models.Compendium;

public abstract class Rule
{
    public int Level { get; init; } = 1;
    public string? Requirements { get; init; }

    public static Rule? FromXml(XElement x) => x.Name.LocalName switch
    {
        "grant"     => GrantRule.FromXml(x),
        "select"    => SelectRule.FromXml(x),
        "stat"      => StatRule.FromXml(x),
        _           => null
    };

    protected static string Attr(XElement x, string name) => (string?)x.Attribute(name) ?? "";
    protected static string? OptAttr(XElement x, string name) => (string?)x.Attribute(name);
    protected static int IntAttr(XElement x, string name, int fallback) => int.TryParse((string?)x.Attribute(name), out var n) ? n : fallback;
}