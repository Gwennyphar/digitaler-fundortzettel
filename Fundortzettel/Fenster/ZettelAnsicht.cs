using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using Fundortzettel.Modelle;

namespace Fundortzettel.Fenster;

/// <summary>Zeigt die Angaben einer Stufe als Fundortzettel mit Doppelrahmen, wie er in alten Sammlungen in der Dose liegt.</summary>
public class ZettelAnsicht : Control {
    private const float GROESSTE_SCHRIFT = 12, KLEINSTE_SCHRIFT = 7;

    private Stufe? stufe;

    public ZettelAnsicht() {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    /// <summary>Gezeigte Stufe; null zeigt einen leeren Zettel.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Stufe? Stufe {
        get => stufe;
        set {
            stufe = value;
            Text = string.Join(Environment.NewLine, GetZeilen().Select(z => z.Text));
            Invalidate();
        }
    }

    private sealed record Zeile(string Text, float Anteil, FontStyle Stil, bool Mittig, Color Farbe, float Abstand = 0);

    /// <summary>Oben mittig wie gedruckt: Mineral, Begleiter, Fundort. Darunter linksbündig, was der Sammler dazuschreibt.</summary>
    private List<Zeile> GetZeilen() {
        if (stufe == null) {
            return [];
        }

        var haupt = Logik.Text.SchreibeMinerale(stufe.Minerale.Take(1));
        var begleiter = Logik.Text.SchreibeMinerale(stufe.Minerale.Skip(1));
        var herkunft = string.Join(", ", new[] { stufe.Herkunft, stufe.Von, stufe.Datum }.Where(t => t != ""));
        var bestand = GetBestand(stufe);

        List<Zeile> zeilen = [
            new(haupt, 1.5f, FontStyle.Bold, true, Gestaltung.Tinte),
            new(begleiter == "" ? "" : "mit " + begleiter, 1, FontStyle.Italic, true, Gestaltung.TinteHell),
            new(stufe.Fundort, 1.1f, FontStyle.Regular, true, Gestaltung.Tinte, 0.5f),
            new(string.Join(", ", stufe.Tracht), 0.9f, FontStyle.Italic, true, Gestaltung.TinteHell, 0.3f),
            new(herkunft, 0.9f, FontStyle.Regular, false, Gestaltung.Tinte, 0.7f),
            new(Beschrifte("Preis: ", stufe.Preis), 0.9f, FontStyle.Regular, false, Gestaltung.Tinte),
            new(Beschrifte("Bestimmt durch ", stufe.Bestimmung), 0.9f, FontStyle.Regular, false, Gestaltung.Tinte),
            new(bestand, 0.9f, FontStyle.Regular, false, Gestaltung.Tinte),
            .. stufe.Abgaben.Select(a => new Zeile($"{a.Anzahl} weggegeben" + Beschrifte(" an ", a.An) + Beschrifte(", dafür ", a.Gegen), 0.9f, FontStyle.Regular, false, Gestaltung.Tinte)),
            new(stufe.Notiz, 0.9f, FontStyle.Italic, false, Gestaltung.TinteHell, 0.4f)
        ];
        return zeilen.Where(z => z.Text != "").ToList();

        static string Beschrifte(string titel, string wert) => wert == "" ? "" : titel + wert;
    }

    /// <summary>Ein einzelnes Stück ist der Normalfall und bleibt unerwähnt.</summary>
    private static string GetBestand(Stufe stufe) => stufe switch {
        { Anzahl: 0 } => "Weggegeben",
        { Anzahl: 1, Abzugeben: 0 } => "",
        { Anzahl: 1 } => "Abzugeben",
        { Abzugeben: 0 } => $"{stufe.Anzahl} Stück",
        _ => $"{stufe.Anzahl} Stück, {stufe.Abzugeben} abzugeben"
    };

    protected override void OnPaint(PaintEventArgs e) {
        base.OnPaint(e);
        var g = e.Graphics;
        var rand = LogicalToDeviceUnits(3);
        var blatt = Rectangle.Inflate(ClientRectangle, -rand, -rand);

        if (blatt.Width < 60 || blatt.Height < 40) {
            return;
        }

        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        ZeichneBlatt(g, blatt, rand);

        if (stufe == null) {
            return;
        }

        // Nummer klein in die Ecke, darunter der Text
        var innen = Rectangle.Inflate(blatt, -rand * 5, -rand * 4);
        using var nummernschrift = new Font("Arial", 8.5f);
        TextRenderer.DrawText(g, stufe.Nr, nummernschrift, innen, Gestaltung.Zettelrahmen, TextFormatFlags.Right | TextFormatFlags.Top | TextFormatFlags.NoPrefix);
        innen.Y += nummernschrift.Height;
        innen.Height -= nummernschrift.Height;

        var zeilen = GetZeilen();
        var punkt = GROESSTE_SCHRIFT;

        // Viel Text wird kleiner gesetzt, bis er auf den Zettel passt
        while (punkt > KLEINSTE_SCHRIFT && Setze(g, zeilen, innen, punkt, false) > innen.Height) {
            punkt -= 0.5f;
        }

        g.SetClip(innen);
        Setze(g, zeilen, innen, punkt, true);
        g.ResetClip();
    }

    private static void ZeichneBlatt(Graphics g, Rectangle blatt, int rand) {
        using var schatten = new SolidBrush(Color.FromArgb(28, Gestaltung.Tinte));
        using var papier = new SolidBrush(Gestaltung.Zettelpapier);
        g.FillRectangle(schatten, blatt.X + rand / 2, blatt.Y + rand / 2, blatt.Width, blatt.Height);
        g.FillRectangle(papier, blatt);

        // Doppelrahmen: außen kräftig, innen fein
        using var aussen = new Pen(Gestaltung.Zettelrahmen, Math.Max(1, rand / 2f));
        using var innen = new Pen(Gestaltung.Zettelrahmen, 1);
        g.DrawRectangle(aussen, Rectangle.Inflate(blatt, -rand, -rand));
        g.DrawRectangle(innen, Rectangle.Inflate(blatt, -rand * 2, -rand * 2));
    }

    /// <summary>Misst oder zeichnet die Zeilen.</summary>
    /// <returns>Benötigte Höhe.</returns>
    private static float Setze(Graphics g, List<Zeile> zeilen, Rectangle innen, float punkt, bool zeichne) {
        float y = innen.Y;

        foreach (var zeile in zeilen) {
            using var schrift = new Font(Gestaltung.ZIERSCHRIFT, punkt * zeile.Anteil, zeile.Stil);
            var art = TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | (zeile.Mittig ? TextFormatFlags.HorizontalCenter : TextFormatFlags.Left);
            y += zeile.Abstand * schrift.Height;
            var hoehe = TextRenderer.MeasureText(g, zeile.Text, schrift, new Size(innen.Width, int.MaxValue), art).Height;

            if (zeichne) {
                TextRenderer.DrawText(g, zeile.Text, schrift, new Rectangle(innen.X, (int)y, innen.Width, hoehe), zeile.Farbe, art);
            }

            y += hoehe;
        }

        return y - innen.Y;
    }
}
