using System.Diagnostics;
using Fundortzettel.Logik;
using Fundortzettel.Modelle;

namespace Fundortzettel.Fenster;

/// <summary>Hauptfenster: Suche, Liste der Stufen und Vorschau.</summary>
public partial class HauptFenster : Form {
    private const int ZEILENHOEHE = 52;

    private readonly Mineralverzeichnis verzeichnis = new();
    private readonly Stufensuche suche;
    private readonly Vorschaubilder vorschaubilder = new();
    private readonly KristallAnsicht grosserKristall = new() { Name = "grosserKristall", Dock = DockStyle.Fill, BackColor = Gestaltung.Hintergrund, DrehtNurUnterMaus = true, Visible = false };
    private readonly string? startordner;

    private Sammlungsspeicher? speicher;
    private List<Stufe> treffer = [];
    private int gezeigtesFoto;

    public HauptFenster(string? startordner) {
        InitializeComponent();
        Gestaltung.Wende(this, btnNeu);
        Gestaltung.WendeKopf(kopf);
        spalteMineral.DefaultCellStyle.Font = new Font("Segoe UI Semibold", Font.Size + 0.5f);
        bildFoto.Controls.Add(grosserKristall);
        vorschaubilder.Geladen += (_, _) => gitter.InvalidateColumn(spalteBild.Index);
        this.startordner = startordner;
        suche = new Stufensuche(verzeichnis);
        cmbFilter.DataSource = Enum.GetValues<Stufenfilter>();
    }

    protected override void OnLoad(EventArgs e) {
        base.OnLoad(e);

        // Zeilenhöhe an die Windows-Skalierung anpassen, das Vorschaubild ist quadratisch
        gitter.RowTemplate.Height = LogicalToDeviceUnits(ZEILENHOEHE);
        spalteBild.Width = gitter.RowTemplate.Height + LogicalToDeviceUnits(4);
    }

    protected override void OnShown(EventArgs e) {
        base.OnShown(e);

        if (startordner != null && Directory.Exists(startordner) && OeffneOrdner(startordner)) {
            return;
        }

        WaehleOrdner();
    }

    // ── Sammlungsordner ────────────────────────────────────────────────────

    private void WaehleOrdner() {
        using var dialog = new FolderBrowserDialog {
            Description = "Ordner für die Sammlung wählen. Dort liegen die Datei fundortzettel.json und die Fotos.",
            UseDescriptionForTitle = true,
            ShowNewFolderButton = true,
            InitialDirectory = speicher?.Ordner ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };

        if (dialog.ShowDialog(this) == DialogResult.OK) {
            OeffneOrdner(dialog.SelectedPath);
        }

        ZeigeStufen();
    }

    private bool OeffneOrdner(string ordner) {
        try {
            speicher = new Sammlungsspeicher(ordner);
            Programmeinstellungen.SchreibeOrdner(ordner);
        } catch (Exception fehler) when (IstDateifehler(fehler)) {
            ZeigeFehler("Der Ordner lässt sich nicht öffnen.", fehler);
            return false;
        }

        Text = "Fundortzettel – " + ordner;
        suche.Leere();
        vorschaubilder.Leere();
        ZeigeStufen();
        return true;
    }

