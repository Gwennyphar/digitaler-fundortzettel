using Fundortzettel.Logik;
using Fundortzettel.Modelle;
using ImageMagick;

namespace Fundortzettel.Fenster;

/// <summary>Eingabefenster für eine Stufe; beim Erfassen folgt nach dem Speichern gleich die nächste.</summary>
public partial class StufeFenster : Form {
    private const int KACHEL_BREITE = 160, KACHEL_HOEHE = 120, FUNDORTVORSCHLAEGE = 8;

    private readonly Sammlungsspeicher speicher;
    private readonly Mineralverzeichnis verzeichnis;
    private readonly Func<bool> speichereSammlung;
    private readonly Vorschlagsliste mineralvorschlaege, fundortvorschlaege, trachtvorschlaege;

    private Stufe? stufe;
    private string anfangsstand = "";
    private int fotosInArbeit;
    private List<Fundstelle> angeboteneFundstellen = [];
    private Fundstelle? gewaehlteFundstelle;

    /// <param name="stufe">Zu bearbeitende Stufe; null für das Erfassen neuer Stufen.</param>
    /// <param name="speichereSammlung">Schreibt die Sammlung und liefert false, wenn das nicht geklappt hat.</param>
    public StufeFenster(Sammlungsspeicher speicher, Mineralverzeichnis verzeichnis, Stufe? stufe, Func<bool> speichereSammlung) {
        InitializeComponent();
        Gestaltung.Wende(this, btnSpeichern);
        this.speicher = speicher;
        this.verzeichnis = verzeichnis;
        this.stufe = stufe;
        this.speichereSammlung = speichereSammlung;

        mineralvorschlaege = new Vorschlagsliste(txtMinerale, GetMineralvorschlaege, name => ErsetzeLetzteAngabe(txtMinerale, name));
        fundortvorschlaege = new Vorschlagsliste(txtFundort, GetFundortvorschlaege, UebernimmFundort);
        trachtvorschlaege = new Vorschlagsliste(txtTracht, GetTrachtvorschlaege, name => ErsetzeLetzteAngabe(txtTracht, name));
        _ = Fundstellenverzeichnis.Lade();
        Fuelle();
    }

    /// <summary>Kennung der zuletzt gespeicherten Stufe, damit die Liste dorthin springen kann.</summary>
    public string? LetzteId { get; private set; }

    protected override void OnShown(EventArgs e) {
        base.OnShown(e);

        // Die Nummer steht schon da, los geht es beim Mineral
        txtMinerale.Focus();

        // Windows markiert den Text in Auswahlfeldern beim Öffnen, das sieht nach Bearbeitung aus
        foreach (var auswahl in new[] { cmbHerkunft, cmbVon, cmbBestimmung }) {
            auswahl.SelectionLength = 0;
        }
    }

    // ── Felder füllen und lesen ────────────────────────────────────────────

    private void Fuelle() {
        var sammlung = speicher.Sammlung;
        var werte = stufe ?? ErzeugeNeue(sammlung);

        Text = stufe == null ? "Neue Stufe" : $"Stufe {werte.Nr} bearbeiten";
        btnSpeichern.Text = stufe == null ? "Speichern und nächste" : "Speichern";

        // Beim Bearbeiten schließt schon „Speichern“ das Fenster
        btnSchliessen.Visible = stufe == null;

        cmbVon.Items.Clear();
        cmbVon.Items.AddRange(sammlung.Stufen.Select(s => s.Von).Where(v => v != "").Distinct().Order().ToArray<object>());

        txtNummer.Text = werte.Nr;
        txtMinerale.Text = Logik.Text.SchreibeMinerale(werte.Minerale);
        txtFundort.Text = werte.Fundort;
        txtTracht.Text = string.Join(", ", werte.Tracht);
        cmbHerkunft.Text = werte.Herkunft;
        cmbVon.Text = werte.Von;
        txtDatum.Text = werte.Datum;
        txtPreis.Text = werte.Preis;
        cmbBestimmung.Text = werte.Bestimmung;
        numAnzahl.Value = Math.Min(numAnzahl.Maximum, werte.Anzahl);
        numAbzugeben.Value = Math.Min(numAnzahl.Value, werte.Abzugeben);
        txtNotiz.Text = werte.Notiz.ReplaceLineEndings();
        ZeigePreisfeld();

        LeereKacheln();

        foreach (var foto in werte.Fotos) {
            ZeigeKachel(new Fotoentwurf { Datei = foto.Datei, Bildbreite = foto.Bildbreite }, LeseFoto(foto.Datei));
        }

        ZeigeFotostand();
        anfangsstand = GetEingabestand();
    }

