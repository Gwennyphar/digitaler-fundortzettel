using System.Diagnostics;
using System.Text.Json;
using Fundortzettel.Logik;
using Fundortzettel.Modelle;
using Microsoft.Web.WebView2.Core;

namespace Fundortzettel.Fenster;

/// <summary>Weltkarte der Fundorte. Die Karte selbst ist eine Webseite im Unterordner „Karte“, die im Fenster läuft.</summary>
public partial class KartenFenster : Form {
    private const string KARTENSEITE = "https://karte.fundortzettel.example/";
    private const string FOTOSEITE = "fotos.fundortzettel.example";

    private readonly Sammlungsspeicher speicher;
    private readonly string suche;
    private readonly Func<bool> speichereSammlung;
    private readonly Action<Stufe> oeffneStufe;

    /// <param name="suche">Suchtext aus dem Hauptfenster; die Karte beginnt mit denselben Treffern.</param>
    /// <param name="speichereSammlung">Schreibt die Sammlung und liefert false, wenn das nicht geklappt hat.</param>
    /// <param name="oeffneStufe">Öffnet das Eingabefenster für eine angeklickte Stufe.</param>
    public KartenFenster(Sammlungsspeicher speicher, string suche, Func<bool> speichereSammlung, Action<Stufe> oeffneStufe) {
        InitializeComponent();
        this.speicher = speicher;
        this.suche = suche;
        this.speichereSammlung = speichereSammlung;
        this.oeffneStufe = oeffneStufe;
    }

    protected override async void OnLoad(EventArgs e) {
        base.OnLoad(e);

        try {
            await StarteKarteAsync();
        } catch (Exception fehler) when (fehler is WebView2RuntimeNotFoundException or System.Runtime.InteropServices.COMException or IOException or UnauthorizedAccessException) {
            MessageBox.Show(this, "Die Karte lässt sich nicht öffnen. Sie braucht die „WebView2-Laufzeit“ von Microsoft, die bei Windows 11 dabei ist.\n\n" + fehler.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
        }
    }

    private async Task StarteKarteAsync() {
        var ablage = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Fundortzettel", "Karte");
        await ansicht.EnsureCoreWebView2Async(await CoreWebView2Environment.CreateAsync(null, ablage));

        // Beide Adressen gibt es nur in diesem Fenster, sie zeigen auf Ordner der Festplatte
        var browser = ansicht.CoreWebView2;
        browser.SetVirtualHostNameToFolderMapping(new Uri(KARTENSEITE).Host, Path.Combine(AppContext.BaseDirectory, "Karte"), CoreWebView2HostResourceAccessKind.DenyCors);
        Directory.CreateDirectory(speicher.Fotos.Ordner);
        browser.SetVirtualHostNameToFolderMapping(FOTOSEITE, speicher.Fotos.Ordner, CoreWebView2HostResourceAccessKind.DenyCors);

        browser.WebMessageReceived += Karte_Nachricht;
        browser.NavigationStarting += (_, e) => {
            if (!e.Uri.StartsWith(KARTENSEITE, StringComparison.Ordinal)) {
                e.Cancel = true;
                OeffneImBrowser(e.Uri);
            }
        };
        browser.NewWindowRequested += (_, e) => {
            e.Handled = true;
            OeffneImBrowser(e.Uri);
        };
        browser.Navigate(KARTENSEITE + "karte.html");
    }

    /// <summary>Links zu den Kartenquellen gehören in den normalen Browser.</summary>
    private static void OeffneImBrowser(string adresse) {
        if (adresse.StartsWith("https://", StringComparison.Ordinal)) {
            Process.Start(new ProcessStartInfo(adresse) { UseShellExecute = true });
        }
    }

    private void SendeSammlung(string? suchtext) {
        var nachricht = JsonSerializer.Serialize(new { sammlung = speicher.Sammlung, suche = suchtext }, JsonSerializerOptions.Web);
        ansicht.CoreWebView2.PostWebMessageAsJson(nachricht);
    }

    private void Karte_Nachricht(object? sender, CoreWebView2WebMessageReceivedEventArgs e) {
        using var json = JsonDocument.Parse(e.WebMessageAsJson);
        var nachricht = json.RootElement;

        switch (nachricht.GetProperty("art").GetString()) {
            case "bereit":
                SendeSammlung(suche);
                break;

            case "orte":
                UebernimmOrte(nachricht.GetProperty("orte").Deserialize<List<Ortslage>>(JsonSerializerOptions.Web)!);
                break;

            case "stufe":
                var id = nachricht.GetProperty("id").GetString();

                // Erst nach der Rückkehr aus dem Browserereignis öffnen, ein Dialog darin würde die Karte blockieren
                BeginInvoke(() => BearbeiteStufe(id));
                break;
        }
    }

    private void UebernimmOrte(List<Ortslage> orte) {
        var alte = speicher.Sammlung.Orte;
        speicher.Sammlung.Orte = orte;

        // Meldungen beim Speichern ebenfalls erst nach dem Browserereignis zeigen
        BeginInvoke(() => {
            if (speichereSammlung()) {
                return;
            }

            if (ReferenceEquals(speicher.Sammlung.Orte, orte)) {
                speicher.Sammlung.Orte = alte;
            }

            SendeSammlung(null);
        });
    }

    private void BearbeiteStufe(string? id) {
        if (speicher.Sammlung.Stufen.FirstOrDefault(s => s.Id == id) is { } stufe) {
            oeffneStufe(stufe);
            SendeSammlung(null);
        }
    }
}
