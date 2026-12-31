using System.ComponentModel;
using Fundortzettel.Logik;

namespace Fundortzettel.Fenster;

/// <summary>Feld, in dem sich ein Kristall dreht. Mit gedrückter Maustaste dreht man ihn selbst, ein Doppelklick lässt ihn wieder laufen.</summary>
public class KristallAnsicht : Control {
    private const float GRAD_JE_BILD = 1.2f;

    private readonly System.Windows.Forms.Timer uhr = new() { Interval = 40 };
    private Kristallzeichner? zeichner;
    private Tracht? tracht;
    private Point letzteMaus;
    private float drehung, neigung;

    public KristallAnsicht() {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Gestaltung.Flaeche;
        Cursor = Cursors.SizeAll;
        uhr.Tick += (_, _) => Drehe(GRAD_JE_BILD, 0);
    }

    /// <summary>true: Der Kristall steht still und dreht sich nur, solange die Maus darüber ist.</summary>
    [DefaultValue(false)]
    public bool DrehtNurUnterMaus { get; set; }

    /// <summary>Gezeigte Form; null leert das Feld.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Tracht? Tracht {
        get => tracht;
        set {
            tracht = value;
            zeichner = value == null ? null : new Kristallzeichner(value);
            (drehung, neigung) = (value?.Drehung ?? 0, value?.Neigung ?? 0);
            uhr.Enabled = value != null && !DesignMode && !DrehtNurUnterMaus;
            Invalidate();
        }
    }

    /// <summary>Dreht der Kristall sich gerade von selbst?</summary>
    [Browsable(false)]
    public bool Laeuft => uhr.Enabled;

    private void Drehe(float umAchse, float nachVorn) {
        drehung = (drehung + umAchse) % 360;

        // Nicht überkippen: von genau oben bis genau unten
        neigung = Math.Clamp(neigung + nachVorn, -90, 90);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e) {
        base.OnPaint(e);

        if (ClientSize.Width > 10 && ClientSize.Height > 10) {
            zeichner?.Zeichne(e.Graphics, ClientRectangle, drehung, neigung, false);
        }
    }

    protected override void OnMouseEnter(EventArgs e) {
        base.OnMouseEnter(e);

        if (DrehtNurUnterMaus) {
            uhr.Enabled = tracht != null;
        }
    }

    protected override void OnMouseLeave(EventArgs e) {
        base.OnMouseLeave(e);

        if (DrehtNurUnterMaus) {
            uhr.Stop();
        }
    }

    protected override void OnMouseDown(MouseEventArgs e) {
        base.OnMouseDown(e);
        uhr.Stop();
        letzteMaus = e.Location;
    }

    protected override void OnMouseMove(MouseEventArgs e) {
        base.OnMouseMove(e);

        if (e.Button != MouseButtons.Left) {
            return;
        }

        // Einmal über die ganze Breite gezogen ist eine halbe Drehung
        var gradJePunkt = 180f / Math.Max(1, Width);
        Drehe((letzteMaus.X - e.X) * -gradJePunkt, (e.Y - letzteMaus.Y) * gradJePunkt);
        letzteMaus = e.Location;
    }

    protected override void OnDoubleClick(EventArgs e) {
        base.OnDoubleClick(e);
        uhr.Enabled = tracht != null;
    }

    protected override void Dispose(bool disposing) {
        if (disposing) {
            uhr.Dispose();
        }

        base.Dispose(disposing);
    }
}
