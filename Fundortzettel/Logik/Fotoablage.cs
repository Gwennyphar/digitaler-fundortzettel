using System.Text.RegularExpressions;
using Fundortzettel.Modelle;
using ImageMagick;

namespace Fundortzettel.Logik;

/// <summary>Foto im Eingabefenster: entweder schon abgelegt (Datei) oder neu (Inhalt).</summary>
public class Fotoentwurf {
    public string Datei { get; set; } = "";
    public byte[]? Inhalt { get; set; }
    public string Bildbreite { get; set; } = "";
}

/// <summary>Verkleinert Fotos, wandelt sie in WebP um und legt sie nach der Stufe benannt ab.</summary>
public partial class Fotoablage(string ordner) {
    private const uint KANTE = 2000;
    private const uint GUETE = 85;

    [GeneratedRegex(@"^( ([a-z]|\d+))?\.\w+$", RegexOptions.IgnoreCase)]
    private static partial Regex Namensrest();

    [GeneratedRegex(@"^(con|prn|aux|nul|com\d|lpt\d)$", RegexOptions.IgnoreCase)]
    private static partial Regex Geraetename();

    public string Ordner => ordner;

    /// <summary>Verkleinert auf höchstens 2000 Pixel und wandelt in WebP um. Aufnahmeort und andere versteckte Angaben fallen weg.</summary>
    public static byte[] Wandle(byte[] original) {
        using var bild = new MagickImage(original);

        // Passt schon: Bytes behalten, sonst leidet das Bild bei jedem Einlesen
        if (bild.Format == MagickFormat.WebP && Math.Max(bild.Width, bild.Height) <= KANTE && !bild.ProfileNames.Any()) {
            return original;
        }

        bild.AutoOrient();

        // Farben erst nach sRGB bringen, dann das Farbprofil mit den übrigen Angaben entfernen
        if (bild.GetColorProfile() != null) {
            bild.TransformColorSpace(ColorProfiles.SRGB);
        }

        bild.Strip();

        if (Math.Max(bild.Width, bild.Height) > KANTE) {
            bild.Resize(KANTE, KANTE);
        }

        bild.Quality = GUETE;
        return bild.ToByteArray(MagickFormat.WebP);
    }

    /// <summary>Liest ein Bild für die Anzeige, verkleinert auf die gewünschte Größe.</summary>
    public static Bitmap ErzeugeAnzeige(byte[] inhalt, int breite, int hoehe) {
        using var bild = new MagickImage(inhalt);

        if (bild.Width > breite || bild.Height > hoehe) {
            bild.Resize((uint)Math.Max(1, breite), (uint)Math.Max(1, hoehe));
        }

        // Die Kopie löst das Bild vom Datenstrom
        using var strom = new MemoryStream(bild.ToByteArray(MagickFormat.Png));
        using var geladen = new Bitmap(strom);
        return new Bitmap(geladen);
    }

    /// <summary>Quadratischer Ausschnitt aus der Bildmitte für kleine Vorschaubilder.</summary>
    public static Bitmap ErzeugeAusschnitt(byte[] inhalt, int kante) {
        using var bild = new MagickImage(inhalt);
        bild.Resize(new MagickGeometry((uint)kante, (uint)kante) { FillArea = true });
        bild.Extent((uint)kante, (uint)kante, Gravity.Center);

        using var strom = new MemoryStream(bild.ToByteArray(MagickFormat.Png));
        using var geladen = new Bitmap(strom);
        return new Bitmap(geladen);
    }

    /// <summary>Liest ein abgelegtes Foto; null, wenn die Datei fehlt.</summary>
    public byte[]? Lese(string datei) {
        var pfad = Path.Combine(ordner, datei);
        return File.Exists(pfad) ? File.ReadAllBytes(pfad) : null;
    }

    /// <summary>Legt die Fotos einer Stufe ab. Alte Dateien bleiben liegen, bis die Sammlung gespeichert ist.</summary>
    /// <returns>Die Einträge für die Stufe und die danach überflüssigen Dateien.</returns>
    public (List<Foto> Fotos, List<string> Alte) LegeAb(string nr, string id, IEnumerable<Fotoentwurf> entwuerfe) {
        var stamm = GetStamm(nr, id);
        var fotos = new List<Foto>();
        var alte = new List<string>();

        foreach (var entwurf in entwuerfe) {
            var datei = entwurf.Datei;

            if (entwurf.Inhalt != null) {
                datei = Schreibe(stamm, ".webp", entwurf.Inhalt);
            } else if (!PasstName(datei, stamm) && Lese(datei) is { } inhalt) {
                // Die Nummer der Stufe hat sich geändert, der Dateiname zieht nach
                alte.Add(datei);
                datei = Schreibe(stamm, Path.GetExtension(datei), inhalt);
            }

            fotos.Add(new Foto { Datei = datei, Bildbreite = entwurf.Bildbreite.Trim() });
        }

        return (fotos, alte);
    }

    /// <summary>Löscht Dateien, deren Inhalt schon unter neuem Namen liegt.</summary>
    public void Loesche(IEnumerable<string> dateien) {
        foreach (var datei in dateien) {
            File.Delete(Path.Combine(ordner, datei));
        }
    }

    /// <summary>Legt entfernte Fotos in den Unterordner „entfernt“, statt sie zu löschen.</summary>
    public void Entferne(IEnumerable<string> dateien) {
        var ablage = Path.Combine(ordner, "entfernt");

        foreach (var datei in dateien) {
            var quelle = Path.Combine(ordner, datei);

            if (!File.Exists(quelle)) {
                continue;
            }

            Directory.CreateDirectory(ablage);
            var ziel = Path.Combine(ablage, datei);

            if (File.Exists(ziel)) {
                ziel = Path.Combine(ablage, $"{Path.GetFileNameWithoutExtension(datei)} {DateTime.Now:yyyyMMdd-HHmmss-fff}{Path.GetExtension(datei)}");
            }

            File.Move(quelle, ziel);
        }
    }

    /// <summary>Nummer als Dateiname; unter Windows verbotene Zeichen werden ersetzt.</summary>
    public static string GetStamm(string nr, string id) {
        var stamm = string.Concat(nr.Select(z => Path.GetInvalidFileNameChars().Contains(z) ? '-' : z)).TrimEnd('.', ' ').Trim();

        if (Geraetename().IsMatch(stamm)) {
            stamm += "-";
        }

        return stamm == "" ? "ohne Nummer " + id : stamm;
    }

    private static bool PasstName(string datei, string stamm) =>
        datei.StartsWith(stamm, StringComparison.OrdinalIgnoreCase) && Namensrest().IsMatch(datei[stamm.Length..]);

    /// <summary>Schreibt unter dem nächsten freien Namen: MM-0001.webp, MM-0001 b.webp und so weiter.</summary>
    private string Schreibe(string stamm, string endung, byte[] inhalt) {
        Directory.CreateDirectory(ordner);

        for (var n = 0; ; n++) {
            var zusatz = n == 0 ? "" : " " + (n < 26 ? ((char)('a' + n)).ToString() : (n + 1).ToString());
            var datei = stamm + zusatz + endung;
            var pfad = Path.Combine(ordner, datei);

            if (File.Exists(pfad)) {
                continue;
            }

            File.WriteAllBytes(pfad, inhalt);
            return datei;
        }
    }
}