    private static Stufe ErzeugeNeue(Sammlung sammlung) {
        var serie = sammlung.Einstellungen.Serie;
        return new Stufe {
            Nr = Logik.Text.GetNaechsteNummer(sammlung.Einstellungen.LetzteNummer, sammlung.Stufen.Select(s => s.Nr)),
            Fundort = serie.Fundort ?? "", Herkunft = serie.Herkunft ?? "", Von = serie.Von ?? "", Datum = serie.Datum ?? ""
        };
    }

    private Stufe LeseFelder() => new() {
        Id = stufe?.Id ?? Stufe.ErzeugeId(),
        Nr = txtNummer.Text.Trim(),
        Minerale = Logik.Text.LeseMinerale(txtMinerale.Text),
        Fundort = txtFundort.Text.Trim(),
        Tracht = Logik.Text.LeseListe(txtTracht.Text),
        Herkunft = cmbHerkunft.Text.Trim(),
        Von = cmbVon.Text.Trim(),
        Datum = txtDatum.Text.Trim(),
        Preis = txtPreis.Text.Trim(),
        Bestimmung = cmbBestimmung.Text.Trim(),
        Anzahl = (int)numAnzahl.Value,
        Abzugeben = (int)Math.Min(numAnzahl.Value, numAbzugeben.Value),
        Notiz = txtNotiz.Text.Trim(),
        Abgaben = stufe?.Abgaben ?? [],
        Weiteres = stufe?.Weiteres ?? []
    };

    // ── Speichern ──────────────────────────────────────────────────────────

    private bool SpeichereStufe() {
        if (fotosInArbeit > 0) {
            Melde("Einen Moment, die Fotos werden noch verkleinert.");
            return false;
        }

        var neue = LeseFelder();
        var stufen = speicher.Sammlung.Stufen;

        if (neue.Minerale.Count == 0) {
            Melde("Bitte ein Mineral eintragen. „Unbekannt“ geht auch.");
            txtMinerale.Focus();
            return false;
        }

        if (neue.Nr != "" && stufen.Any(s => s.Id != neue.Id && Logik.Text.Klein(s.Nr) == Logik.Text.Klein(neue.Nr))) {
            Melde($"Die Nummer {neue.Nr} ist schon vergeben.");
            txtNummer.Focus();
            return false;
        }

        // Hat sich etwas geändert, das auf dem Etikett steht, muss es neu gedruckt werden
        neue.Gedruckt = stufe is { Gedruckt: true } && GetEtikettentext(stufe) == GetEtikettentext(neue);

        try {
            return SpeichereMitFotos(neue);
        } catch (Exception fehler) when (fehler is IOException or UnauthorizedAccessException) {
            Melde("Die Fotos ließen sich nicht ablegen.\n\n" + fehler.Message);
            return false;
        }
    }

