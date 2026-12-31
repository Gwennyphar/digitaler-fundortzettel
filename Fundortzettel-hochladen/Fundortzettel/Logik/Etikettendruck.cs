using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Drawing.Text;
using Fundortzettel.Modelle;

namespace Fundortzettel.Logik;

/// <summary>Druckt quadratische Etiketten auf A4, Kante an Kante mit dünnen Schnittlinien.</summary>
public class Etikettendruck : PrintDocument {
    private const float BLATT_BREITE = 210, BLATT_HOEHE = 297, RAND = 10, INNENRAND = 1;
    private const float KLEINSTE_SCHRIFT = 4, GROESSTE_SCHRIFT = 11;

    private readonly IReadOnlyList<Stufe> stufen;
    private readonly float kante;
    private int naechste;

    /// <param name="stufen">Je Eintrag ein Etikett.</param>
    /// <param name="kante">Kantenlänge in Millimetern.</param>
    public Etikettendruck(IReadOnlyList<Stufe> stufen, float kante) {
        this.stufen = stufen;
        this.kante = kante;
        DocumentName = "Etiketten";
        SetzeBlatt(this);
    }

    public int JeZeile => (int)((BLATT_BREITE - 2 * RAND) / kante);
    public int JeBlatt => JeZeile * (int)((BLATT_HOEHE - 2 * RAND) / kante);

    protected override void OnBeginPrint(PrintEventArgs e) {
        base.OnBeginPrint(e);
        naechste = 0;
    }

    protected override void OnPrintPage(PrintPageEventArgs e) {
        base.OnPrintPage(e);
        RichteAus(e, PrintController.IsPreview);
        ZeichneBlatt(e.Graphics!, naechste);
        naechste += JeBlatt;
        e.HasMorePages = naechste < stufen.Count;
    }

    /// <summary>Zeichnet ein Blatt ab der angegebenen Stufe; Maße in Millimetern.</summary>
    public void ZeichneBlatt(Graphics g, int erste) {
        var anzahl = Math.Min(JeBlatt, stufen.Count - erste);

        for (var n = 0; n < anzahl; n++) {
            var feld = new RectangleF(RAND + n % JeZeile * kante, RAND + n / JeZeile * kante, kante, kante);
            ZeichneSchnittlinie(g, feld);
            ZeichneEtikett(g, stufen[erste + n], feld);
        }
    }

    /// <summary>Schreibt so groß wie möglich, aber nie unter 4 Punkt.</summary>
    /// <returns>false, wenn der Text selbst in der kleinsten Schrift nicht passt.</returns>
    public static bool ZeichneEtikett(Graphics g, Stufe stufe, RectangleF feld) {
        var innen = RectangleF.Inflate(feld, -INNENRAND, -INNENRAND);
        var zeilen = GetZeilen(stufe);
        float klein = KLEINSTE_SCHRIFT, gross = GROESSTE_SCHRIFT;

        // Größte passende Schrift einkreisen
        while (gross - klein > 0.1f) {
            var mitte = (klein + gross) / 2;

            if (Setze(g, zeilen, innen, mitte, false)) {
                klein = mitte;
            } else {
                gross = mitte;
            }
        }

        return Setze(g, zeilen, innen, klein, true);
    }

    /// <summary>Blatt mit Quadraten verschiedener Größe zum Ausschneiden und Anprobieren.</summary>
    public static PrintDocument ErzeugeProbeblatt() {
        var blatt = new PrintDocument { DocumentName = "Probeblatt Etiketten" };
        SetzeBlatt(blatt);
        blatt.PrintPage += (_, e) => {
            RichteAus(e, blatt.PrintController.IsPreview);
            ZeichneProbeblatt(e.Graphics!);
        };
        return blatt;
    }

