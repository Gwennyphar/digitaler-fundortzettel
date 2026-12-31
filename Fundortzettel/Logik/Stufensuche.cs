using Fundortzettel.Modelle;

namespace Fundortzettel.Logik;

/// <summary>Auswahl neben dem Suchfeld. „Sammlung“ zeigt nur, was noch da ist; „Alles“ auch Weggegebenes.</summary>
public enum Stufenfilter { Sammlung, Abzugeben, Doppelt, Unsicher, Weggegeben, Alles }

/// <summary>Sucht in der Sammlung, Mineralnamen auch über ihre Synonyme.</summary>
public class Stufensuche(Mineralverzeichnis verzeichnis) {
    private readonly Dictionary<Stufe, string> suchtexte = [];

    /// <summary>Nach jeder Änderung an den Stufen aufrufen.</summary>
    public void Leere() => suchtexte.Clear();

    /// <summary>Alle Suchwörter müssen vorkommen; neueste Nummern zuerst, Doppelte nebeneinander.</summary>
    public List<Stufe> Finde(IReadOnlyList<Stufe> stufen, string suche, Stufenfilter filter) {
        var woerter = Text.Klein(suche).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var doppelte = filter == Stufenfilter.Doppelt ? GetDoppelte(stufen) : [];

        var treffer = stufen.Where(s => filter switch {
            Stufenfilter.Sammlung => s.Anzahl > 0,
            Stufenfilter.Abzugeben => s.Abzugeben > 0,
            Stufenfilter.Doppelt => doppelte.Contains(s),
            Stufenfilter.Unsicher => s.Anzahl > 0 && s.Minerale.Any(m => m.Unsicher),
            Stufenfilter.Weggegeben => s.Anzahl == 0 || s.Abgaben.Count > 0,
            _ => true
        }).Where(s => woerter.All(GetSuchtext(s).Contains));

        var sortiert = filter == Stufenfilter.Doppelt
            ? treffer.OrderBy(s => verzeichnis.GetSchluessel(s.Minerale[0].Name)).ThenBy(s => s.Fundort).ThenByDescending(s => Text.GetSortierschluessel(s.Nr), StringComparer.Ordinal)
            : treffer.OrderByDescending(s => Text.GetSortierschluessel(s.Nr), StringComparer.Ordinal);
        return sortiert.ToList();
    }

    /// <summary>Doppelt: mehrere Stücke desselben Hauptminerals vom selben Fundort.</summary>
    public HashSet<Stufe> GetDoppelte(IEnumerable<Stufe> stufen) => stufen
        .Where(s => s.Anzahl > 0 && s.Minerale.Count > 0)
        .GroupBy(s => (verzeichnis.GetSchluessel(s.Minerale[0].Name), Text.Klein(s.Fundort)))
        .Where(gruppe => gruppe.Sum(s => s.Anzahl) > 1)
        .SelectMany(gruppe => gruppe).ToHashSet();

    /// <summary>Antwort auf „Habe ich das?“; leer, wenn im Suchfeld kein Mineralname steht.</summary>
    public string GetAuskunft(IEnumerable<Stufe> stufen, string name) {
        name = name.Trim();

        if (!verzeichnis.IstMineral(name)) {
            return "";
        }

        var passende = stufen.Where(s => s.Minerale.Any(m => verzeichnis.IstGleichesMineral(m.Name, name))).ToList();
        var vorhandene = passende.Where(s => s.Anzahl > 0).ToList();
        var orte = vorhandene.Select(s => Text.Klein(s.Fundort)).Distinct().Count();
        var ortstext = orte == 1 ? "1 Fundort" : orte + " Fundorten";

        // Bei Synonymen den heutigen Namen dazuschreiben
        var heutiger = verzeichnis.FindeMineral(name)?.Name ?? name;
        var anzeige = Text.Klein(heutiger) == Text.Klein(name) ? heutiger : $"{name} ({heutiger})";

        if (vorhandene.Any(s => s.Minerale.Any(m => !m.Unsicher && verzeichnis.IstGleichesMineral(m.Name, name)))) {
            return $"Hast du: {anzeige} von {ortstext}.";
        }

        if (vorhandene.Count > 0) {
            return $"{anzeige} hast du nur mit unsicherer Bestimmung, von {ortstext}.";
        }

        return passende.Count > 0 ? $"{anzeige} hattest du, hast es aber weggegeben." : $"{anzeige} fehlt dir noch.";
    }

    private string GetSuchtext(Stufe s) {
        if (suchtexte.TryGetValue(s, out var text)) {
            return text;
        }

        var teile = new List<string> { s.Nr, s.Fundort, s.Bestimmung, s.Herkunft, s.Von, s.Datum, s.Notiz };
        teile.AddRange(s.Tracht);
        teile.AddRange(s.Abgaben.Select(a => a.An + " " + a.Gegen));

        foreach (var mineral in s.Minerale) {
            teile.Add(mineral.Name);

            if (verzeichnis.FindeMineral(mineral.Name) is { } eintrag) {
                teile.Add(eintrag.Name);
                teile.AddRange(eintrag.Synonyme);
            }
        }

        return suchtexte[s] = Text.Klein(string.Join(" ", teile));
    }
}
