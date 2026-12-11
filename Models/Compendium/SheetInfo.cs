using System.Xml.Linq;

namespace Polaris.Models.Compendium;

// <sheet display="false" action="Action" usage="1/Long Rest"><description>...</description></sheet>
public sealed class SheetInfo
{
    public bool Display { get; init; } = true;
    public string? Action { get; init; }
    public string? Usage { get; init; }
    public string? Description { get; init; }

    public static SheetInfo FromXml(XElement x) => new()
    {
        Display = (string?)x.Attribute("display") != "false",
        Action = (string?)x.Attribute("action"),
        Usage = (string?)x.Attribute("usage"),
        Description = x.Element("description")?.Value,
    };
}
