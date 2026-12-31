using System.Runtime.InteropServices;

namespace Fundortzettel.Fenster;

/// <summary>Farben und Schriften des Programms an einer Stelle. Jedes Fenster ruft nach InitializeComponent Wende(this) auf.</summary>
public static class Gestaltung {
    // Oberfläche: hell und kühl, dazu Azuritblau und Malachitgrün
    public static readonly Color Hintergrund = Color.FromArgb(243, 245, 249);
    public static readonly Color Flaeche = Color.White;
    public static readonly Color Tinte = Color.FromArgb(28, 38, 51);
    public static readonly Color TinteHell = Color.FromArgb(88, 102, 120);
    public static readonly Color Linie = Color.FromArgb(211, 219, 230);
    public static readonly Color Kopf = Color.FromArgb(22, 53, 98);
    public static readonly Color KopfHell = Color.FromArgb(43, 84, 142);
    public static readonly Color KopfText = Color.FromArgb(240, 245, 252);
    public static readonly Color Malachit = Color.FromArgb(24, 128, 84);
    public static readonly Color Auswahl = Color.FromArgb(219, 231, 247);

    // Der Fundortzettel ist das einzige Stück Papier im Programm
    public static readonly Color Zettelpapier = Color.FromArgb(252, 248, 238);
    public static readonly Color Zettelrahmen = Color.FromArgb(22, 53, 98);

    public const string ZIERSCHRIFT = "Georgia";

    /// <summary>Gibt dem Fenster und allem darin das gemeinsame Aussehen.</summary>
    /// <param name="hauptknopf">Der wichtigste Knopf wird grün hervorgehoben.</param>
    public static void Wende(ContainerControl fenster, Button? hauptknopf = null) {
        fenster.BackColor = Hintergrund;
        fenster.ForeColor = Tinte;

        foreach (var element in GetAlle(fenster)) {
            Faerbe(element, element == hauptknopf);
        }

        if (fenster is Form form) {
            form.Icon = Programmsymbol;
            form.HandleCreated += (_, _) => FaerbeTitelzeile(form);
        }
    }

    /// <summary>Setzt eine Leiste in Azuritblau ab.</summary>
    public static void WendeKopf(Control leiste) {
        leiste.BackColor = Kopf;
        leiste.ForeColor = KopfText;

        foreach (var auswahl in GetAlle(leiste).OfType<ComboBox>()) {
            auswahl.FlatStyle = FlatStyle.Flat;
        }

        foreach (var feld in GetAlle(leiste).OfType<TextBox>()) {
            feld.BorderStyle = BorderStyle.FixedSingle;
        }

        foreach (var knopf in GetAlle(leiste).OfType<Button>().Where(k => k.BackColor != Malachit)) {
            knopf.BackColor = Kopf;
            knopf.ForeColor = KopfText;
            knopf.FlatAppearance.BorderColor = KopfHell;
            knopf.FlatAppearance.MouseOverBackColor = KopfHell;
            knopf.FlatAppearance.MouseDownBackColor = Tinte;
        }
    }

    private static Icon Programmsymbol { get; } = LeseSymbol();

    private static Icon LeseSymbol() {
        using var strom = Logik.Ressourcen.Oeffne("fundortzettel.ico");
        return new Icon(strom);
    }

    private static IEnumerable<Control> GetAlle(Control wurzel) => wurzel.Controls.Cast<Control>().SelectMany(e => GetAlle(e).Prepend(e));

    private static void Faerbe(Control element, bool istHaupt) {
        switch (element) {
            case Button knopf:
                knopf.FlatStyle = FlatStyle.Flat;
                knopf.UseVisualStyleBackColor = false;
                knopf.BackColor = istHaupt ? Malachit : Flaeche;
                knopf.ForeColor = istHaupt ? Color.White : Tinte;
                knopf.FlatAppearance.BorderColor = istHaupt ? Malachit : Linie;
                knopf.FlatAppearance.MouseOverBackColor = istHaupt ? Color.FromArgb(32, 150, 100) : Auswahl;
                knopf.FlatAppearance.MouseDownBackColor = istHaupt ? Color.FromArgb(17, 98, 64) : Linie;
                break;

            case ListView or CheckedListBox:
                element.BackColor = Flaeche;
                element.ForeColor = Tinte;
                break;

            case DataGridView gitter:
                FaerbeGitter(gitter);
                break;

            case ToolStrip leiste:
                FaerbeLeiste(leiste);
                break;
        }
    }

