using System.Text.Json;
using System.Text.RegularExpressions;

namespace Fundortzettel.Logik;

/// <summary>Eintrag des Mineralverzeichnisses.</summary>
public record Mineral(string Name, string Formel, string System, string[] Synonyme);

/// <summary>Vorschlag für ein Eingabefeld.</summary>
public record Vorschlag(string Name, string Hinweis);

/// <summary>Mineralnamen mit Synonymen: Kalkspat und Calcit gelten als dasselbe.</summary>
public partial class Mineralverzeichnis {

    // Gebräuchliche Sammlernamen ohne eindeutigen Eintrag in Wikidata.
    // „Stilbit“ in alter Literatur meint oft Heulandit, deshalb hier bewusst nur Desmin = Stilbit.
    private static readonly Dictionary<string, string> zusatzSynonyme = new() {
        ["desmin"] = "Stilbit", ["schwarzer turmalin"] = "Schörl", ["brauneisen"] = "Limonit", ["brauneisenerz"] = "Limonit",
        ["malakon"] = "Zirkon", ["bleiglanz"] = "Galenit", ["zinkblende"] = "Sphalerit", ["kupferlasur"] = "Azurit"
    };

    // Elemente und Sammelbegriffe, die in der Liste der Mineralarten fehlen
    private static readonly string[] zusatzNamen = ["Kupfer", "Silber", "Gold", "Wismut", "Arsen", "Antimon", "Schwefel", "Platin", "Quecksilber",
        "Eisen", "Blei", "Tellur", "Chlorit", "Kalifeldspat", "Feldspat", "Granat", "Glimmer", "Turmalin", "Limonit", "Wad", "Zeolith"];

    private readonly Dictionary<string, Mineral> hauptnamen = [];
    private readonly Dictionary<string, HashSet<Mineral>> synonyme = [];
    private readonly HashSet<string> stammnamen = [];

    [GeneratedRegex(@"-(?:\([^()]+\)|(?:[A-Z][a-z]?)+)$")]
    private static partial Regex Endung();

    /// <summary>Lädt das mitgelieferte Verzeichnis.</summary>
    public Mineralverzeichnis() {
        foreach (var zeile in Ressourcen.LeseJson<string[][]>("minerale.json")) {
            var mineral = new Mineral(zeile[0], zeile[1], zeile[2], zeile[3].Split('|', StringSplitOptions.RemoveEmptyEntries));
            hauptnamen.TryAdd(Text.Klein(mineral.Name), mineral);

            foreach (var synonym in mineral.Synonyme) {
                var klein = Text.Klein(synonym);

                if (!synonyme.TryGetValue(klein, out var eintraege)) {
                    synonyme[klein] = eintraege = [];
                }

                eintraege.Add(mineral);
            }

            if (Endung().IsMatch(mineral.Name)) {
                stammnamen.Add(GetStamm(mineral.Name));
            }
        }

        foreach (var name in zusatzNamen) {
            var klein = Text.Klein(name);

            if (!hauptnamen.ContainsKey(klein) && !synonyme.ContainsKey(klein)) {
                hauptnamen[klein] = new Mineral(name, "", "", []);
            }
        }
    }

    /// <summary>Schlägt einen Namen nach. Mehrdeutige Synonyme liefern null, statt zu raten.</summary>
    public Mineral? FindeMineral(string name) {
        var klein = Text.Klein(name);

        if (zusatzSynonyme.TryGetValue(klein, out var ersatz)) {
            klein = Text.Klein(ersatz);
        }

        if (hauptnamen.TryGetValue(klein, out var mineral)) {
            return mineral;
        }

        return synonyme.TryGetValue(klein, out var treffer) && treffer.Count == 1 ? treffer.First() : null;
    }

    /// <summary>Ist der Name bekannt, auch als mehrdeutiges Synonym oder ohne Endung wie „Monazit“?</summary>
    public bool IstMineral(string name) {
        var klein = Text.Klein(name);
        return klein != "" && (zusatzSynonyme.ContainsKey(klein) || hauptnamen.ContainsKey(klein) || synonyme.ContainsKey(klein) || stammnamen.Contains(klein));
    }

    /// <summary>Einheitlicher Schlüssel: Kalkspat und Calcit ergeben denselben.</summary>
    public string GetSchluessel(string name) {
        var ersatz = zusatzSynonyme.GetValueOrDefault(Text.Klein(name), name);
        return Text.Klein(FindeMineral(name)?.Name ?? ersatz);
    }

    /// <summary>Gleiches Mineral? „Allanit“ passt zu „Allanit-(Ce)“, aber „Allanit-(Ce)“ nicht zu „Allanit-(La)“.</summary>
    public bool IstGleichesMineral(string a, string b) {
        var links = GetSchluessel(a);
        var rechts = GetSchluessel(b);

        if (links == "" || rechts == "") {
            return false;
        }

        if (links == rechts) {
            return true;
        }

        // Nur wenn mindestens eine Seite ohne Endung angegeben ist, reicht der Stamm
        var stammLinks = GetStamm(FindeMineral(a)?.Name ?? links);
        var stammRechts = GetStamm(FindeMineral(b)?.Name ?? rechts);
        return stammLinks == stammRechts && (links == stammLinks || rechts == stammRechts);
    }

    /// <summary>Vorschläge zum getippten Anfang; Namen aus der eigenen Sammlung zuerst.</summary>
    public List<Vorschlag> GetVorschlaege(string anfang, IEnumerable<string> eigene, int anzahl) {
        var suche = Text.Klein(anfang);

        if (suche.Length < 2) {
            return [];
        }

        var kandidaten = eigene.Where(name => Text.Klein(name).StartsWith(suche, StringComparison.Ordinal)).Select(name => new Vorschlag(name, "in deiner Sammlung"));

        // Genauer Treffer vor längeren Namen
        if (hauptnamen.TryGetValue(suche, out var genau)) {
            kandidaten = kandidaten.Append(new Vorschlag(genau.Name, genau.Formel));
        }

        kandidaten = kandidaten
            .Concat(hauptnamen.Where(e => e.Key.StartsWith(suche, StringComparison.Ordinal)).Select(e => new Vorschlag(e.Value.Name, e.Value.Formel)))
            .Concat(synonyme.Where(e => e.Key.StartsWith(suche, StringComparison.Ordinal))
                .SelectMany(e => e.Value.Select(m => new Vorschlag(m.Synonyme.First(s => Text.Klein(s) == e.Key), "= " + m.Name))));

        return kandidaten.DistinctBy(v => Text.Klein(v.Name)).Take(anzahl).ToList();
    }

    private static string GetStamm(string name) => Text.Klein(Endung().Replace(name.Trim(), ""));
}
