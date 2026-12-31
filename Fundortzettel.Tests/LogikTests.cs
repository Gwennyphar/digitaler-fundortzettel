using System.Text.Json;
using Fundortzettel.Logik;
using Fundortzettel.Modelle;
using ImageMagick;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Fundortzettel.Tests;

[TestClass]
public class LogikTests {
    private static readonly Mineralverzeichnis verzeichnis = new();
    private string ordner = "";

    [TestInitialize]
    public void Beginne() => ordner = Directory.CreateTempSubdirectory("fundortzettel-").FullName;

    [TestCleanup]
    public void Beende() => Directory.Delete(ordner, true);

    [TestMethod]
    public void Synonyme_gelten_als_dasselbe_Mineral() {
        Assert.IsTrue(verzeichnis.IstGleichesMineral("Kalkspat", "Calcit"));
        Assert.IsTrue(verzeichnis.IstGleichesMineral("Desmin", "Stilbit"));
        Assert.IsTrue(verzeichnis.IstGleichesMineral("Monazit", "Monazit-(Ce)"));
        Assert.IsFalse(verzeichnis.IstGleichesMineral("Monazit-(La)", "Monazit-(Ce)"));
        Assert.IsFalse(verzeichnis.IstGleichesMineral("Quarz", "Calcit"));
        Assert.IsFalse(verzeichnis.IstGleichesMineral("", ""));
    }

    [TestMethod]
    public void Mineralzeile_wird_zerlegt() {
        var minerale = Text.LeseMinerale("Calcit, Fluorit?,Calcit, ");
        Assert.AreEqual("Calcit, Fluorit?", Text.SchreibeMinerale(minerale));
        Assert.AreEqual(1, Text.LeseMinerale("Quarz (Rauchquarz, klein)").Count);
    }

    [TestMethod]
    public void Nummern_zaehlen_weiter() {
        Assert.AreEqual("MM-0001", Text.GetNaechsteNummer("", []));
        Assert.AreEqual("MM-0100", Text.GetNaechsteNummer("MM-0099", []));
        Assert.AreEqual("MM-0004", Text.GetNaechsteNummer("MM-0001", ["mm-0002", "MM-0003"]));
        Assert.AreEqual("Kiste-1", Text.GetNaechsteNummer("Kiste", []));
        Assert.AreEqual("MM-0001", Text.GetNaechsteNummer("99999999999999999999999", []));
    }

    [TestMethod]
    public void Suche_findet_Synonyme_und_sortiert_nach_Nummer() {
        var suche = new Stufensuche(verzeichnis);
        List<Stufe> stufen = [Neu("MM-9", "Kalkspat", "Freiberg"), Neu("MM-10", "Calcit", "Freiberg"), Neu("MM-11", "Quarz?", "Binntal")];

        CollectionAssert.AreEqual(new[] { "MM-10", "MM-9" }, suche.Finde(stufen, "calcit freib", Stufenfilter.Sammlung).Select(s => s.Nr).ToArray());
        Assert.AreEqual(2, suche.Finde(stufen, "", Stufenfilter.Doppelt).Count);
        Assert.AreEqual("MM-11", suche.Finde(stufen, "", Stufenfilter.Unsicher).Single().Nr);
        Assert.AreEqual("Hast du: Kalkspat (Calcit) von 1 Fundort.", suche.GetAuskunft(stufen, "Kalkspat"));
        Assert.AreEqual("Titanit fehlt dir noch.", suche.GetAuskunft(stufen, "Titanit"));
        StringAssert.Contains(suche.GetAuskunft(stufen, "Quarz"), "unsicherer");
        Assert.AreEqual("", suche.GetAuskunft(stufen, "Freiberg"));

        // Anzahl 0 heißt weggegeben, der Eintrag bleibt auffindbar
        stufen[2].Anzahl = 0;
        Assert.AreEqual("MM-11", suche.Finde(stufen, "", Stufenfilter.Weggegeben).Single().Nr);
        Assert.AreEqual(2, suche.Finde(stufen, "", Stufenfilter.Sammlung).Count);
        Assert.AreEqual(3, suche.Finde(stufen, "", Stufenfilter.Alles).Count);
        Assert.AreEqual("Quarz hattest du, hast es aber weggegeben.", suche.GetAuskunft(stufen, "Quarz"));
    }

