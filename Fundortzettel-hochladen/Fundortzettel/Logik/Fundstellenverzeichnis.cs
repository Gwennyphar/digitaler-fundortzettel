using System.Globalization;
using System.IO.Compression;

namespace Fundortzettel.Logik;

/// <summary>Bergwerk oder Steinbruch aus dem Verzeichnis. Bei mehreren gleichnamigen im selben Land bleibt die Lage offen.</summary>
public record Fundstelle(string Name, string Land, double Lat, double Lon, bool IstEindeutig) {
    public string Fundort => Name + ", " + Land;
}

/// <summary>Rund 105.000 Bergwerke und Steinbrüche aus demselben Verzeichnis, das auch die Karte benutzt.</summary>
public class Fundstellenverzeichnis {
    private const int MINDESTLAENGE = 4;

    // Solche Einträge sagen ohne Eigennamen nichts über den Fundort
    private static readonly HashSet<string> nichtssagend = ["steinbruch", "grube", "bergwerk", "kiesgrube", "sandgrube", "tongrube", "quarry", "mine", "mines", "gravel pit", "pit", "carrière", "cava", "cantera", "mina"];

    // Das Einlesen dauert einen Moment und läuft deshalb einmalig im Hintergrund
    private static readonly Lazy<Task<Fundstellenverzeichnis>> geladenes = new(() => Task.Run(() => new Fundstellenverzeichnis(Path.Combine(AppContext.BaseDirectory, "Karte", "fundstellen.js"))));

    private readonly List<(string Suchtext, Fundstelle Stelle)> eintraege = [];

    /// <summary>Liest das Verzeichnis aus der Datei der Karte (gepackte Tabelle in einer JavaScript-Zeile).</summary>
    public Fundstellenverzeichnis(string datei) {
        var inhalt = File.ReadAllText(datei);
        var ende = inhalt.LastIndexOf('"');
        var beginn = inhalt.LastIndexOf('"', ende - 1) + 1;

        using var gepackt = new GZipStream(new MemoryStream(Convert.FromBase64String(inhalt[beginn..ende])), CompressionMode.Decompress);
        using var leser = new StreamReader(gepackt);
        var laender = Ressourcen.LeseJson<Dictionary<string, string>>("laender.json");
        var gruppen = new Dictionary<string, List<(string[] Spalten, string Land)>>();

        // Spalten: Name, Land, Breite und Länge mal 10.000, Art, weitere Namen
        while (leser.ReadLine() is { } zeile) {
            var spalten = zeile.Split('\t');

            if (spalten[4] != "M" || nichtssagend.Contains(Text.Klein(spalten[0]))) {
                continue;
            }

            var land = laender.GetValueOrDefault(spalten[1], spalten[1]);

            var schluessel = Text.Klein(spalten[0]) + "|" + land;

            if (!gruppen.TryGetValue(schluessel, out var gruppe)) {
                gruppen[schluessel] = gruppe = [];
            }

            gruppe.Add((spalten, land));
        }

        foreach (var gruppe in gruppen.Values) {
            var lagen = gruppe.Select(e => (Lat: int.Parse(e.Spalten[2], CultureInfo.InvariantCulture) / 1e4, Lon: int.Parse(e.Spalten[3], CultureInfo.InvariantCulture) / 1e4)).ToList();

            // Mehrere Quellen nennen dieselbe Grube oft leicht versetzt, das gilt noch als eine
            var eindeutig = lagen.All(l => Math.Abs(l.Lat - lagen[0].Lat) < 0.03 && Math.Abs(l.Lon - lagen[0].Lon) < 0.05);
            var stelle = new Fundstelle(gruppe[0].Spalten[0], gruppe[0].Land, lagen[0].Lat, lagen[0].Lon, eindeutig);
            var namen = gruppe.Select(e => e.Spalten[0] + " " + e.Spalten[5].Replace('|', ' ')).Distinct();
            eintraege.Add((" " + Text.Klein(string.Join(" ", namen) + " " + stelle.Land), stelle));
        }
    }

    /// <summary>Das fertig geladene Verzeichnis; null, solange es noch lädt oder die Datei fehlt.</summary>
    public static Fundstellenverzeichnis? Geladenes => geladenes.Value.IsCompletedSuccessfully ? geladenes.Value.Result : null;

    /// <summary>Beginnt mit dem Laden, ohne darauf zu warten.</summary>
    public static Task Lade() => geladenes.Value;

    /// <summary>Sucht nach Wortanfängen; Namen, die genauso beginnen wie die Eingabe, stehen vorn.</summary>
    public List<Fundstelle> Finde(string eingabe, int anzahl) {
        var suche = Text.Klein(eingabe.Replace(',', ' '));

        if (suche.Length < MINDESTLAENGE || anzahl <= 0) {
            return [];
        }

        var woerter = suche.Split(' ').Select(w => " " + w).ToArray();
        return eintraege.Where(e => woerter.All(w => e.Suchtext.Contains(w, StringComparison.Ordinal))).Select(e => e.Stelle)
            .OrderBy(s => Text.Klein(s.Name + " " + s.Land).StartsWith(suche, StringComparison.Ordinal) ? 0 : 1)
            .ThenBy(s => s.Name.Length).ThenBy(s => s.Fundort, StringComparer.CurrentCulture).Take(anzahl).ToList();
    }
}