    /// <summary>Speichert die Sammlung und fragt nach, falls ein anderes Programm die Datei geändert hat.</summary>
    /// <returns>false, wenn die Änderung nicht gespeichert ist.</returns>
    private bool Speichere() {
        try {
            speicher!.Speichere();
            return true;
        } catch (FremdeAenderungException) {
            var antwort = MessageBox.Show(this, "Die Sammlungsdatei wurde inzwischen von einem anderen Programm geändert.\n\n"
                + "Ja: den Stand der Datei laden. Deine letzte Änderung geht verloren.\nNein: die Datei mit dem Stand hier überschreiben. Die andere Fassung kommt in den Ordner „sicherungen“.",
                "Zwei verschiedene Stände", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            return antwort == DialogResult.Yes ? LadeNeu() : UeberschreibeDatei();
        } catch (Exception fehler) when (IstDateifehler(fehler)) {
            ZeigeFehler("Die Sammlung wurde nicht gespeichert.", fehler);
            return false;
        }
    }

    private bool LadeNeu() {
        try {
            speicher!.Lade();
        } catch (Exception fehler) when (IstDateifehler(fehler)) {
            ZeigeFehler("Die Datei lässt sich nicht lesen.", fehler);
        }

        return false;
    }

    private bool UeberschreibeDatei() {
        try {
            speicher!.Speichere(true);
            return true;
        } catch (Exception fehler) when (IstDateifehler(fehler)) {
            ZeigeFehler("Die Sammlung wurde nicht gespeichert.", fehler);
            return false;
        }
    }

    private static bool IstDateifehler(Exception fehler) => fehler is IOException or UnauthorizedAccessException or InvalidDataException;

    private void ZeigeFehler(string text, Exception fehler) => MessageBox.Show(this, text + "\n\n" + fehler.Message, "Fundortzettel", MessageBoxButtons.OK, MessageBoxIcon.Error);

    // ── Liste ──────────────────────────────────────────────────────────────

    /// <summary>Baut die Liste neu auf und behält die gewählte Stufe bei.</summary>
    private void ZeigeStufen(string? waehleId = null) {
        var stufen = speicher?.Sammlung.Stufen ?? [];
        var filter = cmbFilter.SelectedItem is Stufenfilter gewaehlt ? gewaehlt : Stufenfilter.Sammlung;
        waehleId ??= GetGewaehlte()?.Id;

        treffer = suche.Finde(stufen, txtSuche.Text, filter);
        lblAuskunft.Text = suche.GetAuskunft(stufen, txtSuche.Text);
        lblAuskunft.Visible = lblAuskunft.Text != "";

        // Beim Verkleinern der Liste darf keine Zeile mehr gewählt sein, die es nicht mehr gibt
        gitter.CurrentCell = null;
        gitter.RowCount = treffer.Count;
        gitter.Invalidate();

        var zeile = Math.Max(0, treffer.FindIndex(s => s.Id == waehleId));

        if (treffer.Count > 0) {
            gitter.CurrentCell = gitter[0, zeile];
        }

        var arten = treffer.Where(s => s.Anzahl > 0).SelectMany(s => s.Minerale).Where(m => !m.Unsicher).Select(m => verzeichnis.GetSchluessel(m.Name)).Distinct().Count();
        lblStand.Text = speicher == null ? "Noch kein Sammlungsordner gewählt."
            : stufen.Count == 0 ? "Noch keine Stufen. Mit „Neue Stufe“ geht es los."
            : $"{treffer.Count} {(treffer.Count == 1 ? "Eintrag" : "Einträge")}, {arten} {(arten == 1 ? "Mineral" : "Minerale")}";

        btnNeu.Enabled = btnKarte.Enabled = mnuKarte.Enabled = mnuEtiketten.Enabled = mnuNeu.Enabled = mnuUebernehmen.Enabled = mnuExplorer.Enabled = speicher != null;
        ZeigeVorschau();
    }

    private Stufe? GetGewaehlte() {
        var zeile = gitter.CurrentCell?.RowIndex ?? -1;
        return zeile >= 0 && zeile < treffer.Count ? treffer[zeile] : null;
    }

    private void Gitter_CellValueNeeded(object? sender, DataGridViewCellValueEventArgs e) {
        if (e.RowIndex >= treffer.Count) {
            return;
        }

        var stufe = treffer[e.RowIndex];
        var spalte = gitter.Columns[e.ColumnIndex];

        if (spalte == spalteBild) {
            e.Value = vorschaubilder.Hole(stufe, speicher!.Fotos, gitter.RowTemplate.Height - LogicalToDeviceUnits(8));
            return;
        }

        e.Value = spalte == spalteNr ? stufe.Nr
            : spalte == spalteMineral ? Logik.Text.SchreibeMinerale(stufe.Minerale.Take(1)) + (stufe.Anzahl > 1 ? $"  ×{stufe.Anzahl}" : "")
            : spalte == spalteBegleiter ? Logik.Text.SchreibeMinerale(stufe.Minerale.Skip(1))
            : stufe.Fundort;
    }

    private void Gitter_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e) {
        // Weggegebene Stufen bleiben sichtbar, aber grau
        if (e.RowIndex < treffer.Count && treffer[e.RowIndex].Anzahl == 0) {
            e.CellStyle!.ForeColor = e.CellStyle.SelectionForeColor = Color.FromArgb(145, 155, 168);
        }
    }

    // ── Vorschau ───────────────────────────────────────────────────────────

    private void ZeigeVorschau() {
        var stufe = GetGewaehlte();
        btnBearbeiten.Enabled = mnuBearbeiten.Enabled = mnuLoeschen.Enabled = stufe != null;
        gezeigtesFoto = 0;
        ZeigeKristalle(stufe);
        ZeigeFoto();

        zettel.Stufe = stufe;
    }