    [TestMethod]
    public void Datei_der_HTML_Version_bleibt_vollstaendig() {
        // Listen, Orte und fremde Einstellungen kennt das Programm noch nicht, sie dürfen nicht verloren gehen
        File.WriteAllText(Path.Combine(ordner, "fundortzettel.json"), """
            {"format":"digitaler-fundortzettel","version":1,"stand":"2026-12-30T10:00:00.000Z","einstellungen":{"letzteNummer":"MM-0007","etikett":{"breite":"24"},"serie":{"fundort":"Tsumeb, Namibia"}},
             "stufen":[{"id":"a","nr":"MM-0007","minerale":[{"name":"Dioptas","unsicher":false}],"fundort":"Tsumeb, Namibia","anzahl":2,"abzugeben":5,"fotos":[{"datei":"..\\..\\böse.webp"}],"notiz":null}],
             "listen":[{"id":"l","name":"Wunschliste","minerale":["Titanit"]}],"orte":[{"fundort":"Tsumeb, Namibia","lat":-19.2,"lon":17.7,"genau":true}]}
            """);
        var speicher = new Sammlungsspeicher(ordner);
        var stufe = speicher.Sammlung.Stufen.Single();

        Assert.AreEqual("Dioptas", stufe.Minerale[0].Name);
        Assert.AreEqual(2, stufe.Abzugeben);
        Assert.AreEqual("", stufe.Notiz);
        Assert.AreEqual("böse.webp", stufe.Fotos[0].Datei);

        speicher.Speichere();
        using var json = JsonDocument.Parse(File.ReadAllText(speicher.Datei));
        Assert.AreEqual("Titanit", json.RootElement.GetProperty("listen")[0].GetProperty("minerale")[0].GetString());
        Assert.AreEqual(17.7, json.RootElement.GetProperty("orte")[0].GetProperty("lon").GetDouble());
        Assert.AreEqual("24", json.RootElement.GetProperty("einstellungen").GetProperty("etikett").GetProperty("breite").GetString());
        Assert.AreEqual(1, Directory.GetFiles(Path.Combine(ordner, "sicherungen")).Length);
    }

    [TestMethod]
    public void Fremde_Aenderung_wird_nicht_ueberschrieben() {
        var a = new Sammlungsspeicher(ordner);
        var b = new Sammlungsspeicher(ordner);
        a.Sammlung.Stufen.Add(Neu("MM-1", "Quarz", ""));
        a.Speichere();
        b.Sammlung.Stufen.Add(Neu("MM-2", "Pyrit", ""));

        Assert.ThrowsExactly<FremdeAenderungException>(() => b.Speichere());
        Assert.AreEqual("MM-1", Sammlungsspeicher.LeseDatei(a.Datei)!.Stufen.Single().Nr);
        b.Speichere(true);
        Assert.AreEqual("MM-2", Sammlungsspeicher.LeseDatei(a.Datei)!.Stufen.Single().Nr);
    }

    [TestMethod]
    public void Kaputte_oder_fremde_Datei_wird_abgelehnt_und_bleibt_liegen() {
        foreach (var inhalt in new[] { "{kaputt", "{\"a\":1}", "[]", "{\"format\":\"digitaler-fundortzettel\",\"version\":2}" }) {
            File.WriteAllText(Path.Combine(ordner, "fundortzettel.json"), inhalt);
            Assert.ThrowsExactly<InvalidDataException>(() => new Sammlungsspeicher(ordner), inhalt);
            Assert.AreEqual(inhalt, File.ReadAllText(Path.Combine(ordner, "fundortzettel.json")));
        }
    }

    [TestMethod]
    public void Uebernehmen_verdoppelt_nichts() {
        var speicher = new Sammlungsspeicher(ordner);
        speicher.Sammlung.Stufen.Add(Neu("MM-1", "Quarz", ""));
        var gleiche = Neu("mm-1", "Pyrit", "");
        Assert.AreEqual(1, speicher.UebernimmStufen([gleiche, Neu("MM-2", "Pyrit", "")]));
        Assert.AreEqual(2, speicher.Sammlung.Stufen.Count);
    }

    [TestMethod]
    public void Foto_wird_verkleinert_und_verliert_den_Aufnahmeort() {
        var original = ErzeugeBild(4000, 3000, true);
        var ergebnis = Fotoablage.Wandle(original);

        using var bild = new MagickImage(ergebnis);
        Assert.AreEqual(MagickFormat.WebP, bild.Format);
        Assert.AreEqual((2000u, 1500u), (bild.Width, bild.Height));
        Assert.IsNull(bild.GetExifProfile());
        CollectionAssert.AreEqual(ergebnis, Fotoablage.Wandle(ergebnis), "Schon passende Bilder bleiben unverändert");
    }

