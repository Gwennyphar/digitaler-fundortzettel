using System.ComponentModel;
using System.Drawing.Printing;
using Fundortzettel.Logik;
using Fundortzettel.Modelle;

namespace Fundortzettel.Fenster;

/// <summary>Etiketten mit Vorschau drucken.</summary>
public partial class EtikettenFenster : Form {
    private readonly Sammlung sammlung;
    private readonly IReadOnlyList<Stufe> treffer;
    private readonly Stufe? gewaehlte;
    private readonly Func<bool> speichereSammlung;
    private Etikettendruck? druck;

    /// <param name="treffer">Die Stufen, die gerade im Hauptfenster stehen.</param>
    /// <param name="gewaehlte">Die im Hauptfenster markierte Stufe.</param>
    /// <param name="speichereSammlung">Schreibt die Sammlung und liefert false, wenn das nicht geklappt hat.</param>
    public EtikettenFenster(Sammlung sammlung, IReadOnlyList<Stufe> treffer, Stufe? gewaehlte, Func<bool> speichereSammlung) {
        InitializeComponent();
        this.sammlung = sammlung;
        this.treffer = treffer;
        this.gewaehlte = gewaehlte;
        this.speichereSammlung = speichereSammlung;

        numKante.Value = Math.Clamp((decimal)sammlung.Einstellungen.EtikettKante, numKante.Minimum, numKante.Maximum);
        cmbMenge.SelectedIndex = 0;
    }

    protected override void OnLoad(EventArgs e) {
        base.OnLoad(e);
        ZeigeVorschau();
    }

    /// <summary>Weggegebene Stufen brauchen kein Etikett.</summary>
    private List<Stufe> GetStufen() {
        IEnumerable<Stufe> stufen = cmbMenge.SelectedIndex switch {
            0 => sammlung.Stufen.Where(s => !s.Gedruckt),
            1 => gewaehlte == null ? [] : [gewaehlte],
            _ => treffer
        };
        return stufen.Where(s => s.Anzahl > 0).OrderBy(s => Logik.Text.GetSortierschluessel(s.Nr), StringComparer.Ordinal).ToList();
    }

    private void ZeigeVorschau() {
        if (!IsHandleCreated) {
            return;
        }

        var stufen = GetStufen();
        var etiketten = chkJeStueck.Checked ? stufen.SelectMany(s => Enumerable.Repeat(s, s.Anzahl)).ToList() : stufen;

        druck?.Dispose();
        druck = new Etikettendruck(etiketten, (float)numKante.Value);
        var blaetter = (etiketten.Count + druck.JeBlatt - 1) / druck.JeBlatt;

        // Ohne Etiketten gibt es nichts zu zeigen, die Vorschau würde sonst ein leeres Blatt anzeigen
        vorschau.Visible = btnDrucken.Enabled = etiketten.Count > 0;
        vorschau.Document = etiketten.Count > 0 ? druck : null;
        vorschau.StartPage = 0;
        numBlatt.Maximum = Math.Max(1, blaetter);
        numBlatt.Enabled = blaetter > 1;

        var zuVoll = ZaehleZuVolle(stufen);
        lblStand.Text = etiketten.Count == 0 ? "Keine Etiketten in dieser Auswahl."
            : $"{etiketten.Count} Etiketten auf {blaetter} {(blaetter == 1 ? "Blatt" : "Blättern")}" + (zuVoll > 0 ? $". Bei {zuVoll} ist der Text zu lang." : "");
    }

    private int ZaehleZuVolle(List<Stufe> stufen) {
        using var bild = new Bitmap(10, 10);
        bild.SetResolution(300, 300);
        using var g = Graphics.FromImage(bild);
        g.PageUnit = GraphicsUnit.Millimeter;
        return stufen.Count(s => !Etikettendruck.ZeichneEtikett(g, s, new RectangleF(0, 0, (float)numKante.Value, (float)numKante.Value)));
    }

    private bool Drucke(PrintDocument blatt) {
        using var dialog = new PrintDialog { Document = blatt, UseEXDialog = true, AllowSomePages = false };

        if (dialog.ShowDialog(this) != DialogResult.OK) {
            return false;
        }

        try {
            blatt.Print();
            return true;
        } catch (Exception fehler) when (fehler is InvalidPrinterException or Win32Exception) {
            MessageBox.Show(this, "Der Druck hat nicht geklappt.\n\n" + fehler.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    private void Drucken_Click(object? sender, EventArgs e) {
        var stufen = GetStufen();

        if (!Drucke(druck!)) {
            return;
        }

        if (MessageBox.Show(this, "Sind die Etiketten gut geworden?\n\nBei „Ja“ gelten sie als gedruckt und erscheinen unter „Noch nicht gedruckte“ erst wieder, wenn du die Stufe änderst.", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) {
            MarkiereGedruckt(stufen);
        }
    }

    /// <summary>Merkt sich, welche Etiketten schon gedruckt sind.</summary>
    private void MarkiereGedruckt(List<Stufe> stufen) {
        var neue = stufen.Where(s => !s.Gedruckt).ToList();
        neue.ForEach(s => s.Gedruckt = true);

        if (!speichereSammlung()) {
            neue.ForEach(s => s.Gedruckt = false);
        }

        ZeigeVorschau();
    }

    private void Probeblatt_Click(object? sender, EventArgs e) {
        using var blatt = Etikettendruck.ErzeugeProbeblatt();
        Drucke(blatt);
    }

    private void Auswahl_Changed(object? sender, EventArgs e) => ZeigeVorschau();
    private void Blatt_ValueChanged(object? sender, EventArgs e) => vorschau.StartPage = (int)numBlatt.Value - 1;

    protected override void OnFormClosed(FormClosedEventArgs e) {
        base.OnFormClosed(e);
        vorschau.Document = null;
        druck?.Dispose();

        // Eine geänderte Größe gilt ab jetzt immer
        if (sammlung.Einstellungen.EtikettKante != (double)numKante.Value) {
            sammlung.Einstellungen.EtikettKante = (double)numKante.Value;
            speichereSammlung();
        }
    }
}