    /// <summary>Erst neue Fotodateien schreiben, dann die Sammlung, zuletzt alte Dateien wegräumen: So fehlt nach einem Absturz nie ein Bild.</summary>
    private bool SpeichereMitFotos(Stufe neue) {
        var stufen = speicher.Sammlung.Stufen;
        var einstellungen = speicher.Sammlung.Einstellungen;
        var vorherige = stufe?.Fotos.Select(f => f.Datei).ToList() ?? [];

        (neue.Fotos, var umbenannte) = speicher.Fotos.LegeAb(neue.Nr, neue.Id, GetEntwuerfe());
        var angelegte = neue.Fotos.Select(f => f.Datei).Except(vorherige).ToList();

        // Werte merken, um sie bei einem Fehler zurückzunehmen
        var (letzteNummer, serie) = (einstellungen.LetzteNummer, einstellungen.Serie);
        var stelle = stufe == null ? stufen.Count : stufen.IndexOf(stufe);

        if (stufe == null) {
            stufen.Add(neue);
            einstellungen.LetzteNummer = neue.Nr == "" ? letzteNummer : neue.Nr;
            einstellungen.Serie = new Serie { Fundort = neue.Fundort, Herkunft = neue.Herkunft, Von = neue.Von, Datum = neue.Datum };
        } else {
            stufen[stelle] = neue;
        }

        // Aus dem Verzeichnis gewählte Gruben erscheinen gleich auf der Karte
        var orte = speicher.Sammlung.Orte;
        var neueLage = GetNeueLage(neue.Fundort);

        if (neueLage != null) {
            orte.Add(neueLage);
        }

        if (!speichereSammlung()) {
            if (neueLage != null) {
                orte.Remove(neueLage);
            }

            if (ReferenceEquals(stufen, speicher.Sammlung.Stufen)) {
                if (stufe == null) {
                    stufen.RemoveAt(stelle);
                } else {
                    stufen[stelle] = stufe;
                }

                (einstellungen.LetzteNummer, einstellungen.Serie) = (letzteNummer, serie);
            } else {
                // Die Datei wurde neu geladen: Die bearbeitete Stufe kann dort fehlen, dann wird sie neu angelegt
                stufe = speicher.Sammlung.Stufen.FirstOrDefault(s => s.Id == neue.Id);
            }

            speicher.Fotos.Loesche(angelegte);
            return false;
        }

        speicher.Fotos.Loesche(umbenannte);
        speicher.Fotos.Entferne(vorherige.Except(umbenannte).Except(neue.Fotos.Select(f => f.Datei)));
        LetzteId = neue.Id;
        return true;
    }

    private static string GetEtikettentext(Stufe s) => string.Join("|", s.Nr, Logik.Text.SchreibeMinerale(s.Minerale), s.Fundort, string.Join(",", s.Tracht), s.Herkunft, s.Von, s.Datum, s.Bestimmung);

    private void Speichern_Click(object? sender, EventArgs e) {
        if (!SpeichereStufe()) {
            return;
        }

        if (stufe != null) {
            Schliesse();
            return;
        }

        lblMeldung.Text = txtNummer.Text + " gespeichert.";
        Fuelle();
        txtMinerale.Focus();
    }

    private void SpeichernSchliessen_Click(object? sender, EventArgs e) {
        // Leeres Eingabefeld nach der letzten Stufe einer Serie: nichts zu speichern
        if (stufe == null && !IstGeaendert() || SpeichereStufe()) {
            Schliesse();
        }
    }

    private void Schliesse() {
        anfangsstand = GetEingabestand();
        Close();
    }

