#nullable disable
namespace Fundortzettel.Fenster;

partial class KartenFenster {
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing) {
        if (disposing && (components != null)) {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Vom Windows Form-Designer generierter Code

    private void InitializeComponent() {
        ansicht = new Microsoft.Web.WebView2.WinForms.WebView2();
        ((System.ComponentModel.ISupportInitialize)ansicht).BeginInit();
        SuspendLayout();
        //
        // ansicht
        //
        ansicht.DefaultBackgroundColor = Color.FromArgb(243, 245, 249);
        ansicht.Dock = DockStyle.Fill;
        ansicht.Name = "ansicht";
        ansicht.TabIndex = 0;
        ansicht.ZoomFactor = 1D;
        //
        // KartenFenster
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1184, 720);
        Controls.Add(ansicht);
        Font = new Font("Segoe UI", 10F);
        MinimizeBox = false;
        MinimumSize = new Size(760, 480);
        Name = "KartenFenster";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Karte der Fundorte";
        ((System.ComponentModel.ISupportInitialize)ansicht).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private Microsoft.Web.WebView2.WinForms.WebView2 ansicht;
}
