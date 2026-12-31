using Fundortzettel.Logik;

namespace Fundortzettel.Fenster;

/// <summary>Ein Foto im Eingabefenster mit Bildbreite und Knöpfen.</summary>
public partial class FotoKachel : UserControl {

    public FotoKachel(Fotoentwurf entwurf, Bitmap? bild) {
        InitializeComponent();
        Gestaltung.Wende(this);
        Entwurf = entwurf;
        bildFoto.Image = bild;
        txtBildbreite.Text = entwurf.Bildbreite;
        lblFehlt.Visible = bild == null;
        Disposed += (_, _) => bild?.Dispose();
    }

    public Fotoentwurf Entwurf { get; }

    /// <summary>Foto soll aus der Stufe entfernt werden.</summary>
    public event EventHandler? Entfernt;

    /// <summary>Foto soll eine Stelle nach vorn; das erste ist das Titelbild.</summary>
    public event EventHandler? NachVorn;

    private void Bildbreite_TextChanged(object? sender, EventArgs e) => Entwurf.Bildbreite = txtBildbreite.Text;
    private void Entfernen_Click(object? sender, EventArgs e) => Entfernt?.Invoke(this, e);
    private void Vor_Click(object? sender, EventArgs e) => NachVorn?.Invoke(this, e);
}