    protected override void OnFormClosing(FormClosingEventArgs e) {
        base.OnFormClosing(e);

        if (IstGeaendert() && MessageBox.Show(this, "Die Änderungen sind noch nicht gespeichert. Verwerfen?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) {
            e.Cancel = true;
        }
    }

    private bool IstGeaendert() => fotosInArbeit > 0 || GetEingabestand() != anfangsstand;

    private string GetEingabestand() => string.Join("\u0001", [txtNummer.Text, txtMinerale.Text, txtFundort.Text, txtTracht.Text, cmbHerkunft.Text, cmbVon.Text, txtDatum.Text, txtPreis.Text,
        cmbBestimmung.Text, numAnzahl.Value.ToString(), numAbzugeben.Value.ToString(), txtNotiz.Text, .. GetEntwuerfe().Select(f => f.Datei + f.Inhalt?.Length + "/" + f.Bildbreite)]);

    private void Melde(string text) => MessageBox.Show(this, text, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);

    // ── Vorschläge und abhängige Felder ────────────────────────────────────

    private List<Vorschlag> GetMineralvorschlaege() {
        var anfang = txtMinerale.Text.Split(',').Last().Replace("?", "").Trim();
        var eigene = speicher.Sammlung.Stufen.SelectMany(s => s.Minerale).Select(m => m.Name).Distinct();
        var vorschlaege = verzeichnis.GetVorschlaege(anfang, eigene, 9);

        // Schon vollständig getippt: nichts mehr vorschlagen
        return vorschlaege.Count == 1 && Logik.Text.Klein(vorschlaege[0].Name) == Logik.Text.Klein(anfang) ? [] : vorschlaege;
    }

    /// <summary>Kristallformen, die zum Mineral passen, zuerst; dann Ausbildungen und eigene Angaben.</summary>
    private List<Vorschlag> GetTrachtvorschlaege() {
        var anfang = Logik.Text.Klein(txtTracht.Text.Split(',').Last());

        if (anfang.Length < 2) {
            return [];
        }

        var hauptmineral = Logik.Text.LeseMinerale(txtMinerale.Text).FirstOrDefault()?.Name ?? "";
        var schonDa = Logik.Text.LeseListe(txtTracht.Text).Select(Logik.Text.Klein).ToHashSet();
        var eigene = speicher.Sammlung.Stufen.SelectMany(s => s.Tracht).Select(t => new Vorschlag(t, "in deiner Sammlung"));

        // Auch Wortanfänge mitten im Namen zählen: „rhomb“ findet „flaches Rhomboeder“
        return Formen.OrdneNach(verzeichnis, hauptmineral).Select(t => new Vorschlag(t.Name, t.System)).Concat(Formen.Ausbildungen.Select(a => new Vorschlag(a, "Ausbildung"))).Concat(eigene)
            .DistinctBy(v => Logik.Text.Klein(v.Name))
            .Where(v => (" " + Logik.Text.Klein(v.Name).Replace('(', ' ')).Contains(" " + anfang) && !schonDa.Contains(Logik.Text.Klein(v.Name)))
            .Take(9).ToList();
    }

    /// <summary>Ersetzt den gerade getippten Teil hinter dem letzten Komma.</summary>
    private static void ErsetzeLetzteAngabe(TextBox feld, string name) {
        var teile = feld.Text.Split(',');
        teile[^1] = (teile.Length > 1 ? " " : "") + name;
        feld.Text = string.Join(",", teile);
    }

    /// <summary>Zuerst Fundorte aus der Sammlung und von der Karte, damit jeder Ort nur in einer Schreibweise vorkommt. Ist noch Platz, folgen Gruben und Steinbrüche aus dem Verzeichnis.</summary>
    private List<Vorschlag> GetFundortvorschlaege() {
        var woerter = Logik.Text.Klein(txtFundort.Text).Split([' ', ',', ';', '/'], StringSplitOptions.RemoveEmptyEntries);

        if (string.Concat(woerter).Length < 2) {
            return [];
        }

        var sammlung = speicher.Sammlung;
        var ausSammlung = sammlung.Stufen.Where(s => s.Fundort != "").GroupBy(s => s.Fundort).OrderByDescending(g => g.Count()).Select(g => new Vorschlag(g.Key, g.Count() + "×"));
        var vonKarte = sammlung.Orte.Select(o => new Vorschlag(o.Fundort, "auf der Karte"));

        var eigene = ausSammlung.Concat(vonKarte).DistinctBy(v => Logik.Text.Klein(v.Name))
            .Where(v => v.Name != txtFundort.Text && woerter.All(Logik.Text.Klein(v.Name).Contains)).Take(FUNDORTVORSCHLAEGE).ToList();

        angeboteneFundstellen = (Fundstellenverzeichnis.Geladenes?.Finde(txtFundort.Text, FUNDORTVORSCHLAEGE) ?? [])
            .Where(f => f.Fundort != txtFundort.Text && !eigene.Any(v => Logik.Text.Klein(v.Name) == Logik.Text.Klein(f.Fundort))).Take(FUNDORTVORSCHLAEGE - eigene.Count).ToList();
        return [.. eigene, .. angeboteneFundstellen.Select(f => new Vorschlag(f.Fundort, f.IstEindeutig ? "Verzeichnis" : "Verzeichnis, mehrere"))];
    }

    private void UebernimmFundort(string name) {
        txtFundort.Text = name;
        gewaehlteFundstelle = angeboteneFundstellen.FirstOrDefault(f => f.Fundort == name);
    }

    /// <summary>Lage der ausgewählten Grube; sie gilt auch noch, wenn hinter dem Namen Ort oder Region ergänzt wurden.</summary>
    private Ortslage? GetNeueLage(string fundort) {
        if (gewaehlteFundstelle is not { IstEindeutig: true } stelle || !fundort.StartsWith(stelle.Name, StringComparison.OrdinalIgnoreCase)
            || speicher.Sammlung.Orte.Any(o => Logik.Text.Klein(o.Fundort) == Logik.Text.Klein(fundort))) {
            return null;
        }

        return new Ortslage { Fundort = fundort, Lat = stelle.Lat, Lon = stelle.Lon, Genau = true };
    }

    /// <summary>Preis nur bei Kauf zeigen; ein schon eingetragener Preis bleibt sichtbar.</summary>
    private void ZeigePreisfeld() => lblPreis.Visible = txtPreis.Visible = cmbHerkunft.Text == "Kauf" || txtPreis.Text != "";

    private void Herkunft_TextChanged(object? sender, EventArgs e) => ZeigePreisfeld();
    private void Anzahl_ValueChanged(object? sender, EventArgs e) => numAbzugeben.Maximum = numAnzahl.Value;

    private void Formen_Click(object? sender, EventArgs e) {
        var hauptmineral = Logik.Text.LeseMinerale(txtMinerale.Text).FirstOrDefault()?.Name ?? "";
        using var fenster = new TrachtFenster(verzeichnis, hauptmineral, Logik.Text.LeseListe(txtTracht.Text));

        if (fenster.ShowDialog(this) == DialogResult.OK) {
            txtTracht.Text = string.Join(", ", fenster.Gewaehlte);
        }
    }

    // ── Fotos ──────────────────────────────────────────────────────────────

    private IEnumerable<Fotoentwurf> GetEntwuerfe() => fotoleiste.Controls.OfType<FotoKachel>().Select(k => k.Entwurf);

    /// <summary>Nimmt Fotos auf; das Umwandeln läuft im Hintergrund, die Eingabe bleibt bedienbar.</summary>
    public async Task NimmFotosAsync(IEnumerable<(string Name, Func<byte[]> Lese)> bilder) {
        var fehler = new List<string>();

        foreach (var (name, lese) in bilder.ToList()) {
            fotosInArbeit++;
            ZeigeFotostand();

            try {
                var (inhalt, bild) = await Task.Run(() => {
                    var gewandelt = Fotoablage.Wandle(lese());
                    return (gewandelt, Fotoablage.ErzeugeAnzeige(gewandelt, KACHEL_BREITE, KACHEL_HOEHE));
                });

                ZeigeKachel(new Fotoentwurf { Inhalt = inhalt }, bild);
            } catch (Exception f) when (f is MagickException or IOException or UnauthorizedAccessException) {
                fehler.Add(name);
            } finally {
                fotosInArbeit--;
                ZeigeFotostand();
            }
        }

        if (fehler.Count > 0) {
            Melde("Nicht als Bild lesbar: " + string.Join(", ", fehler));
        }
    }

    private static IEnumerable<(string, Func<byte[]>)> AusDateien(IEnumerable<string> dateien) => dateien.Where(File.Exists).Select(d => (Path.GetFileName(d), (Func<byte[]>)(() => File.ReadAllBytes(d))));

    private Bitmap? LeseFoto(string datei) {
        try {
            return speicher.Fotos.Lese(datei) is { } inhalt ? Fotoablage.ErzeugeAnzeige(inhalt, KACHEL_BREITE, KACHEL_HOEHE) : null;
        } catch (Exception fehler) when (fehler is MagickException or IOException or UnauthorizedAccessException) {
            return null;
        }
    }

    private void ZeigeKachel(Fotoentwurf entwurf, Bitmap? bild) {
        var kachel = new FotoKachel(entwurf, bild);

        kachel.Entfernt += (_, _) => {
            fotoleiste.Controls.Remove(kachel);
            kachel.Dispose();
            ZeigeFotostand();
        };
        kachel.NachVorn += (_, _) => fotoleiste.Controls.SetChildIndex(kachel, Math.Max(0, fotoleiste.Controls.GetChildIndex(kachel) - 1));

        fotoleiste.Controls.Add(kachel);
        ZeigeFotostand();
    }

    private void LeereKacheln() {
        foreach (var kachel in fotoleiste.Controls.OfType<FotoKachel>().ToList()) {
            fotoleiste.Controls.Remove(kachel);
            kachel.Dispose();
        }
    }

    private void ZeigeFotostand() => lblFotos.Text = fotosInArbeit > 0 ? "Foto wird verkleinert …" : "oder hierher ziehen, oder mit Strg+V einfügen";

    private async void Fotos_Click(object? sender, EventArgs e) {
        using var dialog = new OpenFileDialog { Multiselect = true, Title = "Fotos hinzufügen", Filter = "Bilder|*.jpg;*.jpeg;*.png;*.webp;*.heic;*.heif;*.tif;*.tiff;*.bmp;*.gif|Alle Dateien|*.*" };

        if (dialog.ShowDialog(this) == DialogResult.OK) {
            await NimmFotosAsync(AusDateien(dialog.FileNames));
        }
    }

    private void Fenster_DragEnter(object? sender, DragEventArgs e) => e.Effect = e.Data?.GetDataPresent(DataFormats.FileDrop) == true ? DragDropEffects.Copy : DragDropEffects.None;

    private async void Fenster_DragDrop(object? sender, DragEventArgs e) {
        if (e.Data?.GetData(DataFormats.FileDrop) is string[] dateien) {
            await NimmFotosAsync(AusDateien(dateien));
        }
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData) {
        // Strg+V fügt nur dann ein Foto ein, wenn wirklich eins in der Zwischenablage liegt
        if (keyData == (Keys.Control | Keys.V)) {
            if (Clipboard.ContainsFileDropList()) {
                _ = NimmFotosAsync(AusDateien(Clipboard.GetFileDropList().Cast<string>()));
                return true;
            }

            if (!Clipboard.ContainsText() && Clipboard.GetImage() is { } bild) {
                using var strom = new MemoryStream();
                bild.Save(strom, System.Drawing.Imaging.ImageFormat.Png);
                bild.Dispose();
                var inhalt = strom.ToArray();
                _ = NimmFotosAsync([("Zwischenablage", () => inhalt)]);
                return true;
            }
        }

        // Esc schließt zuerst die Vorschläge, dann das Fenster
        if (keyData == Keys.Escape && !mineralvorschlaege.IstOffen && !fundortvorschlaege.IstOffen && !trachtvorschlaege.IstOffen) {
            Close();
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }
}
