#nullable disable
namespace Fundortzettel.Fenster;

partial class FotoKachel {
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing) {
        if (disposing && (components != null)) {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Vom Windows Form-Designer generierter Code

    private void InitializeComponent() {
        components = new System.ComponentModel.Container();
        bildFoto = new PictureBox();
        txtBildbreite = new TextBox();
        btnVor = new Button();
        btnEntfernen = new Button();
        lblFehlt = new Label();
        ((System.ComponentModel.ISupportInitialize)bildFoto).BeginInit();
        SuspendLayout();
        //
        // bildFoto
        //
        bildFoto.BackColor = Color.FromArgb(29, 24, 16);
        bildFoto.Location = new Point(3, 3);
        bildFoto.Size = new Size(160, 120);
        bildFoto.SizeMode = PictureBoxSizeMode.Zoom;
        bildFoto.TabStop = false;
        bildFoto.Name = "bildFoto";
        //
        // lblFehlt
        //
        lblFehlt.AutoSize = true;
        lblFehlt.Location = new Point(8, 8);
        lblFehlt.Text = "Bild fehlt";
        lblFehlt.Visible = false;
        lblFehlt.Name = "lblFehlt";
        //
        // txtBildbreite
        //
        txtBildbreite.Location = new Point(3, 127);
        txtBildbreite.PlaceholderText = "Bildbreite, z. B. 2 mm";
        txtBildbreite.Size = new Size(160, 25);
        txtBildbreite.TabIndex = 0;
        txtBildbreite.Name = "txtBildbreite";
        txtBildbreite.TextChanged += Bildbreite_TextChanged;
        //
        // btnVor
        //
        btnVor.Location = new Point(3, 156);
        btnVor.Size = new Size(66, 28);
        btnVor.TabIndex = 1;
        btnVor.Text = "Vor";
        btnVor.UseVisualStyleBackColor = true;
        btnVor.Name = "btnVor";
        btnVor.Click += Vor_Click;
        //
        // btnEntfernen
        //
        btnEntfernen.Location = new Point(73, 156);
        btnEntfernen.Size = new Size(90, 28);
        btnEntfernen.TabIndex = 2;
        btnEntfernen.Text = "Entfernen";
        btnEntfernen.UseVisualStyleBackColor = true;
        btnEntfernen.Name = "btnEntfernen";
        btnEntfernen.Click += Entfernen_Click;
        //
        // FotoKachel
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(lblFehlt);
        Controls.Add(bildFoto);
        Controls.Add(txtBildbreite);
        Controls.Add(btnVor);
        Controls.Add(btnEntfernen);
        Font = new Font("Segoe UI", 10F);
        Name = "FotoKachel";
        Size = new Size(166, 188);
        ((System.ComponentModel.ISupportInitialize)bildFoto).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private PictureBox bildFoto;
    private TextBox txtBildbreite;
    private Button btnVor;
    private Button btnEntfernen;
    private Label lblFehlt;
}
