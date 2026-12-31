using System.Reflection;
using Fundortzettel.Fenster;
using Fundortzettel.Logik;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Fundortzettel.Tests;

/// <summary>Bedient die echten Fenster. Mit der Umgebungsvariable FUNDORTZETTEL_BILDER entstehen dabei Bildschirmfotos.</summary>
[TestClass]
[DoNotParallelize]
public class FensterTests {
    private static readonly Mineralverzeichnis verzeichnis = new();
    private string ordner = "";

    /// <summary>Fehler sollen den Test scheitern lassen, statt ein Meldungsfenster zu öffnen; der gemerkte Ordner des Nutzers bleibt unberührt.</summary>
    [ClassInitialize]
    public static void Bereite(TestContext _) {
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException, false);
        Programmeinstellungen.Datei = Path.Combine(Path.GetTempPath(), "fundortzettel-test", "ordner.txt");
        Programmeinstellungen.Kartenspeicher = Path.Combine(Path.GetTempPath(), "fundortzettel-test", "Karte");
    }

    [TestInitialize]
    public void Beginne() => ordner = Directory.CreateTempSubdirectory("fundortzettel-").FullName;

    [TestCleanup]
    public void Beende() => Directory.Delete(ordner, true);

    [STATestMethod]
    public void Serie_erfassen_mit_Fotos_und_Vorschlaegen() {
        var speicher = new Sammlungsspeicher(ordner);
        using var fenster = new StufeFenster(speicher, verzeichnis, null, () => { speicher.Speichere(); return true; });
        Zeige(fenster);

        Assert.AreEqual("MM-0001", Feld<TextBox>(fenster, "txtNummer").Text);
        Assert.IsFalse(Feld<TextBox>(fenster, "txtPreis").Visible);
        Feld<ComboBox>(fenster, "cmbHerkunft").Text = "Kauf";
        Assert.IsTrue(Feld<TextBox>(fenster, "txtPreis").Visible);
        Feld<ComboBox>(fenster, "cmbHerkunft").Text = "Tausch";
        Assert.IsFalse(Feld<TextBox>(fenster, "txtPreis").Visible);

        Feld<TextBox>(fenster, "txtMinerale").Text = "Kalkspat, Anatas?";
        Feld<TextBox>(fenster, "txtFundort").Text = "Lengenbach, Binntal, Wallis, Schweiz";
        Feld<TextBox>(fenster, "txtTracht").Text = "Skalenoeder";
        Feld<NumericUpDown>(fenster, "numAnzahl").Value = 3;
        Feld<NumericUpDown>(fenster, "numAbzugeben").Value = 2;

        var bilder = fenster.NimmFotosAsync([("a.jpg", () => LogikTests.ErzeugeBild(2400, 1800)), ("b.jpg", () => LogikTests.ErzeugeBild(300, 200))]);
        Warte(() => bilder.IsCompleted);
        Assert.AreEqual(2, Feld<FlowLayoutPanel>(fenster, "fotoleiste").Controls.Count);
        Fotografiere(fenster, "stufe");
        Feld<Button>(fenster, "btnSpeichern").PerformClick();

        // Nach dem Speichern: nächste Nummer, Fundort bleibt, Mineral und Fotos sind leer
        Assert.AreEqual("MM-0002", Feld<TextBox>(fenster, "txtNummer").Text);
        Assert.AreEqual("", Feld<TextBox>(fenster, "txtMinerale").Text);
        Assert.AreEqual("Lengenbach, Binntal, Wallis, Schweiz", Feld<TextBox>(fenster, "txtFundort").Text);
        Assert.AreEqual(0, Feld<FlowLayoutPanel>(fenster, "fotoleiste").Controls.Count);

        var gespeichert = Sammlungsspeicher.LeseDatei(speicher.Datei)!.Stufen.Single();
        Assert.AreEqual("MM-0001 b.webp", gespeichert.Fotos[1].Datei);
        Assert.IsTrue(File.Exists(Path.Combine(ordner, "fotos", "MM-0001.webp")));

        // Leeres Feld nach der letzten Stufe: schließen ohne Rückfrage
        Feld<Button>(fenster, "btnSchliessen").PerformClick();
        Assert.IsFalse(fenster.Visible);
        Assert.AreEqual(1, speicher.Sammlung.Stufen.Count);
    }

    [STATestMethod]
    public void Vorschlag_wird_mit_Tastatur_uebernommen() {
        var speicher = new Sammlungsspeicher(ordner);
        using var fenster = new StufeFenster(speicher, verzeichnis, null, () => true);
        Zeige(fenster);
        fenster.Activate();
        var feld = Feld<TextBox>(fenster, "txtMinerale");
        feld.Focus();

        if (!feld.Focused) {
            Assert.Inconclusive("Ein anderes Programm hält den Tastaturfokus.");
        }

        feld.Text = "Quarz, Kalksp";
        Assert.IsTrue(fenster.Controls.OfType<ListBox>().Single().Visible);
        Druecke(feld, Keys.Down);
        Druecke(feld, Keys.Enter);

        // Eingabe übernimmt den Vorschlag und speichert noch nicht
        Assert.AreEqual("Quarz, Kalkspat", feld.Text);
        Assert.IsFalse(fenster.Controls.OfType<ListBox>().Single().Visible);
        Assert.AreEqual(0, speicher.Sammlung.Stufen.Count);
        Druecke(feld, Keys.Enter);
        Assert.AreEqual(1, speicher.Sammlung.Stufen.Count, "Jetzt speichert die Eingabetaste");
    }

    [STATestMethod]
    public void Fundorte_werden_in_vorhandener_Schreibweise_vorgeschlagen() {
        var speicher = new Sammlungsspeicher(ordner);
        speicher.Sammlung.Stufen.Add(LogikTests.Neu("MM-0001", "Calcit", "Niederschlag, Erzgebirge"));
        speicher.Sammlung.Orte.AddRange([new() { Fundort = "Niederschlag, Erzgebirge" }, new() { Fundort = "Grube Clara, Oberwolfach, Schwarzwald" }]);
        using var fenster = new StufeFenster(speicher, verzeichnis, null, () => true);
        Zeige(fenster);
        fenster.Activate();
        var feld = Feld<TextBox>(fenster, "txtFundort");
        feld.Focus();

        if (!feld.Focused) {
            Assert.Inconclusive("Ein anderes Programm hält den Tastaturfokus.");
        }

        feld.Text = "erz nieder";
        var liste = fenster.Controls.OfType<ListBox>().Single(l => l.Visible);
        CollectionAssert.AreEqual(new[] { "Niederschlag, Erzgebirge   1×" }, liste.Items);
        feld.Text = "clara";
        Assert.AreEqual("Grube Clara, Oberwolfach, Schwarzwald   auf der Karte", liste.Items[0]);
        Druecke(feld, Keys.Down);
        Druecke(feld, Keys.Tab);
        Assert.AreEqual("Grube Clara, Oberwolfach, Schwarzwald", feld.Text);

        // Zweite Stufe: Verzeichnis, eigene Schreibweise bleibt oben
        Warte(() => Fundstellenverzeichnis.Geladenes != null);
        feld.Focus();
        feld.Text = "Grube Clara";
        Assert.AreEqual("Grube Clara, Oberwolfach, Schwarzwald   auf der Karte", liste.Items[0]);
        StringAssert.StartsWith((string)liste.Items[1], "Grube Clara, Deutschland   Verzeichnis");
        feld.Text = "Grube Lengenb";
        Druecke(feld, Keys.Down);
        Druecke(feld, Keys.Enter);
        Assert.AreEqual("Grube Lengenbach, Schweiz", feld.Text);

        // Region ergänzt, die Lage kommt trotzdem auf die Karte
        feld.Text = "Grube Lengenbach, Binntal, Schweiz";
        Feld<TextBox>(fenster, "txtMinerale").Text = "Quarz";
        Feld<Button>(fenster, "btnSpeichern").PerformClick();
        Assert.AreEqual(46.365, speicher.Sammlung.Orte.Single(o => o.Fundort == "Grube Lengenbach, Binntal, Schweiz").Lat, 0.02);
    }

    [STATestMethod]
    public void Trachten_werden_beim_Tippen_vorgeschlagen() {
        using var fenster = new StufeFenster(new Sammlungsspeicher(ordner), verzeichnis, null, () => true);
        Zeige(fenster);
        fenster.Activate();
        Feld<TextBox>(fenster, "txtMinerale").Text = "Calcit";
        var feld = Feld<TextBox>(fenster, "txtTracht");
        feld.Focus();

        if (!feld.Focused) {
            Assert.Inconclusive("Ein anderes Programm hält den Tastaturfokus.");
        }

        feld.Text = "Skalen";
        Druecke(feld, Keys.Down);
        Druecke(feld, Keys.Enter);
        Assert.AreEqual("Skalenoeder", feld.Text);

        // Passende Formen zuerst, schon gewählte nicht noch einmal
        feld.Text = "Skalenoeder, rhomb";
        var liste = fenster.Controls.OfType<ListBox>().Single(l => l.Visible);
        CollectionAssert.AreEqual(new[] { "Rhomboeder   trigonal", "flaches Rhomboeder   trigonal" }, liste.Items.Cast<string>().Take(2).ToArray());
        feld.Text = "Skalenoeder, skal";
        Assert.IsFalse(liste.Visible);
        Assert.AreEqual(0, Feld<ComboBox>(fenster, "cmbHerkunft").SelectionLength);
    }

    [STATestMethod]
    public void Bearbeiten_benennt_um_und_raeumt_entfernte_Fotos_weg() {
        var speicher = new Sammlungsspeicher(ordner);
        var stufe = LogikTests.Neu("MM-1", "Quarz", "Binntal");
        stufe.Abgaben.Add(new() { An = "Testpartner" });
        stufe.Fotos = speicher.Fotos.LegeAb("MM-1", stufe.Id, [new() { Inhalt = LogikTests.ErzeugeBild(50, 40) }, new() { Inhalt = LogikTests.ErzeugeBild(60, 40) }]).Fotos;
        speicher.Sammlung.Stufen.Add(stufe);

        using var fenster = new StufeFenster(speicher, verzeichnis, stufe, () => { speicher.Speichere(); return true; });
        Zeige(fenster);
        Feld<TextBox>(fenster, "txtNummer").Text = "MM-5";
        var kachel = Feld<FlowLayoutPanel>(fenster, "fotoleiste").Controls.OfType<FotoKachel>().Last();
        Feld<Button>(kachel, "btnEntfernen").PerformClick();
        Feld<Button>(fenster, "btnSpeichern").PerformClick();

        var neue = speicher.Sammlung.Stufen.Single();
        Assert.AreEqual("MM-5.webp", neue.Fotos.Single().Datei);
        Assert.AreEqual("Testpartner", neue.Abgaben.Single().An);
        CollectionAssert.AreEqual(new[] { "MM-5.webp" }, Directory.GetFiles(Path.Combine(ordner, "fotos")).Select(Path.GetFileName).ToArray());
        Assert.IsTrue(File.Exists(Path.Combine(ordner, "fotos", "entfernt", "MM-1 b.webp")));
    }

    [STATestMethod]
    public void Gescheitertes_Speichern_nimmt_alles_zurueck() {
        var speicher = new Sammlungsspeicher(ordner);
        using var fenster = new StufeFenster(speicher, verzeichnis, null, () => false);
        Zeige(fenster);
        Feld<TextBox>(fenster, "txtMinerale").Text = "Quarz";
        var bilder = fenster.NimmFotosAsync([("a.jpg", () => LogikTests.ErzeugeBild(50, 40))]);
        Warte(() => bilder.IsCompleted);
        Feld<Button>(fenster, "btnSpeichern").PerformClick();

        Assert.AreEqual(0, speicher.Sammlung.Stufen.Count);
        Assert.AreEqual("", speicher.Sammlung.Einstellungen.LetzteNummer);
        Assert.AreEqual(0, Directory.GetFiles(Path.Combine(ordner, "fotos")).Length);
        Assert.AreEqual("Quarz", Feld<TextBox>(fenster, "txtMinerale").Text, "Die Eingabe bleibt stehen");
        Assert.AreEqual(1, Feld<FlowLayoutPanel>(fenster, "fotoleiste").Controls.Count);
    }

    [STATestMethod]
    public void Hauptfenster_sucht_und_zeigt_Foto() {
        var speicher = new Sammlungsspeicher(ordner);
        speicher.Sammlung.Stufen.AddRange([
            LogikTests.Neu("MM-0001", "Kalkspat, Anatas?", "Lengenbach, Binntal, Wallis, Schweiz"),
            LogikTests.Neu("MM-0002", "Fluorit", "Grube Clara, Oberwolfach, Schwarzwald, Deutschland"),
            LogikTests.Neu("MM-0003", "Dioptas", "Tsumeb, Namibia")
        ]);
        var mitFoto = speicher.Sammlung.Stufen[2];
        mitFoto.Fotos = speicher.Fotos.LegeAb(mitFoto.Nr, mitFoto.Id, [new() { Inhalt = Fotoablage.Wandle(LogikTests.ErzeugeBild(800, 600)), Bildbreite = "2 mm" }]).Fotos;
        mitFoto.Tracht = ["Rhomboeder", "eigene Angabe", "sechsseitiges Prisma"];
        speicher.Sammlung.Stufen[0].Tracht = ["Skalenoeder"];
        speicher.Sammlung.Stufen[1].Anzahl = 0;
        mitFoto.Herkunft = "Tausch";
        mitFoto.Von = "Testpartner";
        mitFoto.Bestimmung = "EDX";
        speicher.Speichere();

        // OnShown läuft hier nicht, deshalb wird die Sammlung direkt gesetzt
        using var fenster = new HauptFenster(ordner);
        typeof(HauptFenster).GetField("speicher", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(fenster, speicher);
        ZeigeOhneOnShown(fenster);

        var gitter = Feld<DataGridView>(fenster, "gitter");
        Assert.AreEqual(2, gitter.RowCount, "Weggegebenes ist zunächst ausgeblendet");
        Feld<ComboBox>(fenster, "cmbFilter").SelectedItem = Stufenfilter.Alles;
        Assert.AreEqual(3, gitter.RowCount);
        Assert.AreEqual("MM-0003", gitter[1, 0].Value);

        // Vorschaubild: Foto kommt nach, Stufe ohne Foto zeigt nichts
        Warte(() => gitter[0, 0].Value is Bitmap);
        Assert.IsNull(gitter[0, 1].Value);
        var zettel = Feld<ZettelAnsicht>(fenster, "zettel");
        StringAssert.Contains(zettel.Text, "Tsumeb, Namibia");

        // Ein einzelnes Stück bleibt unerwähnt, mehrere stehen auf dem Zettel und in der Liste
        Assert.IsFalse(zettel.Text.Contains("Stück"));
        mitFoto.Anzahl = 10;
        mitFoto.Abzugeben = 9;
        zettel.Stufe = mitFoto;
        StringAssert.Contains(zettel.Text, "10 Stück, 9 abzugeben");
        Assert.IsNotNull(Feld<PictureBox>(fenster, "bildFoto").Image);
        var kristalle = Feld<FlowLayoutPanel>(fenster, "kristallleiste");
        CollectionAssert.AreEqual(new[] { "Rhomboeder", "sechsseitiges Prisma" }, kristalle.Controls.OfType<KristallAnsicht>().Select(k => k.Tracht!.Name).ToArray());
        Fotografiere(fenster, "haupt");

        // In der Übersicht dreht sich der Kristall nur unter der Maus
        var kristall = kristalle.Controls.OfType<KristallAnsicht>().First();
        Assert.IsFalse(kristall.Laeuft);
        Rufe("OnMouseEnter");
        Assert.IsTrue(kristall.Laeuft);
        Rufe("OnMouseLeave");
        Assert.IsFalse(kristall.Laeuft);
        void Rufe(string methode) => typeof(KristallAnsicht).GetMethod(methode, BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(kristall, [EventArgs.Empty]);

        Feld<TextBox>(fenster, "txtSuche").Text = "Calcit";
        Assert.AreEqual(1, gitter.RowCount);
        Assert.IsFalse(kristalle.Visible);
        Assert.AreEqual("Skalenoeder", Feld<KristallAnsicht>(fenster, "grosserKristall").Tracht!.Name, "Ohne Foto dreht sich der Kristall groß");
        Assert.AreEqual("Hast du: Calcit von 1 Fundort.", Feld<Label>(fenster, "lblAuskunft").Text);
        Feld<TextBox>(fenster, "txtSuche").Text = "gibt es nicht";
        Assert.AreEqual(0, gitter.RowCount);
        Assert.IsNull(Feld<KristallAnsicht>(fenster, "grosserKristall").Tracht);
        Assert.IsNull(Feld<PictureBox>(fenster, "bildFoto").Image);
        Feld<TextBox>(fenster, "txtSuche").Text = "";
        Assert.AreEqual(3, gitter.RowCount);
    }

    [STATestMethod]
    public void Karte_findet_Fundorte_und_speichert_Positionen() {
        var speicher = new Sammlungsspeicher(ordner);
        speicher.Sammlung.Stufen.AddRange([
            LogikTests.Neu("MM-0001", "Calcit", "Grube Clara, Oberwolfach, Schwarzwald, Deutschland"),
            LogikTests.Neu("MM-0002", "Dioptas", "Tsumeb, Namibia"),
            LogikTests.Neu("MM-0003", "Quarz", "Lengenbach, Binntal, Wallis, Schweiz")
        ]);
        speicher.Speichere();
        Fundortzettel.Modelle.Stufe? geoeffnet = null;
        using var fenster = new KartenFenster(speicher, "", () => { speicher.Speichere(); return true; }, s => geoeffnet = s);
        Zeige(fenster);
        var ansicht = Feld<Microsoft.Web.WebView2.WinForms.WebView2>(fenster, "ansicht");
        Warte(() => ansicht.CoreWebView2 != null && Frage(ansicht, "typeof daten !== 'undefined' && daten.stufen.length === 3 && !!karte") == "true");

        Frage(ansicht, "document.querySelector('[data-karte=suchen]').click()");
        Warte(() => Frage(ansicht, "leiste.art") == "\"vorschlaege\"");
        Frage(ansicht, "document.querySelector('[data-karte=uebernehmen]').click()");
        Warte(() => Sammlungsspeicher.LeseDatei(speicher.Datei)!.Orte.Count == 3);
        Assert.AreEqual(48.38, speicher.Sammlung.Orte.Single(o => o.Fundort.StartsWith("Grube Clara")).Lat, 0.05);

        // Eine Stufe in der Seitenleiste öffnet das Eingabefenster
        Frage(ansicht, "leiste={art:'orte',fundorte:[kern.Klein('Tsumeb, Namibia')]}; ZeigeLeiste(); document.querySelector('[data-stufe]').click()");
        Warte(() => geoeffnet != null);
        Assert.AreEqual("MM-0002", geoeffnet!.Nr);

        if (Environment.GetEnvironmentVariable("FUNDORTZETTEL_BILDER") is { } ziel) {
            var bis = DateTime.Now.AddSeconds(4);
            Warte(() => DateTime.Now > bis);
            using var strom = File.Create(Path.Combine(ziel, "karte.png"));
            var bild = ansicht.CoreWebView2!.CapturePreviewAsync(Microsoft.Web.WebView2.Core.CoreWebView2CapturePreviewImageFormat.Png, strom);
            Warte(() => bild.IsCompleted);
        }
    }

    private static string Frage(Microsoft.Web.WebView2.WinForms.WebView2 ansicht, string skript) {
        var antwort = ansicht.ExecuteScriptAsync(skript);
        Warte(() => antwort.IsCompleted);
        return antwort.Result;
    }

    [STATestMethod]
    public void Etiketten_passen_und_merken_sich_Groesse() {
        var speicher = new Sammlungsspeicher(ordner);
        speicher.Sammlung.Stufen.AddRange([
            LogikTests.Neu("MM-0001", "Calcit, Fluorit?, Quarz", "Grube Clara, Oberwolfach, Schwarzwald, Baden-Württemberg, Deutschland"),
            LogikTests.Neu("MM-0002", "Dioptas", "Tsumeb, Namibia"),
            LogikTests.Neu("MM-0003", "Chernovit-(Y)", "Lengenbach, Binntal, Wallis, Schweiz"),
            LogikTests.Neu("MM-0004", "Gold", "")
        ]);
        speicher.Sammlung.Stufen[1].Anzahl = 3;
        speicher.Sammlung.Stufen[2].Gedruckt = true;
        speicher.Sammlung.Stufen[3].Anzahl = 0;

        using var fenster = new EtikettenFenster(speicher.Sammlung, speicher.Sammlung.Stufen, speicher.Sammlung.Stufen[1], () => { speicher.Speichere(); return true; });
        Zeige(fenster);
        var stand = Feld<Label>(fenster, "lblStand");
        Assert.AreEqual("2 Etiketten auf 1 Blatt", stand.Text);
        Feld<ComboBox>(fenster, "cmbMenge").SelectedIndex = 1;
        Assert.AreEqual("1 Etikett auf 1 Blatt", stand.Text);
        Feld<ComboBox>(fenster, "cmbMenge").SelectedIndex = 2;
        Assert.AreEqual("3 Etiketten auf 1 Blatt", stand.Text);

        if (Environment.GetEnvironmentVariable("FUNDORTZETTEL_BILDER") is { } ziel) {
            // Die Vorschau berechnet ihre Seiten erst nach dem ersten Zeichnen, deshalb zwei Aufnahmen
            Fotografiere(fenster, "etiketten");
            var bis = DateTime.Now.AddSeconds(2);
            Warte(() => DateTime.Now > bis);
            Fotografiere(fenster, "etiketten");

            using var druck = new Etikettendruck(speicher.Sammlung.Stufen, 25) { PrintController = new System.Drawing.Printing.StandardPrintController() };
            druck.PrinterSettings = new() { PrinterName = "Microsoft Print to PDF", PrintToFile = true, PrintFileName = Path.Combine(ziel, "etiketten.pdf") };

            if (druck.PrinterSettings.IsValid) {
                druck.Print();
            }
        }

        Feld<NumericUpDown>(fenster, "numKante").Value = 24.5m;
        fenster.Close();
        Assert.AreEqual(24.5, Sammlungsspeicher.LeseDatei(speicher.Datei)!.Einstellungen.EtikettKante);
    }

    [STATestMethod]
    public void Trachten_passende_zuerst_und_nichts_geht_verloren() {
        using var fenster = new TrachtFenster(verzeichnis, "Kalkspat", ["skalenoeder", "nadelig", "eigene Angabe"]);
        Zeige(fenster);

        // Der Kristall läuft von selbst, hält beim Anfassen an und wechselt mit der Auswahl
        var ansicht = Feld<KristallAnsicht>(fenster, "ansicht");
        Assert.IsTrue(ansicht.Laeuft);
        Assert.AreEqual("Skalenoeder", ansicht.Tracht!.Name);
        SendMessage(ansicht.Handle, 0x201, 1, 0x00200020);
        Assert.IsFalse(ansicht.Laeuft);
        Fotografiere(fenster, "tracht");
        Assert.AreEqual(37, Feld<ListView>(fenster, "listeFormen").Items.Count);
        var formen = Feld<ListView>(fenster, "listeFormen");
        CollectionAssert.Contains(((Tracht)formen.Items[0].Tag!).Minerale, "Calcit");
        Assert.IsTrue(formen.Items[1].Position.X > formen.Items[0].Position.X && formen.Items[36].Position.Y > formen.Items[0].Position.Y, "Reihenfolge am Bildschirm");
        CollectionAssert.AreEqual(new[] { "Skalenoeder", "nadelig", "eigene Angabe" }, fenster.Gewaehlte);
        Assert.IsFalse(Ressourcen.LeseJson<Tracht[]>("trachten.json").Any(t => t.Name.Contains(',')), "Kommas trennen mehrere Angaben");
    }

    /// <summary>Zeigt das Fenster, ohne den zuletzt benutzten Ordner des Nutzers zu verändern.</summary>
    private static void ZeigeOhneOnShown(HauptFenster fenster) {
        Zeige(fenster);
        typeof(HauptFenster).GetMethod("ZeigeStufen", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(fenster, [null]);
    }

    /// <summary>Öffnet das Fenster außerhalb des Bildschirms, damit die Tests nicht bei der Arbeit stören.</summary>
    private static void Zeige(Form fenster) {
        fenster.StartPosition = FormStartPosition.Manual;
        fenster.Location = new Point(-5000, -5000);
        fenster.Visible = true;
    }

    private static T Feld<T>(Control fenster, string name) where T : Control => fenster.Controls.Find(name, true).OfType<T>().Single();

    /// <summary>Schickt eine Taste auf demselben Weg wie Windows: erst Tastenkürzel und Standardknopf, dann das Feld.</summary>
    private static void Druecke(Control feld, Keys taste) {
        const int WM_KEYDOWN = 0x100;
        var nachricht = Message.Create(feld.Handle, WM_KEYDOWN, (nint)taste, 0);

        if (feld.PreProcessControlMessage(ref nachricht) != PreProcessControlState.MessageProcessed) {
            SendMessage(feld.Handle, WM_KEYDOWN, (nint)taste, 0);
        }
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern nint SendMessage(nint fenster, int nachricht, nint wert, nint zusatz);

    private static void Warte(Func<bool> fertig) {
        var ende = DateTime.Now.AddSeconds(20);

        while (!fertig() && DateTime.Now < ende) {
            Application.DoEvents();
            Thread.Sleep(10);
        }

        Assert.IsTrue(fertig(), "Zeit überschritten");
    }

    private static void Fotografiere(Form fenster, string name) {
        if (Environment.GetEnvironmentVariable("FUNDORTZETTEL_BILDER") is not { } ziel) {
            return;
        }

        fenster.Refresh();
        using var bild = new Bitmap(fenster.Width, fenster.Height);
        fenster.DrawToBitmap(bild, new Rectangle(Point.Empty, fenster.Size));
        bild.Save(Path.Combine(ziel, name + ".png"));
    }
}
