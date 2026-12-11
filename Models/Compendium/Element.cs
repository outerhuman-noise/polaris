using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace Polaris.Models.Compendium;

// <element name="Aasimar" type="Race" source="Player’s Handbook (2024)" id="ID_...">
public sealed class Element
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public string Type { get; init; } = "";          // e.g. Race, Racial Trait, Language, Grants
    public string Source { get; init; } = "";
    public string Description { get; init; } = "";   // raw markup (<p>, <strong>...), kept for display
    public string? Requirements { get; init; }
    public SheetInfo? Sheet { get; init; }
    public IReadOnlyList<string> Supports { get; init; } = [];
    public IReadOnlyDictionary<string, string> Setters { get; init; } = new Dictionary<string, string>();   // e.g. "hd" → "d12"
    public IReadOnlyList<Rule> Rules { get; init; } = [];

    public static Element FromXml(XElement x) => new()
    {
        Id = (string?)x.Attribute("id") ?? "",
        Name = (string?)x.Attribute("name") ?? "",
        Type = (string?)x.Attribute("type") ?? "",
        Source = (string?)x.Attribute("source") ?? "",

        Description = string.Concat(x.Element("description")?.Nodes() ?? []),

        Requirements = (string?)x.Element("requirements"),

        Sheet = x.Element("sheet") is { } s ? SheetInfo.FromXml(s) : null,

        Supports = ((string?)x.Element("supports") ?? "")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries),

        // <setters><set name="hd">d12</set></setters> → { "hd": "d12" }  (if a name repeats, the last one wins)
        Setters = x.Element("setters")?.Elements("set")
                   .Where(s => !string.IsNullOrEmpty((string?)s.Attribute("name")))
                   .GroupBy(s => (string)s.Attribute("name")!)
                   .ToDictionary(g => g.Key, g => g.Last().Value)
                  ?? new Dictionary<string, string>(),

        Rules = x.Element("rules")?.Elements()
                 .Select(Rule.FromXml)
                 .OfType<Rule>()
                 .ToList() ?? [],
    };

    public override string ToString() => $"{Type}: {Name} ({Id})";
}
