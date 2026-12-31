using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Numerics;
using System.Runtime.InteropServices;

namespace Fundortzettel.Logik;

/// <summary>Kristallform aus trachten.json: Körper mit Umkugelradius 1, z zeigt nach oben. Berechnet von Werkzeug\formen.js.</summary>
public record Tracht(string Id, string Name, string System, string[] Minerale, float Drehung, float Neigung, float[][][] Flaechen, float[][][] Kanten);

/// <summary>Zeichnet Kristallformen wie im Lehrbuch: vordere Kanten durchgezogen, verdeckte gestrichelt.</summary>
public class Kristallzeichner {
    private const int KANTENSCHRITTE = 24;
    private const float TIEFENSPIEL = 0.004f;

    private readonly Vector3[][] flaechen;
    private readonly Vector3[] normalen;
    private readonly (Vector3 Von, Vector3 Bis)[] kanten;

    public Kristallzeichner(Tracht tracht) {
        flaechen = tracht.Flaechen.Select(f => f.Select(LeseVektor).ToArray()).ToArray();
        normalen = flaechen.Select(GetNormale).ToArray();
        kanten = tracht.Kanten.Select(k => (LeseVektor(k[0]), LeseVektor(k[1]))).ToArray();
    }

    /// <summary>Zeichnet den Kristall mittig ins Feld.</summary>
    /// <param name="drehung">Winkel um die senkrechte Achse in Grad.</param>
    /// <param name="neigung">Blick von oben in Grad.</param>
    /// <param name="fuellend">true nutzt das Feld ganz aus; false hält beim Drehen den Maßstab gleich.</param>
    public void Zeichne(Graphics g, Rectangle feld, float drehung, float neigung, bool fuellend) {
        var blick = GetBlick(drehung, neigung);
        var ecken = flaechen.Select(f => f.Select(p => Vector3.Transform(p, blick)).ToArray()).ToArray();
        var richtungen = normalen.Select(n => Vector3.TransformNormal(n, blick)).ToArray();

        // Danach gilt: x nach rechts, y nach unten, z zum Betrachter
        var (massstab, mitte) = GetMassstab(ecken, feld, fuellend);
        PointF ZuBild(Vector3 p) => new(mitte.X + p.X * massstab, mitte.Y + p.Y * massstab);

        using (var toenung = ZeichneFlaechen(ecken, richtungen, feld, mitte, massstab)) {
            g.DrawImageUnscaled(toenung, feld.Location);
        }

        var staerke = Math.Max(1f, Math.Min(feld.Width, feld.Height) / 130f);
        using var vorn = new Pen(Color.FromArgb(28, 38, 51), staerke * 1.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        using var hinten = new Pen(Color.FromArgb(140, 28, 38, 51), staerke * 0.8f) { DashPattern = [4, 3] };
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Erst alle verdeckten Stücke, darüber die sichtbaren
        var stuecke = kanten.SelectMany(k => TeileKante(Vector3.Transform(k.Von, blick), Vector3.Transform(k.Bis, blick), ecken, richtungen)).ToList();

        foreach (var (von, bis, sichtbar) in stuecke.OrderBy(s => s.Sichtbar)) {
            g.DrawLine(sichtbar ? vorn : hinten, ZuBild(von), ZuBild(bis));
        }
    }

    /// <summary>Kleines Bild für die Auswahlliste, in der gewohnten Ansicht.</summary>
    public static Bitmap ErzeugeSymbol(Tracht tracht, int groesse, Color hintergrund) {
        var bild = new Bitmap(groesse, groesse);
        using var g = Graphics.FromImage(bild);
        g.Clear(hintergrund);
        new Kristallzeichner(tracht).Zeichne(g, new Rectangle(0, 0, groesse, groesse), tracht.Drehung, tracht.Neigung, true);
        return bild;
    }

    private static Vector3 LeseVektor(float[] v) => new(v[0], v[1], v[2]);

    private static Vector3 GetNormale(Vector3[] flaeche) {
        var summe = Vector3.Zero;

        for (var n = 0; n < flaeche.Length; n++) {
            summe += Vector3.Cross(flaeche[n], flaeche[(n + 1) % flaeche.Length]);
        }

        return Vector3.Normalize(summe);
    }

    private static Matrix4x4 GetBlick(float drehung, float neigung) {
        var (sd, cd) = MathF.SinCos(drehung * MathF.PI / 180);
        var (sn, cn) = MathF.SinCos(neigung * MathF.PI / 180);
        var rechts = new Vector3(cd, sd, 0);
        var betrachter = new Vector3(-sd * cn, cd * cn, sn);

        // Der Kristall steht im rechtshändigen System, deshalb blickt man entgegen der y-Achse auf ihn
        rechts = -rechts;
        var oben = Vector3.Cross(betrachter, rechts);
        return new Matrix4x4(rechts.X, -oben.X, betrachter.X, 0, rechts.Y, -oben.Y, betrachter.Y, 0, rechts.Z, -oben.Z, betrachter.Z, 0, 0, 0, 0, 1);
    }

    private static (float Massstab, PointF Mitte) GetMassstab(Vector3[][] ecken, Rectangle feld, bool fuellend) {
        var platz = Math.Min(feld.Width, feld.Height) * 0.9f;
        var mitte = new PointF(feld.X + feld.Width / 2f, feld.Y + feld.Height / 2f);

        if (!fuellend) {
            return (platz / 2, mitte);
        }

        var alle = ecken.SelectMany(f => f).ToList();
        float links = alle.Min(p => p.X), rechts = alle.Max(p => p.X), oben = alle.Min(p => p.Y), unten = alle.Max(p => p.Y);
        var massstab = platz / Math.Max(rechts - links, unten - oben);
        return (massstab, new PointF(mitte.X - (links + rechts) / 2 * massstab, mitte.Y - (oben + unten) / 2 * massstab));
    }

    /// <summary>Tönt die sichtbaren Flächen. Je Bildpunkt gewinnt die vorderste, so stimmen auch sich durchdringende Zwillinge.</summary>
    private static Bitmap ZeichneFlaechen(Vector3[][] ecken, Vector3[] richtungen, Rectangle feld, PointF mitte, float massstab) {
        int breite = Math.Max(1, feld.Width), hoehe = Math.Max(1, feld.Height);
        var farben = new int[breite * hoehe];
        var tiefen = new float[breite * hoehe];
        Array.Fill(tiefen, float.MinValue);
        var licht = Vector3.Normalize(new Vector3(-0.4f, -0.6f, 0.7f));

        for (var f = 0; f < ecken.Length; f++) {
            var n = richtungen[f];

            if (n.Z <= 1e-4f) {
                continue;
            }

            var hell = (int)(250 - (1 - Math.Max(0, Vector3.Dot(n, licht))) * 62);
            var farbe = Color.FromArgb(hell - 14, hell - 5, hell).ToArgb();
            var punkte = ecken[f].Select(p => new Vector2(mitte.X - feld.X + p.X * massstab, mitte.Y - feld.Y + p.Y * massstab)).ToArray();
            var abstand = Vector3.Dot(n, ecken[f][0]);

            for (var y = Math.Max(0, (int)punkte.Min(p => p.Y)); y <= Math.Min(hoehe - 1, (int)punkte.Max(p => p.Y)); y++) {
                // Schnitt der Bildzeile mit der konvexen Fläche
                float von = float.MaxValue, bis = float.MinValue;

                for (var k = 0; k < punkte.Length; k++) {
                    Vector2 a = punkte[k], b = punkte[(k + 1) % punkte.Length];

                    if (a.Y > y + 0.5f != b.Y > y + 0.5f) {
                        var x = a.X + (y + 0.5f - a.Y) / (b.Y - a.Y) * (b.X - a.X);
                        von = Math.Min(von, x);
                        bis = Math.Max(bis, x);
                    }
                }

                for (var x = Math.Max(0, (int)MathF.Ceiling(von - 0.5f)); x < bis - 0.5f && x < breite; x++) {
                    var ort = new Vector2((x + 0.5f + feld.X - mitte.X) / massstab, (y + 0.5f + feld.Y - mitte.Y) / massstab);
                    var tiefe = (abstand - n.X * ort.X - n.Y * ort.Y) / n.Z;

                    if (tiefe > tiefen[y * breite + x]) {
                        tiefen[y * breite + x] = tiefe;
                        farben[y * breite + x] = farbe;
                    }
                }
            }
        }

        var bild = new Bitmap(breite, hoehe, PixelFormat.Format32bppArgb);
        var speicher = bild.LockBits(new Rectangle(0, 0, breite, hoehe), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
        Marshal.Copy(farben, 0, speicher.Scan0, farben.Length);
        bild.UnlockBits(speicher);
        return bild;
    }

    /// <summary>Teilt eine Kante in sichtbare und verdeckte Stücke.</summary>
    private static IEnumerable<(Vector3 Von, Vector3 Bis, bool Sichtbar)> TeileKante(Vector3 von, Vector3 bis, Vector3[][] ecken, Vector3[] richtungen) {
        var beginn = 0;
        var sichtbar = IstSichtbar(Vector3.Lerp(von, bis, 0.5f / KANTENSCHRITTE), ecken, richtungen);

        for (var n = 1; n <= KANTENSCHRITTE; n++) {
            var naechste = n < KANTENSCHRITTE && IstSichtbar(Vector3.Lerp(von, bis, (n + 0.5f) / KANTENSCHRITTE), ecken, richtungen);

            if (n < KANTENSCHRITTE && naechste == sichtbar) {
                continue;
            }

            yield return (Vector3.Lerp(von, bis, (float)beginn / KANTENSCHRITTE), Vector3.Lerp(von, bis, (float)n / KANTENSCHRITTE), sichtbar);
            (beginn, sichtbar) = (n, naechste);
        }
    }

    /// <summary>Verdeckt ist ein Punkt, wenn eine dem Betrachter zugewandte Fläche davor liegt.</summary>
    private static bool IstSichtbar(Vector3 punkt, Vector3[][] ecken, Vector3[] richtungen) {
        for (var f = 0; f < ecken.Length; f++) {
            var n = richtungen[f];

            if (n.Z <= 1e-4f || Vector3.Dot(n, ecken[f][0] - punkt) / n.Z <= TIEFENSPIEL / n.Z) {
                continue;
            }

            if (IstDarin(punkt, ecken[f])) {
                return false;
            }
        }

        return true;
    }

    private static bool IstDarin(Vector3 punkt, Vector3[] flaeche) {
        bool links = false, rechts = false;

        for (var k = 0; k < flaeche.Length; k++) {
            Vector3 a = flaeche[k], b = flaeche[(k + 1) % flaeche.Length];
            var seite = (b.X - a.X) * (punkt.Y - a.Y) - (b.Y - a.Y) * (punkt.X - a.X);
            links |= seite > 1e-5f;
            rechts |= seite < -1e-5f;
        }

        return !(links && rechts);
    }
}
