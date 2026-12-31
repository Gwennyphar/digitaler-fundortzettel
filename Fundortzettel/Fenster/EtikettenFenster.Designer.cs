#nullable disable
namespace Fundortzettel.Fenster;

partial class EtikettenFenster {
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
        kopf = new TableLayoutPanel();
        lblMenge = new Label();
        cmbMenge = new ComboBox();
        chkJeStueck = new CheckBox();
        lblKante = new Label();
        numKante = new NumericUpDown();
        btnProbeblatt = new Button();
        btnDrucken = new Button();
        vorschau = new PrintPreviewControl();
        fuss = new TableLayoutPanel();
        lblStand = new Label();
        lblBlatt = new Label();
        numBlatt = new NumericUpDown();
        kopf.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numKante).BeginInit();
        fuss.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numBlatt).BeginInit();
        SuspendLayout();
        //
        // kopf
        //
        kopf.AutoSize = true;
        kopf.ColumnCount = 8;
        kopf.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        kopf.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        kopf.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        kopf.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        kopf.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        kopf.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        kopf.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        kopf.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        kopf.Controls.Add(lblMenge, 0, 0);
        kopf.Controls.Add(cmbMenge, 1, 0);
        kopf.Controls.Add(chkJeStueck, 2, 0);
        kopf.Controls.Add(lblKante, 3, 0);
        kopf.Controls.Add(numKante, 4, 0);
        kopf.Controls.Add(btnProbeblatt, 6, 0);
        kopf.Controls.Add(btnDrucken, 7, 0);
        kopf.Dock = DockStyle.Top;
        kopf.Name = "kopf";
        kopf.Padding = new Padding(8);
        kopf.RowCount = 1;
        kopf.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        //
        // lblMenge
        //
        lblMenge.Anchor = AnchorStyles.Left;
        lblMenge.AutoSize = true;
        lblMenge.Text = "Etiketten für";
        lblMenge.Name = "lblMenge";
        //
        // cmbMenge
        //
        cmbMenge.Anchor = AnchorStyles.Left;
        cmbMenge.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMenge.Size = new Size(190, 25);
        cmbMenge.TabIndex = 0;
        cmbMenge.Name = "cmbMenge";
        cmbMenge.Items.AddRange(new object[] { "Noch nicht gedruckte", "Nur die gewählte Stufe", "Alle Treffer der Suche" });
        cmbMenge.SelectedIndexChanged += Auswahl_Changed;
        //
        // chkJeStueck
        //
        chkJeStueck.Anchor = AnchorStyles.Left;
        chkJeStueck.AutoSize = true;
        chkJeStueck.Margin = new Padding(12, 3, 3, 3);
        chkJeStueck.TabIndex = 1;
        chkJeStueck.Text = "eins je Stück";
        chkJeStueck.UseVisualStyleBackColor = true;
        chkJeStueck.Name = "chkJeStueck";
        chkJeStueck.CheckedChanged += Auswahl_Changed;
        //
        // lblKante
        //
        lblKante.Anchor = AnchorStyles.Left;
        lblKante.AutoSize = true;
        lblKante.Margin = new Padding(12, 0, 3, 0);
        lblKante.Text = "Größe in mm";
        lblKante.Name = "lblKante";
        //
        // numKante
        //
        numKante.Anchor = AnchorStyles.Left;
        numKante.DecimalPlaces = 1;
        numKante.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
        numKante.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
        numKante.Minimum = new decimal(new int[] { 15, 0, 0, 0 });
        numKante.Size = new Size(70, 25);
        numKante.TabIndex = 2;
        numKante.Value = new decimal(new int[] { 25, 0, 0, 0 });
        numKante.Name = "numKante";
        numKante.ValueChanged += Auswahl_Changed;
        //
        // btnProbeblatt
        //
        btnProbeblatt.AutoSize = true;
        btnProbeblatt.Padding = new Padding(6, 2, 6, 2);
        btnProbeblatt.TabIndex = 3;
        btnProbeblatt.Text = "Probeblatt drucken …";
        btnProbeblatt.UseVisualStyleBackColor = true;
        btnProbeblatt.Name = "btnProbeblatt";
        btnProbeblatt.Click += Probeblatt_Click;
        //
        // btnDrucken
        //
        btnDrucken.AutoSize = true;
        btnDrucken.Padding = new Padding(6, 2, 6, 2);
        btnDrucken.TabIndex = 4;
        btnDrucken.Text = "Drucken …";
        btnDrucken.UseVisualStyleBackColor = true;
        btnDrucken.Name = "btnDrucken";
        btnDrucken.Click += Drucken_Click;
        //
        // vorschau
        //
        vorschau.AutoZoom = true;
        vorschau.Dock = DockStyle.Fill;
        vorschau.TabIndex = 5;
        vorschau.UseAntiAlias = true;
        vorschau.Name = "vorschau";
        //
        // fuss
        //
        fuss.AutoSize = true;
        fuss.ColumnCount = 3;
        fuss.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        fuss.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        fuss.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        fuss.Controls.Add(lblStand, 0, 0);
        fuss.Controls.Add(lblBlatt, 1, 0);
        fuss.Controls.Add(numBlatt, 2, 0);
        fuss.Dock = DockStyle.Bottom;
        fuss.Name = "fuss";
        fuss.Padding = new Padding(8, 4, 8, 4);
        fuss.RowCount = 1;
        fuss.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        //
        // lblStand
        //
        lblStand.Anchor = AnchorStyles.Left;
        lblStand.AutoSize = true;
        lblStand.Name = "lblStand";
        //
        // lblBlatt
        //
        lblBlatt.Anchor = AnchorStyles.Right;
        lblBlatt.AutoSize = true;
        lblBlatt.Text = "Blatt";
        lblBlatt.Name = "lblBlatt";
        //
        // numBlatt
        //
        numBlatt.Anchor = AnchorStyles.Right;
        numBlatt.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
        numBlatt.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numBlatt.Size = new Size(60, 25);
        numBlatt.TabIndex = 6;
        numBlatt.Value = new decimal(new int[] { 1, 0, 0, 0 });
        numBlatt.Name = "numBlatt";
        numBlatt.ValueChanged += Blatt_ValueChanged;
        //
        // EtikettenFenster
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(960, 740);
        Controls.Add(vorschau);
        Controls.Add(kopf);
        Controls.Add(fuss);
        Font = new Font("Segoe UI", 10F);
        MinimizeBox = false;
        MinimumSize = new Size(860, 480);
        Name = "EtikettenFenster";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Etiketten drucken";
        kopf.ResumeLayout(false);
        kopf.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numKante).EndInit();
        fuss.ResumeLayout(false);
        fuss.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numBlatt).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel kopf;
    private Label lblMenge;
    private ComboBox cmbMenge;
    private CheckBox chkJeStueck;
    private Label lblKante;
    private NumericUpDown numKante;
    private Button btnProbeblatt;
    private Button btnDrucken;
    private PrintPreviewControl vorschau;
    private TableLayoutPanel fuss;
    private Label lblStand;
    private Label lblBlatt;
    private NumericUpDown numBlatt;
}
