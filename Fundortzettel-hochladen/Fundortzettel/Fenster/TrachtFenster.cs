using Fundortzettel.Logik;

namespace Fundortzettel.Fenster;

/// <summary>Auswahl der Kristallformen mit Zeichnungen; passende zum Mineral stehen vorn, die markierte dreht sich im Feld daneben.</summary>
public partial class TrachtFenster : Form {
    private static readonly string[] ausbildungen = ["nadelig", "haarförmig", "büschelig", "radialstrahlig", "rosettenförmig", "kugelig", "nierig",
        "krustig", "blättrig", "moosig", "Skelettkristall", "Zwilling", "Pseudomorphose", "derb"];

    private readonly List<string> unbekannte;

    public TrachtFenster(Mineralverzeichnis verzeichnis, string hauptmineral, List<string> gewaehlt) {
        InitializeComponent();

        var system = verzeichnis.FindeMineral(hauptmineral)?.System ?? "";
        var trachten = Ressourcen.LeseJson<Tracht[]>("trachten.json").OrderBy(GetRang).ToList();
        var klein = gewaehlt.Select(Logik.Text.Klein).ToHashSet();

        // Erst wenn das Handle besteht, kopiert die Bilderliste die Zeichnungen sofort und braucht die Originale nicht mehr
        bilder.ImageSize = LogicalToDeviceUnits(new Size(72, 72));
        _ = bilder.Handle;

        foreach (var tracht in trachten) {
            using var bild = Kristallzeichner.ErzeugeSymbol(tracht, bilder.ImageSize.Width);
            bilder.Images.Add(tracht.Id, bild);
            listeFormen.Items.Add(new ListViewItem(tracht.Name, tracht.Id) { Checked = klein.Contains(Logik.Text.Klein(tracht.Name)), Tag = tracht });
        }

        foreach (var ausbildung in ausbildungen) {
            listeAusbildung.Items.Add(ausbildung, klein.Contains(Logik.Text.Klein(ausbildung)));
        }

        // Frei eingetippte Angaben dürfen beim Übernehmen nicht verschwinden
        var bekannte = trachten.Select(t => t.Name).Concat(ausbildungen).Select(Logik.Text.Klein).ToHashSet();
        unbekannte = gewaehlt.Where(t => !bekannte.Contains(Logik.Text.Klein(t))).ToList();

        // Zuerst Formen des Minerals, dann des Kristallsystems
        int GetRang(Tracht t) => t.Minerale.Any(m => verzeichnis.IstGleichesMineral(m, hauptmineral)) ? 0 : system.Contains(t.System) && system != "" ? 1 : 2;
    }

    protected override void OnLoad(EventArgs e) {
        base.OnLoad(e);

        // Mit der ersten gewählten Form beginnen, sonst mit der passendsten
        var erste = listeFormen.Items.Cast<ListViewItem>().FirstOrDefault(form => form.Checked) ?? listeFormen.Items[0];
        erste.Selected = true;
        erste.EnsureVisible();
        ZeigeForm((Tracht)erste.Tag!);
    }

    private void ZeigeForm(Tracht tracht) {
        ansicht.Tracht = tracht;
        lblForm.Text = tracht.Name;
    }

    private void Formen_ItemSelectionChanged(object? sender, ListViewItemSelectionChangedEventArgs e) {
        if (e.IsSelected && e.Item?.Tag is Tracht tracht) {
            ZeigeForm(tracht);
        }
    }

    /// <summary>Angehakte Formen und Ausbildungen.</summary>
    public List<string> Gewaehlte => [.. listeFormen.CheckedItems.Cast<ListViewItem>().Select(e => e.Text), .. listeAusbildung.CheckedItems.Cast<string>(), .. unbekannte];
}
