using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using Polaris.Models.Compendium;

namespace Polaris.Services;

/// <summary>
/// Reads every .xml file in a folder (and its subfolders) and returns each &lt;element&gt; as an Element.
/// A file that fails to parse is recorded in Errors and skipped.
/// </summary>
public sealed class ElementLoader
{
    public List<string> Errors { get; } = [];

    public IEnumerable<Element> LoadFolder(string folder)
    {
        if (!Directory.Exists(folder)) { Errors.Add($"Folder not found: {folder}"); yield break; }

        foreach (var path in Directory.EnumerateFiles(folder, "*.xml", SearchOption.AllDirectories))
        {
            XDocument doc;
            try { doc = XDocument.Load(path); }
            catch (XmlException ex) { Errors.Add($"{Path.GetFileName(path)}: {ex.Message}"); continue; }

            foreach (var x in doc.Root?.Elements("element") ?? [])
                yield return Element.FromXml(x);
        }
    }
}
