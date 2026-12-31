using Fundortzettel.Logik;

namespace Fundortzettel.Fenster;

/// <summary>Vorschläge unter einem Textfeld, mit Pfeiltasten, Eingabe, Tab oder Maus wählbar.</summary>
public sealed class Vorschlagsliste {
    private readonly TextBox feld;
    private readonly Func<List<Vorschlag>> hole;
    private readonly Action<string> uebernimm;
    private readonly ListBox liste = new() { Visible = false, IntegralHeight = false, TabStop = false };
    private List<Vorschlag> vorschlaege = [];
    private bool uebernimmtGerade;

    /// <param name="hole">Liefert die Vorschläge zum jetzigen Text des Feldes.</param>
    /// <param name="uebernimm">Schreibt den gewählten Vorschlag in das Feld.</param>
    public Vorschlagsliste(TextBox feld, Func<List<Vorschlag>> hole, Action<string> uebernimm) {
        this.feld = feld;
        this.hole = hole;
        this.uebernimm = uebernimm;

        feld.TextChanged += (_, _) => Zeige();
        feld.Leave += (_, _) => liste.Visible = false;
        feld.KeyDown += Feld_KeyDown;

        // Eingabe und Tab gehören der Liste, solange dort etwas gewählt ist
        feld.PreviewKeyDown += (_, e) => e.IsInputKey |= liste.Visible && (e.KeyCode == Keys.Escape || liste.SelectedIndex >= 0 && e.KeyCode is Keys.Enter or Keys.Tab);

        // Beim Drücken übernehmen, bevor das Feld den Fokus verliert
        liste.MouseDown += (_, e) => Nimm(liste.IndexFromPoint(e.Location));
    }

    public bool IstOffen => liste.Visible;

    private void Zeige() {
        // Nur beim Tippen, nicht beim Füllen des Fensters
        if (uebernimmtGerade || !feld.Focused) {
            return;
        }

        vorschlaege = hole();
        liste.Visible = vorschlaege.Count > 0;

        if (vorschlaege.Count == 0) {
            return;
        }

        var fenster = feld.FindForm()!;

        if (liste.Parent == null) {
            liste.Font = feld.Font;
            fenster.Controls.Add(liste);
        }

        liste.Items.Clear();
        liste.Items.AddRange(vorschlaege.Select(v => (object)(v.Hinweis == "" ? v.Name : $"{v.Name}   {v.Hinweis}")).ToArray());
        liste.Location = fenster.PointToClient(feld.PointToScreen(new Point(-2, feld.Height)));
        liste.Size = new Size(feld.Width, liste.ItemHeight * vorschlaege.Count + 6);
        liste.BringToFront();
    }

    private void Feld_KeyDown(object? sender, KeyEventArgs e) {
        if (!liste.Visible) {
            return;
        }

        if (e.KeyCode is Keys.Down or Keys.Up) {
            var schritt = e.KeyCode == Keys.Down ? 1 : -1;
            liste.SelectedIndex = Math.Clamp(liste.SelectedIndex + schritt, 0, vorschlaege.Count - 1);
        } else if (e.KeyCode == Keys.Escape) {
            liste.Visible = false;
        } else if (e.KeyCode is Keys.Enter or Keys.Tab && liste.SelectedIndex >= 0) {
            Nimm(liste.SelectedIndex);
        } else {
            return;
        }

        e.Handled = e.SuppressKeyPress = true;
    }

    private void Nimm(int stelle) {
        if (stelle < 0 || stelle >= vorschlaege.Count) {
            return;
        }

        uebernimmtGerade = true;
        uebernimm(vorschlaege[stelle].Name);
        uebernimmtGerade = false;

        liste.Visible = false;
        feld.SelectionStart = feld.TextLength;
    }
}