    /// <summary>Zeigt die Kristallformen der Stufe drehbar an, höchstens drei. Ohne Foto nimmt die erste dessen Platz ein.</summary>
    private void ZeigeKristalle(Stufe? stufe) {
        var formen = (stufe?.Tracht ?? []).Select(Formen.Finde).OfType<Tracht>().Take(3).ToList();
        var grosse = stufe is { Fotos.Count: 0 } ? formen.FirstOrDefault() : null;

        if (grosserKristall.Tracht != grosse) {
            grosserKristall.Tracht = grosse;
        }

        grosserKristall.Visible = grosse != null;

        if (grosse != null) {
            formen.RemoveAt(0);
        }

        var bisherige = kristallleiste.Controls.OfType<KristallAnsicht>().ToList();

        // Dieselben Formen wie vorher: weiterdrehen lassen
        if (bisherige.Select(k => k.Tracht).SequenceEqual(formen)) {
            return;
        }

        kristallleiste.SuspendLayout();

        foreach (var alte in bisherige) {
            kristallleiste.Controls.Remove(alte);
            alte.Dispose();
        }

        foreach (var form in formen) {
            var ansicht = new KristallAnsicht { Size = LogicalToDeviceUnits(new Size(100, 100)), BackColor = Gestaltung.Hintergrund, DrehtNurUnterMaus = true, Tracht = form };
            hinweise.SetToolTip(ansicht, form.Name);
            kristallleiste.Controls.Add(ansicht);
        }

        kristallleiste.Visible = formen.Count > 0;
        kristallleiste.ResumeLayout();
    }

    private void ZeigeFoto() {
        var fotos = GetGewaehlte()?.Fotos ?? [];
        var altes = bildFoto.Image;
        bildFoto.Image = null;
        altes?.Dispose();

        lblFoto.Text = fotos.Count == 0 ? (GetGewaehlte() == null ? "" : "Noch kein Foto") : $"{gezeigtesFoto + 1} von {fotos.Count}" + (fotos[gezeigtesFoto].Bildbreite == "" ? "" : ", Bildbreite " + fotos[gezeigtesFoto].Bildbreite);
        btnFotoWeiter.Visible = fotos.Count > 1;

        if (fotos.Count == 0) {
            return;
        }

        try {
            var inhalt = speicher!.Fotos.Lese(fotos[gezeigtesFoto].Datei);

            if (inhalt == null) {
                lblFoto.Text = "Datei fehlt: " + fotos[gezeigtesFoto].Datei;
                return;
            }

            bildFoto.Image = Fotoablage.ErzeugeAnzeige(inhalt, bildFoto.Width, bildFoto.Height);
        } catch (Exception fehler) when (IstDateifehler(fehler) || fehler is ImageMagick.MagickException) {
            lblFoto.Text = "Nicht lesbar: " + fotos[gezeigtesFoto].Datei;
        }
    }

    // ── Bedienung ──────────────────────────────────────────────────────────

    private void OeffneStufe(Stufe? stufe) {
        if (speicher == null) {
            return;
        }

        // Von der Karte aus geöffnet, gehört das Fenster vor die Karte
        using var fenster = new StufeFenster(speicher, verzeichnis, stufe, Speichere);
        fenster.ShowDialog(ActiveForm ?? this);
        suche.Leere();
        vorschaubilder.Leere();
        ZeigeStufen(fenster.LetzteId);
    }

    private void ZeigeKarte() {
        using var fenster = new KartenFenster(speicher!, txtSuche.Text, Speichere, OeffneStufe);
        fenster.ShowDialog(this);
        ZeigeStufen();
    }

    private void ZeigeEtiketten() {
        using var fenster = new EtikettenFenster(speicher!.Sammlung, treffer, GetGewaehlte(), Speichere);
        fenster.ShowDialog(this);
        ZeigeStufen();
    }