    [TestMethod]
    public void Fotos_heissen_nach_der_Nummer() {
        var fotos = new Fotoablage(Path.Combine(ordner, "fotos"));
        Fotoentwurf[] zwei = [new() { Inhalt = [1], Bildbreite = " 2 mm " }, new() { Inhalt = [2] }];
        var erste = fotos.LegeAb("MM-1", "x", zwei).Fotos;
        CollectionAssert.AreEqual(new[] { "MM-1.webp", "MM-1 b.webp" }, erste.Select(f => f.Datei).ToArray());
        Assert.AreEqual("2 mm", erste[0].Bildbreite);

        // Neue Nummer: Dateien ziehen nach, verbotene Zeichen werden ersetzt
        var (neue, alte) = fotos.LegeAb("F/7", "x", erste.Select(f => new Fotoentwurf { Datei = f.Datei }));
        CollectionAssert.AreEqual(new[] { "F-7.webp", "F-7 b.webp" }, neue.Select(f => f.Datei).ToArray());
        fotos.Loesche(alte);
        Assert.IsNull(fotos.Lese("MM-1.webp"));
        CollectionAssert.AreEqual(new byte[] { 2 }, fotos.Lese("F-7 b.webp"));

        fotos.Entferne(["F-7.webp", "gibtsnicht.webp"]);
        Assert.IsTrue(File.Exists(Path.Combine(ordner, "fotos", "entfernt", "F-7.webp")));
        Assert.AreEqual("CON-", Fotoablage.GetStamm("CON", "x"));
        Assert.AreEqual("ohne Nummer x", Fotoablage.GetStamm("", "x"));
    }

    [TestMethod]
    public void Kristallformen_lassen_sich_aus_jeder_Richtung_zeichnen() {
        var formen = Ressourcen.LeseJson<Tracht[]>("trachten.json");
        Assert.AreEqual(formen.Length, formen.Select(f => f.Name).Distinct().Count());

        foreach (var name in formen.SelectMany(f => f.Minerale).Distinct()) {
            Assert.IsTrue(verzeichnis.IstMineral(name) || name == "Phillipsitreihe", name);
        }

        // Übersicht: jede Form in der gewohnten Ansicht und zweimal gedreht
        using var blatt = new Bitmap(12 * 130, (formen.Length + 3) / 4 * 150);
        using var g = Graphics.FromImage(blatt);
        g.Clear(Color.White);
        var uhr = System.Diagnostics.Stopwatch.StartNew();

        for (var n = 0; n < formen.Length; n++) {
            var zeichner = new Kristallzeichner(formen[n]);

            for (var k = 0; k < 3; k++) {
                zeichner.Zeichne(g, new Rectangle((n % 4 * 3 + k) * 130, n / 4 * 150, 125, 125), formen[n].Drehung + k * 65, k == 2 ? -20 : formen[n].Neigung, true);
            }

            g.DrawString(formen[n].Id, SystemFonts.DefaultFont, Brushes.Black, n % 4 * 390 + 5, n / 4 * 150 + 128);
        }

        Console.WriteLine(uhr.ElapsedMilliseconds + " ms für " + formen.Length * 3 + " Bilder");
        Assert.IsTrue(uhr.ElapsedMilliseconds < 5000);

        if (Environment.GetEnvironmentVariable("FUNDORTZETTEL_BILDER") is { } ziel) {
            blatt.Save(Path.Combine(ziel, "formen.png"));
        }
    }

    [TestMethod]
    public void Fundstellen_werden_schnell_gefunden() {
        var uhr = System.Diagnostics.Stopwatch.StartNew();
        var fundstellen = new Fundstellenverzeichnis(Path.Combine(AppContext.BaseDirectory, "Karte", "fundstellen.js"));
        var laden = uhr.ElapsedMilliseconds;
        uhr.Restart();

        foreach (var eingabe in new[] { "Grube Clara", "Tsumeb", "Poudrette", "red cloud", "Bou Azzer", "steinbruch" }) {
            Console.WriteLine($"{eingabe}: " + string.Join(" | ", fundstellen.Finde(eingabe, 5).Select(f => f.Fundort + (f.IstEindeutig ? "" : " *"))));
        }

        Console.WriteLine($"Laden {laden} ms, 6 Suchen {uhr.ElapsedMilliseconds} ms");
        Assert.IsTrue(uhr.ElapsedMilliseconds < 1500);
        Assert.AreEqual(0, fundstellen.Finde("Cla", 5).Count);
        Assert.AreEqual(0, fundstellen.Finde("gibtesnicht", 5).Count);
        Assert.AreEqual("Deutschland", fundstellen.Finde("Grube Clara", 1).Single().Land);
    }