    /// <summary>Quadrate von 22 bis 27 mm und eine Strecke zum Nachmessen.</summary>
    public static void ZeichneProbeblatt(Graphics g) {
        using var schrift = new Font("Arial", 9);
        g.DrawString("Ausschneiden und ins Döschen legen. Das größte Quadrat, das locker hineinpasst, ist deine Etikettengröße.", schrift, Brushes.Black, RAND, RAND);

        for (var n = 0; n < 6; n++) {
            var mm = 22 + n;
            var feld = new RectangleF(RAND + n % 3 * 35, 25 + n / 3 * 35, mm, mm);
            ZeichneSchnittlinie(g, feld);
            using var mitte = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(mm + " mm", schrift, Brushes.Black, feld, mitte);
        }

        using var stift = new Pen(Color.Black, 0.2f);
        g.DrawLine(stift, RAND, 105, RAND + 100, 105);
        g.DrawLine(stift, RAND, 103, RAND, 107);
        g.DrawLine(stift, RAND + 100, 103, RAND + 100, 107);
        g.DrawString("Diese Linie muss genau 100 mm lang sein. Wenn nicht, im Druckdialog die Skalierung auf 100 % stellen.", schrift, Brushes.Black, RAND, 109);
    }

    private static void SetzeBlatt(PrintDocument blatt) {
        // Ohne Drucker gibt es keine Papierliste, A4 gilt trotzdem
        blatt.DefaultPageSettings.PaperSize = new PaperSize("A4", 827, 1169) { RawKind = (int)PaperKind.A4 };
        blatt.DefaultPageSettings.Landscape = false;
        blatt.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
        blatt.OriginAtMargins = false;
    }

    /// <summary>Stellt auf Millimeter um und gleicht den nicht bedruckbaren Rand des Druckers aus.</summary>
    private static void RichteAus(PrintPageEventArgs e, bool vorschau) {
        e.Graphics!.PageUnit = GraphicsUnit.Millimeter;

        if (!vorschau) {
            // Der Drucker zählt ab der bedruckbaren Fläche, in Hundertstel Zoll
            e.Graphics.TranslateTransform(-e.PageSettings.HardMarginX * 0.254f, -e.PageSettings.HardMarginY * 0.254f);
        }
    }

    private static void ZeichneSchnittlinie(Graphics g, RectangleF feld) {
        using var stift = new Pen(Color.Gray, 0.1f);
        g.DrawRectangle(stift, feld.X, feld.Y, feld.Width, feld.Height);
    }

    private static List<(string Text, FontStyle Stil, float Anteil)> GetZeilen(Stufe s) {
        var zeilen = new List<(string Text, FontStyle Stil, float Anteil)> {
            (Text.SchreibeMinerale(s.Minerale.Take(1)), FontStyle.Bold, 1),
            (s.Minerale.Count > 1 ? "mit " + Text.SchreibeMinerale(s.Minerale.Skip(1)) : "", FontStyle.Regular, 0.85f),
            (s.Fundort, FontStyle.Regular, 0.9f),
            (s.Nr, FontStyle.Regular, 0.8f)
        };
        return zeilen.Where(z => z.Text != "").ToList();
    }

    /// <summary>Misst die Zeilen in der angegebenen Schriftgröße und zeichnet sie auf Wunsch mittig ins Feld.</summary>
    private static bool Setze(Graphics g, List<(string Text, FontStyle Stil, float Anteil)> zeilen, RectangleF innen, float punkt, bool zeichne) {
        using var format = new StringFormat(StringFormat.GenericTypographic) { Alignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
        g.TextRenderingHint = TextRenderingHint.AntiAlias;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var hoehen = new List<float>();
        var passt = true;

        foreach (var (text, stil, anteil) in zeilen) {
            using var schrift = new Font("Arial", punkt * anteil, stil);
            hoehen.Add(g.MeasureString(text, schrift, new SizeF(innen.Width, 1000), format).Height);

            // Wörter sollen nicht mitten im Wort umbrechen
            passt &= text.Split(' ').All(wort => g.MeasureString(wort, schrift, PointF.Empty, format).Width <= innen.Width);
        }

        passt &= hoehen.Sum() <= innen.Height;

        if (!zeichne) {
            return passt;
        }

        var y = innen.Y + Math.Max(0, (innen.Height - hoehen.Sum()) / 2);

        for (var n = 0; n < zeilen.Count; n++) {
            using var schrift = new Font("Arial", punkt * zeilen[n].Anteil, zeilen[n].Stil);
            var platz = innen.Bottom - y;

            if (platz > 0) {
                g.DrawString(zeilen[n].Text, schrift, Brushes.Black, new RectangleF(innen.X, y, innen.Width, Math.Min(hoehen[n] + 0.1f, platz)), format);
            }

            y += hoehen[n];
        }

        return passt;
    }
}
