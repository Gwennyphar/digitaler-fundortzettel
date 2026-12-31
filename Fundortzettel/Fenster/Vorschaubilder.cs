using Fundortzettel.Logik;
using Fundortzettel.Modelle;
using ImageMagick;

namespace Fundortzettel.Fenster;

/// <summary>Kleine Bilder für die Liste: das Titelfoto, sonst die Kristallform. Fotos werden im Hintergrund geladen.</summary>
public sealed class Vorschaubilder : IDisposable {
    private const int HOECHSTENS = 1000;

    private readonly Dictionary<string, Bitmap?> bilder = [];
    private readonly HashSet<string> unterwegs = [];
    private readonly SemaphoreSlim gleichzeitig = new(3);
    private int durchgang;

    /// <summary>Ein weiteres Foto ist geladen, die Liste kann neu zeichnen.</summary>
    public event EventHandler? Geladen;

    /// <summary>Nach Änderungen an Fotos aufrufen: Unter demselben Namen kann ein anderes Bild liegen.</summary>
    public void Leere() {
        durchgang++;
        unterwegs.Clear();

        foreach (var bild in bilder.Values) {
            bild?.Dispose();
        }

        bilder.Clear();
    }

    /// <summary>Liefert das Bild oder null, solange es noch geladen wird.</summary>
    public Bitmap? Hole(Stufe stufe, Fotoablage ablage, int groesse) {
        if (stufe.Fotos.Count > 0) {
            var datei = stufe.Fotos[0].Datei;

            if (bilder.TryGetValue(datei, out var foto)) {
                return foto;
            }

            if (unterwegs.Add(datei)) {
                _ = LadeAsync(datei, ablage, groesse);
            }

            return null;
        }

        if (stufe.Tracht.Select(Formen.Finde).FirstOrDefault(f => f != null) is not { } form) {
            return null;
        }

        var schluessel = "form|" + form.Id;

        if (!bilder.TryGetValue(schluessel, out var zeichnung)) {
            bilder[schluessel] = zeichnung = Kristallzeichner.ErzeugeSymbol(form, groesse, Color.Transparent);
        }

        return zeichnung;
    }

    private async Task LadeAsync(string datei, Fotoablage ablage, int groesse) {
        var meiner = durchgang;
        await gleichzeitig.WaitAsync();
        Bitmap? bild = null;

        try {
            // Beim schnellen Blättern nichts mehr laden, was schon überholt ist
            if (meiner == durchgang) {
                bild = await Task.Run(() => ablage.Lese(datei) is { } inhalt ? Fotoablage.ErzeugeAusschnitt(inhalt, groesse) : null);
            }
        } catch (Exception fehler) when (fehler is IOException or UnauthorizedAccessException or MagickException) {
            // Fehlende und kaputte Fotos meldet die große Vorschau, die Liste bleibt an dieser Stelle leer
        } finally {
            gleichzeitig.Release();
        }

        if (meiner != durchgang) {
            bild?.Dispose();
            return;
        }

        if (bilder.Count >= HOECHSTENS) {
            Leere();
        }

        bilder[datei] = bild;
        unterwegs.Remove(datei);
        Geladen?.Invoke(this, EventArgs.Empty);
    }

    public void Dispose() => Leere();
}