    [TestMethod]
    public void Etikettenbogen_ist_masshaltig() {
        var stufen = Enumerable.Range(1, 80).Select(n => Neu("MM-" + n, "Calcit", "Freiberg, Sachsen")).ToList();
        using var druck = new Etikettendruck(stufen, 25);
        Assert.AreEqual(7, druck.JeZeile);
        Assert.AreEqual(77, druck.JeBlatt);

        // 10 Pixel je Millimeter: Schnittlinien liegen bei 10, 35, 60 mm
        using var bild = Zeichne(g => druck.ZeichneBlatt(g, 0));
        Assert.IsTrue(IstDunkel(100, 300) && IstDunkel(350, 300) && IstDunkel(600, 300) && IstDunkel(1850, 300));
        Assert.IsFalse(IstDunkel(108, 110) || IstDunkel(1900, 300));

        using var probe = Zeichne(Etikettendruck.ZeichneProbeblatt);

        if (Environment.GetEnvironmentVariable("FUNDORTZETTEL_BILDER") is { } ziel) {
            bild.Save(Path.Combine(ziel, "bogen.png"));
            probe.Save(Path.Combine(ziel, "probe.png"));
        }

        bool IstDunkel(int x, int y) => Enumerable.Range(-2, 5).Any(d => bild.GetPixel(x + d, y).GetBrightness() < 0.85);
    }

    [TestMethod]
    public void Zu_langer_Text_wird_gemeldet() {
        using var bild = Zeichne(g => {
            Assert.IsTrue(Etikettendruck.ZeichneEtikett(g, Neu("MM-1", "Calcit, Quarz, Fluorit, Baryt", "Grube Clara, Oberwolfach, Schwarzwald, Baden-Württemberg, Deutschland"), new RectangleF(10, 10, 25, 25)));
            Assert.IsFalse(Etikettendruck.ZeichneEtikett(g, Neu("MM-2", "Calcit", string.Join(" ", Enumerable.Repeat("Fundortname", 80))), new RectangleF(40, 10, 25, 25)));
        });
    }

    private static Bitmap Zeichne(Action<Graphics> zeichne) {
        var bild = new Bitmap(2100, 2970);
        bild.SetResolution(254, 254);
        using var g = Graphics.FromImage(bild);
        g.Clear(Color.White);
        g.PageUnit = GraphicsUnit.Millimeter;
        zeichne(g);
        return bild;
    }

    [TestMethod]
    public void Zehntausend_Stufen_bleiben_schnell() {
        var speicher = new Sammlungsspeicher(ordner);
        speicher.Sammlung.Stufen.AddRange(Enumerable.Range(0, 10000).Select(n => Neu("T-" + n, n % 2 == 0 ? "Quarz, Calcit" : "Titanit", "Grube " + n % 400)));
        var uhr = System.Diagnostics.Stopwatch.StartNew();
        var suche = new Stufensuche(verzeichnis);
        suche.Finde(speicher.Sammlung.Stufen, "quarz 77", Stufenfilter.Sammlung);
        var suchzeit = uhr.ElapsedMilliseconds;
        speicher.Speichere();
        Console.WriteLine($"Suche {suchzeit} ms, Speichern {uhr.ElapsedMilliseconds - suchzeit} ms");
        Assert.IsTrue(uhr.ElapsedMilliseconds < 3000);
    }

    internal static Stufe Neu(string nr, string minerale, string fundort) => new() { Id = Stufe.ErzeugeId(), Nr = nr, Minerale = Text.LeseMinerale(minerale), Fundort = fundort };

    internal static byte[] ErzeugeBild(uint breite, uint hoehe, bool mitOrt = false) {
        using var bild = new MagickImage("gradient:tomato-steelblue", new MagickReadSettings { Width = breite, Height = hoehe });

        if (mitOrt) {
            var exif = new ExifProfile();
            exif.SetValue(ExifTag.GPSLatitudeRef, "N");
            exif.SetValue(ExifTag.Copyright, "Test");
            bild.SetProfile(exif);
        }

        return bild.ToByteArray(MagickFormat.Jpeg);
    }
}