    private static void FaerbeGitter(DataGridView gitter) {
        gitter.BackgroundColor = Flaeche;
        gitter.GridColor = Color.FromArgb(230, 235, 242);
        gitter.EnableHeadersVisualStyles = false;
        gitter.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

        var kopf = gitter.ColumnHeadersDefaultCellStyle;
        kopf.BackColor = kopf.SelectionBackColor = Hintergrund;
        kopf.ForeColor = kopf.SelectionForeColor = TinteHell;
        kopf.Padding = new Padding(4, 6, 4, 6);

        // Gewählte Zeile hell statt Windows-Blau, damit das Vorschaubild erkennbar bleibt
        var zelle = gitter.DefaultCellStyle;
        zelle.BackColor = Flaeche;
        zelle.ForeColor = zelle.SelectionForeColor = Tinte;
        zelle.SelectionBackColor = Auswahl;
        zelle.Padding = new Padding(4, 0, 4, 0);
    }

    private static void FaerbeLeiste(ToolStrip leiste) {
        var istMenue = leiste is MenuStrip;
        leiste.BackColor = istMenue ? Kopf : Hintergrund;
        leiste.ForeColor = istMenue ? KopfText : TinteHell;
        leiste.Renderer = new ToolStripProfessionalRenderer(new Leistenfarben()) { RoundedEdges = false };

        foreach (var eintrag in leiste.Items.OfType<ToolStripMenuItem>()) {
            eintrag.ForeColor = KopfText;

            foreach (ToolStripItem unterpunkt in eintrag.DropDownItems) {
                unterpunkt.ForeColor = Tinte;
            }

            // Aufgeklappt wird der Menüpunkt hell, dann braucht er dunkle Schrift
            eintrag.DropDownOpened += (_, _) => eintrag.ForeColor = Tinte;
            eintrag.DropDownClosed += (_, _) => eintrag.ForeColor = KopfText;
        }
    }

    /// <summary>Titelzeile in der Farbe des Kopfes; ältere Windows-Fassungen übergehen das.</summary>
    private static void FaerbeTitelzeile(Form fenster) {
        SetzeAttribut(35, Kopf);
        SetzeAttribut(36, KopfText);

        void SetzeAttribut(int attribut, Color farbe) {
            var wert = ColorTranslator.ToWin32(farbe);
            _ = DwmSetWindowAttribute(fenster.Handle, attribut, ref wert, sizeof(int));
        }
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(nint fenster, int attribut, ref int wert, int groesse);

    /// <summary>Farben der Menüs.</summary>
    private sealed class Leistenfarben : ProfessionalColorTable {
        public override Color MenuItemSelected => Auswahl;
        public override Color MenuItemBorder => Linie;
        public override Color MenuItemSelectedGradientBegin => KopfHell;
        public override Color MenuItemSelectedGradientEnd => KopfHell;
        public override Color MenuItemPressedGradientBegin => Flaeche;
        public override Color MenuItemPressedGradientEnd => Flaeche;
        public override Color ToolStripDropDownBackground => Flaeche;
        public override Color ImageMarginGradientBegin => Flaeche;
        public override Color ImageMarginGradientMiddle => Flaeche;
        public override Color ImageMarginGradientEnd => Flaeche;
        public override Color MenuBorder => Linie;
        public override Color SeparatorDark => Linie;
        public override Color SeparatorLight => Flaeche;
        public override Color MenuStripGradientBegin => Kopf;
        public override Color MenuStripGradientEnd => Kopf;
        public override Color StatusStripGradientBegin => Hintergrund;
        public override Color StatusStripGradientEnd => Hintergrund;
        public override Color StatusStripBorder => Linie;
    }
}