    private void LoescheGewaehlte() {
        if (GetGewaehlte() is not { } stufe) {
            return;
        }

        var frage = $"{stufe.Nr} {Logik.Text.SchreibeMinerale(stufe.Minerale)}\n\nEintrag wirklich löschen?" + (stufe.Fotos.Count > 0 ? "\nDie Fotos kommen in den Unterordner „entfernt“." : "");

        if (MessageBox.Show(this, frage, "Löschen", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) {
            return;
        }

        var stufen = speicher!.Sammlung.Stufen;
        var stelle = stufen.IndexOf(stufe);
        stufen.RemoveAt(stelle);

        if (Speichere()) {
            VersucheDateien(() => speicher.Fotos.Entferne(stufe.Fotos.Select(f => f.Datei)));
        } else if (ReferenceEquals(stufen, speicher.Sammlung.Stufen)) {
            // Nicht gespeichert und nicht neu geladen: Eintrag zurückholen
            stufen.Insert(stelle, stufe);
        }

        suche.Leere();
        ZeigeStufen();
    }

    private void VersucheDateien(Action aktion) {
        try {
            aktion();
        } catch (Exception fehler) when (IstDateifehler(fehler)) {
            ZeigeFehler("Die Fotos ließen sich nicht verschieben.", fehler);
        }
    }

    /// <summary>Übernimmt Stufen aus einer Kopie, z. B. aus der HTML-Version.</summary>
    private void UebernimmDatei() {
        using var dialog = new OpenFileDialog { Filter = "Sammlung (*.json)|*.json", Title = "Stufen aus einer anderen Sammlung übernehmen" };

        if (dialog.ShowDialog(this) != DialogResult.OK) {
            return;
        }

        try {
            var fremde = Sammlungsspeicher.LeseDatei(dialog.FileName)?.Stufen ?? [];
            var vorher = speicher!.Sammlung.Stufen.ToList();
            var anzahl = speicher.UebernimmStufen(fremde);

            // Die Fotos liegen neben der fremden Datei im Unterordner „fotos“
            var quelle = Path.Combine(Path.GetDirectoryName(dialog.FileName)!, "fotos");
            var fehlend = 0;

            foreach (var stufe in speicher.Sammlung.Stufen.Except(vorher)) {
                var entwuerfe = stufe.Fotos.Select(f => new Fotoentwurf {
                    Bildbreite = f.Bildbreite,
                    Inhalt = File.Exists(Path.Combine(quelle, f.Datei)) ? File.ReadAllBytes(Path.Combine(quelle, f.Datei)) : null
                }).ToList();

                fehlend += entwuerfe.RemoveAll(f => f.Inhalt == null);
                stufe.Fotos = speicher.Fotos.LegeAb(stufe.Nr, stufe.Id, entwuerfe).Fotos;
            }

            if (Speichere()) {
                MessageBox.Show(this, $"{anzahl} Stufen übernommen, {fremde.Count - anzahl} übersprungen, weil es sie schon gibt." + (fehlend > 0 ? $"\n{fehlend} Fotos fehlten neben der Datei." : ""), "Übernehmen");
            }
        } catch (Exception fehler) when (IstDateifehler(fehler)) {
            ZeigeFehler("Die Datei lässt sich nicht übernehmen.", fehler);
        }

        suche.Leere();
        ZeigeStufen();
    }

    private void Suche_Changed(object? sender, EventArgs e) => ZeigeStufen();
    private void Gitter_CurrentCellChanged(object? sender, EventArgs e) => ZeigeVorschau();
    private void Etiketten_Click(object? sender, EventArgs e) => ZeigeEtiketten();
    private void Karte_Click(object? sender, EventArgs e) => ZeigeKarte();
    private void Neu_Click(object? sender, EventArgs e) => OeffneStufe(null);
    private void Bearbeiten_Click(object? sender, EventArgs e) => BearbeiteGewaehlte();
    private void Loeschen_Click(object? sender, EventArgs e) => LoescheGewaehlte();
    private void Ordner_Click(object? sender, EventArgs e) => WaehleOrdner();
    private void Uebernehmen_Click(object? sender, EventArgs e) => UebernimmDatei();
    private void Beenden_Click(object? sender, EventArgs e) => Close();
    private void Explorer_Click(object? sender, EventArgs e) => Process.Start(new ProcessStartInfo(speicher!.Ordner) { UseShellExecute = true });
    private void Vorschau_SizeChanged(object? sender, EventArgs e) => ZeigeFoto();

    private void BearbeiteGewaehlte() {
        if (GetGewaehlte() is { } stufe) {
            OeffneStufe(stufe);
        }
    }

    private void Gitter_CellDoubleClick(object? sender, DataGridViewCellEventArgs e) {
        if (e.RowIndex >= 0) {
            BearbeiteGewaehlte();
        }
    }

    private void Gitter_KeyDown(object? sender, KeyEventArgs e) {
        if (e.KeyCode == Keys.Enter) {
            e.Handled = true;
            BearbeiteGewaehlte();
        }
    }

    private void FotoWeiter_Click(object? sender, EventArgs e) {
        gezeigtesFoto = (gezeigtesFoto + 1) % Math.Max(1, GetGewaehlte()?.Fotos.Count ?? 1);
        ZeigeFoto();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData) {
        if (keyData == (Keys.Control | Keys.F)) {
            txtSuche.Focus();
            txtSuche.SelectAll();
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }
}
