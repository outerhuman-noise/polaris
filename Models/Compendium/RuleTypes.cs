using System.Xml.Linq;

namespace Polaris.Models.Compendium;

public sealed class GrantRule : Rule
{
    public string Type { get; init; } = "";
    public string Id { get; init; } = "";

    public static new GrantRule FromXml(XElement x) => new()
    {
        Type = Attr(x, "type"),
        Id = Attr(x, "id"),
        Level = IntAttr(x, "level", 1),
        Requirements = OptAttr(x, "requirements"),
    };
}
public sealed class SelectRule : Rule
{
    public string Type { get; init; } = "";
    public string Name { get; init; } = "";
    public string Supports { get; init; } = "";
    public int Number { get; init; } = 1;

    public static new SelectRule FromXml(XElement x) => new()
    {
        Type = Attr(x, "type"),
        Name = Attr(x, "name"),
        Supports = Attr(x, "supports"),
        Number = IntAttr(x, "number", 1),
        Level = IntAttr(x, "level", 1),
        Requirements = OptAttr(x, "requirements"),
    };
}
public sealed class StatRule : Rule
{
    public string Name { get; init; } = "";
    public string Value { get; init; } = "";
    public string? Bonus { get; init; }

    public static new StatRule FromXml(XElement x) => new()
    {
        Name = Attr(x, "name"),
        Value = Attr(x, "value"),
        Bonus = OptAttr(x, "bonus"),
        Level = IntAttr(x, "level", 1),
        Requirements = OptAttr(x, "requirements"),
    };
}