using System.Collections.Generic;
using Polaris.Models.Compendium;

namespace Polaris.Services;

/// <summary>
/// All loaded elements, looked up by id (for following grants) or by type (for pickers and selects).
/// </summary>
public sealed class ElementIndex
{
    private readonly Dictionary<string, Element> _byId = [];
    private readonly Dictionary<string, List<Element>> _byType = [];

    public List<string> Warnings { get; } = [];
    public int Count => _byId.Count;

    public void AddRange(IEnumerable<Element> elements)
    {
        foreach (var e in elements) Add(e);
    }

    public void Add(Element e)
    {
        if (!_byId.TryAdd(e.Id, e)) { Warnings.Add($"Duplicate id {e.Id} ({e.Name}): kept the first"); return; }
        if (!_byType.TryGetValue(e.Type, out var list)) _byType[e.Type] = list = [];
        list.Add(e);
    }

    public Element? Get(string id) => _byId.GetValueOrDefault(id);
    public IReadOnlyList<Element> OfType(string type) => _byType.TryGetValue(type, out var l) ? l : [];
    public IEnumerable<string> Types => _byType.Keys;
}
