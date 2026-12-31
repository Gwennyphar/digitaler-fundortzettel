using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Fundortzettel.Modelle;

namespace Fundortzettel.Logik;

/// <summary>Die Datei wurde seit dem Laden von einem anderen Programm geändert.</summary>
public class FremdeAenderungException() : Exception("Die Sammlungsdatei wurde inzwischen von einem anderen Programm geändert.");

/// <summary>Liest und schreibt die Sammlung im gewählten Ordner.</summary>
public class Sammlungsspeicher {
    public const string DATEINAME = "fundortzettel.json";
    private const int SICHERUNGEN = 10;

    private static readonly JsonSerializerOptions jsonOptionen = new(JsonSerializerDefaults.Web) {
        WriteIndented = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,

        // Umlaute lesbar speichern statt als \u00fc
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private string geladenerStand = "";

    /// <summary>Öffnet die Sammlung im Ordner; ohne Datei beginnt eine leere.</summary>
    public Sammlungsspeicher(string ordner) {
        Ordner = ordner;
        Fotos = new Fotoablage(Path.Combine(ordner, "fotos"));
        Sammlung = new Sammlung { Format = Sammlung.FORMAT };
        Lade();
    }

    public string Ordner { get; }
    public string Datei => Path.Combine(Ordner, DATEINAME);
    public Fotoablage Fotos { get; }
    public Sammlung Sammlung { get; private set; }

    /// <summary>Liest die Datei neu ein.</summary>
    public void Lade() {
        Sammlung = LeseDatei(Datei) ?? new Sammlung { Format = Sammlung.FORMAT };
        geladenerStand = Sammlung.Stand;
    }

    /// <summary>Schreibt die Sammlung. Die alte Fassung geht nie verloren, bevor die neue vollständig auf der Platte liegt.</summary>
    /// <param name="ueberschreibeFremdes">Auch dann schreiben, wenn die Datei inzwischen woanders geändert wurde.</param>
    public void Speichere(bool ueberschreibeFremdes = false) {
        Directory.CreateDirectory(Ordner);

        if (!ueberschreibeFremdes && (LeseDatei(Datei)?.Stand ?? "") != geladenerStand) {
            throw new FremdeAenderungException();
        }

        SichereAlteFassung(ueberschreibeFremdes);

        var alterStand = Sammlung.Stand;
        var zwischendatei = Datei + ".neu";
        Sammlung.Stand = DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'");

        try {
            File.WriteAllText(zwischendatei, JsonSerializer.Serialize(Sammlung, jsonOptionen));
            File.Move(zwischendatei, Datei, true);
            geladenerStand = Sammlung.Stand;
        } catch {
            Sammlung.Stand = alterStand;
            throw;
        }
    }

    /// <summary>Liest eine Sammlungsdatei; null, wenn sie fehlt oder leer ist.</summary>
    public static Sammlung? LeseDatei(string datei) {
        if (!File.Exists(datei)) {
            return null;
        }

        var text = File.ReadAllText(datei);

        if (string.IsNullOrWhiteSpace(text)) {
            return null;
        }

        Sammlung? sammlung;

        try {
            sammlung = JsonSerializer.Deserialize<Sammlung>(text, jsonOptionen);
        } catch (JsonException fehler) {
            throw new InvalidDataException("Die Datei ist beschädigt oder keine Sammlung: " + datei, fehler);
        }

        if (sammlung?.Format != Sammlung.FORMAT) {
            throw new InvalidDataException("Das ist keine Datei des Fundortzettels: " + datei);
        }

        if (sammlung.Version > 1) {
            throw new InvalidDataException("Die Datei stammt aus einer neueren Programmversion: " + datei);
        }

        BringeInOrdnung(sammlung);
        return sammlung;
    }

    /// <summary>Hängt Stufen an; schon vorhandene Kennungen und Nummern werden übersprungen.</summary>
    /// <returns>Zahl der übernommenen Stufen.</returns>
    public int UebernimmStufen(IEnumerable<Stufe> stufen) {
        var ids = Sammlung.Stufen.Select(s => s.Id).ToHashSet();
        var nummern = Sammlung.Stufen.Select(s => Text.Klein(s.Nr)).Where(nr => nr != "").ToHashSet();
        var vorher = Sammlung.Stufen.Count;

        foreach (var stufe in stufen) {
            var nummer = Text.Klein(stufe.Nr);

            if (!ids.Add(stufe.Id) || nummer != "" && !nummern.Add(nummer)) {
                continue;
            }

            Sammlung.Stufen.Add(stufe);
        }

        return Sammlung.Stufen.Count - vorher;
    }

    /// <summary>Einmal am Tag wird die vorige Fassung weggelegt, die letzten zehn bleiben.</summary>
    private void SichereAlteFassung(bool immer) {
        if (!File.Exists(Datei)) {
            return;
        }

        var ablage = Path.Combine(Ordner, "sicherungen");
        var ziel = Path.Combine(ablage, $"fundortzettel-{DateTime.Now.ToString(immer ? "yyyy-MM-dd-HHmmss" : "yyyy-MM-dd")}.json");

        if (File.Exists(ziel)) {
            return;
        }

        Directory.CreateDirectory(ablage);
        File.Copy(Datei, ziel);

        foreach (var alt in Directory.GetFiles(ablage, "fundortzettel-*.json").OrderDescending().Skip(SICHERUNGEN)) {
            File.Delete(alt);
        }
    }

    /// <summary>Fehlende Angaben (null in der Datei) durch leere ersetzen, damit der Rest des Programms sich darauf verlassen kann.</summary>
    private static void BringeInOrdnung(Sammlung sammlung) {
        sammlung.Stand ??= "";
        sammlung.Einstellungen ??= new Einstellungen();
        sammlung.Einstellungen.LetzteNummer ??= "";
        sammlung.Einstellungen.Serie ??= new Serie();
        sammlung.Stufen = (sammlung.Stufen ?? []).Where(s => s != null).ToList();

        sammlung.Orte = (sammlung.Orte ?? []).Where(o => !string.IsNullOrWhiteSpace(o?.Fundort)).ToList();

        foreach (var stufe in sammlung.Stufen) {
            stufe.Id = string.IsNullOrEmpty(stufe.Id) ? Stufe.ErzeugeId() : stufe.Id;
            stufe.Nr ??= "";
            stufe.Fundort ??= "";
            stufe.Bestimmung ??= "";
            stufe.Herkunft ??= "";
            stufe.Von ??= "";
            stufe.Preis ??= "";
            stufe.Datum ??= "";
            stufe.Notiz ??= "";
            stufe.Anzahl = Math.Max(0, stufe.Anzahl);
            stufe.Abzugeben = Math.Clamp(stufe.Abzugeben, 0, stufe.Anzahl);
            stufe.Tracht = (stufe.Tracht ?? []).Where(t => !string.IsNullOrWhiteSpace(t)).ToList();
            stufe.Minerale = (stufe.Minerale ?? []).Where(m => !string.IsNullOrWhiteSpace(m?.Name)).ToList();
            stufe.Abgaben = (stufe.Abgaben ?? []).Where(a => a != null).ToList();

            // Nur Dateinamen, nie Pfade
            stufe.Fotos = (stufe.Fotos ?? []).Where(f => !string.IsNullOrWhiteSpace(f?.Datei))
                .Select(f => new Foto { Datei = Path.GetFileName(f.Datei), Bildbreite = f.Bildbreite ?? "" }).Where(f => f.Datei != "").ToList();
        }
    }
}
