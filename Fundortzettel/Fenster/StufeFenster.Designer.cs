#nullable disable
namespace Fundortzettel.Fenster;

partial class StufeFenster {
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
        tabelle = new TableLayoutPanel();
        lblNummer = new Label();
        txtNummer = new TextBox();
        lblMinerale = new Label();
        txtMinerale = new TextBox();
        lblFundort = new Label();
        txtFundort = new TextBox();
        lblTracht = new Label();
        txtTracht = new TextBox();
        btnFormen = new Button();
        lblHerkunft = new Label();
        cmbHerkunft = new ComboBox();
        lblVon = new Label();
        cmbVon = new ComboBox();
        lblDatum = new Label();
        txtDatum = new TextBox();
        lblBestimmung = new Label();
        cmbBestimmung = new ComboBox();
        lblAnzahl = new Label();
        numAnzahl = new NumericUpDown();
        lblAbzugeben = new Label();
        numAbzugeben = new NumericUpDown();
        lblPreis = new Label();
        txtPreis = new TextBox();
        lblNotiz = new Label();
        txtNotiz = new TextBox();
        fotokopf = new FlowLayoutPanel();
        btnFotos = new Button();
        lblFotos = new Label();
        fotoleiste = new FlowLayoutPanel();
        fuss = new FlowLayoutPanel();
        btnSpeichern = new Button();
        btnSchliessen = new Button();
        lblMeldung = new Label();
        tabelle.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numAnzahl).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numAbzugeben).BeginInit();
        fotokopf.SuspendLayout();
        fuss.SuspendLayout();
        SuspendLayout();
        //
        // tabelle
        //
        tabelle.ColumnCount = 4;
        tabelle.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tabelle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabelle.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tabelle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabelle.Controls.Add(lblNummer, 0, 0);
        tabelle.Controls.Add(txtNummer, 1, 0);
        tabelle.Controls.Add(lblDatum, 2, 0);
        tabelle.Controls.Add(txtDatum, 3, 0);
        tabelle.Controls.Add(lblMinerale, 0, 1);
        tabelle.Controls.Add(txtMinerale, 1, 1);
        tabelle.Controls.Add(lblFundort, 0, 2);
        tabelle.Controls.Add(txtFundort, 1, 2);
        tabelle.Controls.Add(lblTracht, 0, 3);
        tabelle.Controls.Add(txtTracht, 1, 3);
        tabelle.Controls.Add(btnFormen, 3, 3);
        tabelle.Controls.Add(lblHerkunft, 0, 4);
        tabelle.Controls.Add(cmbHerkunft, 1, 4);
        tabelle.Controls.Add(lblVon, 2, 4);
        tabelle.Controls.Add(cmbVon, 3, 4);
        tabelle.Controls.Add(lblBestimmung, 0, 5);
        tabelle.Controls.Add(cmbBestimmung, 1, 5);
        tabelle.Controls.Add(lblAnzahl, 0, 6);
        tabelle.Controls.Add(numAnzahl, 1, 6);
        tabelle.Controls.Add(lblAbzugeben, 2, 6);
        tabelle.Controls.Add(numAbzugeben, 3, 6);
        tabelle.Controls.Add(lblPreis, 2, 5);
        tabelle.Controls.Add(txtPreis, 3, 5);
        tabelle.Controls.Add(lblNotiz, 0, 8);
        tabelle.Controls.Add(txtNotiz, 1, 8);
        tabelle.Controls.Add(fotokopf, 0, 9);
        tabelle.Controls.Add(fotoleiste, 0, 10);
        tabelle.Controls.Add(fuss, 0, 11);
        tabelle.Dock = DockStyle.Fill;
        tabelle.Name = "tabelle";
        tabelle.Padding = new Padding(10);
        tabelle.RowCount = 12;
        tabelle.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tabelle.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tabelle.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tabelle.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tabelle.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tabelle.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tabelle.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tabelle.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tabelle.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tabelle.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tabelle.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tabelle.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tabelle.SetColumnSpan(txtMinerale, 3);
        tabelle.SetColumnSpan(txtFundort, 3);
        tabelle.SetColumnSpan(txtTracht, 2);
        tabelle.SetColumnSpan(txtNotiz, 3);
        tabelle.SetColumnSpan(fotokopf, 4);
        tabelle.SetColumnSpan(fotoleiste, 4);
        tabelle.SetColumnSpan(fuss, 4);
        //
        // lblNummer
        //
        lblNummer.Anchor = AnchorStyles.Left;
        lblNummer.AutoSize = true;
        lblNummer.Text = "Nummer";
        lblNummer.Name = "lblNummer";
        //
        // txtNummer
        //
        txtNummer.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtNummer.TabIndex = 0;
        txtNummer.Name = "txtNummer";
        //
        // lblMinerale
        //
        lblMinerale.Anchor = AnchorStyles.Left;
        lblMinerale.AutoSize = true;
        lblMinerale.Text = "Minerale";
        lblMinerale.Name = "lblMinerale";
        //
        // txtMinerale
        //
        txtMinerale.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtMinerale.TabIndex = 1;
        txtMinerale.PlaceholderText = "Calcit, Fluorit?, Quarz – das wichtigste zuerst, ? heißt unsicher";
        txtMinerale.Name = "txtMinerale";
        //
        // lblFundort
        //
        lblFundort.Anchor = AnchorStyles.Left;
        lblFundort.AutoSize = true;
        lblFundort.Text = "Fundort";
        lblFundort.Name = "lblFundort";
        //
        // txtFundort
        //
        txtFundort.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtFundort.TabIndex = 2;
        txtFundort.PlaceholderText = "Grube oder Bruch, Ort, Region, Land";
        txtFundort.Name = "txtFundort";
        //
        // lblTracht
        //
        lblTracht.Anchor = AnchorStyles.Left;
        lblTracht.AutoSize = true;
        lblTracht.Text = "Tracht";
        lblTracht.Name = "lblTracht";
        //
        // txtTracht
        //
        txtTracht.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtTracht.TabIndex = 3;
        txtTracht.Name = "txtTracht";
        //
        // btnFormen
        //
        btnFormen.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnFormen.TabIndex = 4;
        btnFormen.AutoSize = true;
        btnFormen.Text = "Formen zeigen …";
        btnFormen.UseVisualStyleBackColor = true;
        btnFormen.Name = "btnFormen";
        btnFormen.Click += Formen_Click;
        //
        // lblHerkunft
        //
        lblHerkunft.Anchor = AnchorStyles.Left;
        lblHerkunft.AutoSize = true;
        lblHerkunft.Text = "Herkunft";
        lblHerkunft.Name = "lblHerkunft";
        //
        // cmbHerkunft
        //
        cmbHerkunft.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbHerkunft.TabIndex = 5;
        cmbHerkunft.Name = "cmbHerkunft";
        cmbHerkunft.Items.AddRange(new object[] { "Eigenfund", "Tausch", "Geschenk", "Kauf" });
        cmbHerkunft.TextChanged += Herkunft_TextChanged;
        //
        // lblVon
        //
        lblVon.Anchor = AnchorStyles.Left;
        lblVon.AutoSize = true;
        lblVon.Text = "Von wem";
        lblVon.Name = "lblVon";
        //
        // cmbVon
        //
        cmbVon.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbVon.TabIndex = 6;
        cmbVon.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        cmbVon.AutoCompleteSource = AutoCompleteSource.ListItems;
        cmbVon.Name = "cmbVon";
        //
        // lblDatum
        //
        lblDatum.Anchor = AnchorStyles.Left;
        lblDatum.AutoSize = true;
        lblDatum.Text = "Datum";
        lblDatum.Name = "lblDatum";
        //
        // txtDatum
        //
        txtDatum.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtDatum.TabIndex = 0;
        txtDatum.PlaceholderText = "2026 oder 30.12.2026";
        txtDatum.Name = "txtDatum";
        //
        // lblBestimmung
        //
        lblBestimmung.Anchor = AnchorStyles.Left;
        lblBestimmung.AutoSize = true;
        lblBestimmung.Text = "Bestimmt durch";
        lblBestimmung.Name = "lblBestimmung";
        //
        // cmbBestimmung
        //
        cmbBestimmung.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbBestimmung.TabIndex = 7;
        cmbBestimmung.Name = "cmbBestimmung";
        cmbBestimmung.Items.AddRange(new object[] { "Augenschein", "EDX", "Raman", "XRD" });
        //
        // lblAnzahl
        //
        lblAnzahl.Anchor = AnchorStyles.Left;
        lblAnzahl.AutoSize = true;
        lblAnzahl.Text = "Anzahl";
        lblAnzahl.Name = "lblAnzahl";
        //
        // numAnzahl
        //
        numAnzahl.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        numAnzahl.TabIndex = 9;
        numAnzahl.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
        numAnzahl.Name = "numAnzahl";
        numAnzahl.ValueChanged += Anzahl_ValueChanged;
        //
        // lblAbzugeben
        //
        lblAbzugeben.Anchor = AnchorStyles.Left;
        lblAbzugeben.AutoSize = true;
        lblAbzugeben.Text = "davon abzugeben";
        lblAbzugeben.Name = "lblAbzugeben";
        //
        // numAbzugeben
        //
        numAbzugeben.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        numAbzugeben.TabIndex = 10;
        numAbzugeben.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
        numAbzugeben.Name = "numAbzugeben";
        //
        // lblPreis
        //
        lblPreis.Anchor = AnchorStyles.Left;
        lblPreis.AutoSize = true;
        lblPreis.Text = "Preis";
        lblPreis.Name = "lblPreis";
        //
        // txtPreis
        //
        txtPreis.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtPreis.TabIndex = 8;
        txtPreis.PlaceholderText = "nur für dich";
        txtPreis.Name = "txtPreis";
        //
        // lblNotiz
        //
        lblNotiz.Anchor = AnchorStyles.Left;
        lblNotiz.AutoSize = true;
        lblNotiz.Text = "Notiz";
        lblNotiz.Name = "lblNotiz";
        //
        // txtNotiz
        //
        txtNotiz.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtNotiz.TabIndex = 12;
        txtNotiz.Multiline = true;
        txtNotiz.ScrollBars = ScrollBars.Vertical;
        txtNotiz.Size = new Size(200, 56);
        txtNotiz.AcceptsReturn = true;
        txtNotiz.Name = "txtNotiz";
        //
        // fotokopf
        //
        fotokopf.AutoSize = true;
        fotokopf.Controls.Add(btnFotos);
        fotokopf.Controls.Add(lblFotos);
        fotokopf.Dock = DockStyle.Fill;
        fotokopf.Margin = new Padding(0);
        fotokopf.Name = "fotokopf";
        fotokopf.TabIndex = 13;
        //
        // btnFotos
        //
        btnFotos.AutoSize = true;
        btnFotos.TabIndex = 0;
        btnFotos.Text = "Fotos hinzufügen …";
        btnFotos.UseVisualStyleBackColor = true;
        btnFotos.Name = "btnFotos";
        btnFotos.Click += Fotos_Click;
        //
        // lblFotos
        //
        lblFotos.Anchor = AnchorStyles.Left;
        lblFotos.AutoSize = true;
        lblFotos.Name = "lblFotos";
        //
        // fotoleiste
        //
        fotoleiste.AutoScroll = true;
        fotoleiste.BackColor = SystemColors.Window;
        fotoleiste.Dock = DockStyle.Fill;
        fotoleiste.TabIndex = 14;
        fotoleiste.Name = "fotoleiste";
        //
        // fuss
        //
        fuss.AutoSize = true;
        fuss.Controls.Add(btnSpeichern);
        fuss.Controls.Add(btnSchliessen);
        fuss.Controls.Add(lblMeldung);
        fuss.Dock = DockStyle.Fill;
        fuss.Margin = new Padding(0, 6, 0, 0);
        fuss.Name = "fuss";
        fuss.TabIndex = 15;
        //
        // btnSpeichern
        //
        btnSpeichern.AutoSize = true;
        btnSpeichern.Padding = new Padding(8, 3, 8, 3);
        btnSpeichern.TabIndex = 0;
        btnSpeichern.Text = "Speichern";
        btnSpeichern.UseVisualStyleBackColor = true;
        btnSpeichern.Name = "btnSpeichern";
        btnSpeichern.Click += Speichern_Click;
        //
        // btnSchliessen
        //
        btnSchliessen.AutoSize = true;
        btnSchliessen.Padding = new Padding(8, 3, 8, 3);
        btnSchliessen.TabIndex = 1;
        btnSchliessen.Text = "Speichern und schließen";
        btnSchliessen.UseVisualStyleBackColor = true;
        btnSchliessen.Name = "btnSchliessen";
        btnSchliessen.Click += SpeichernSchliessen_Click;
        //
        // lblMeldung
        //
        lblMeldung.Anchor = AnchorStyles.Left;
        lblMeldung.AutoSize = true;
        lblMeldung.ForeColor = Color.DarkGreen;
        lblMeldung.Name = "lblMeldung";
        //
        // StufeFenster
        //
        AcceptButton = btnSpeichern;
        AllowDrop = true;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(760, 700);
        Controls.Add(tabelle);
        Font = new Font("Segoe UI", 10F);
        MinimizeBox = false;
        MinimumSize = new Size(620, 600);
        Name = "StufeFenster";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Stufe";
        DragDrop += Fenster_DragDrop;
        DragEnter += Fenster_DragEnter;
        tabelle.ResumeLayout(false);
        tabelle.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numAnzahl).EndInit();
        ((System.ComponentModel.ISupportInitialize)numAbzugeben).EndInit();
        fotokopf.ResumeLayout(false);
        fotokopf.PerformLayout();
        fuss.ResumeLayout(false);
        fuss.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel tabelle;
    private Label lblNummer;
    private TextBox txtNummer;
    private Label lblMinerale;
    private TextBox txtMinerale;
    private Label lblFundort;
    private TextBox txtFundort;
    private Label lblTracht;
    private TextBox txtTracht;
    private Button btnFormen;
    private Label lblHerkunft;
    private ComboBox cmbHerkunft;
    private Label lblVon;
    private ComboBox cmbVon;
    private Label lblDatum;
    private TextBox txtDatum;
    private Label lblBestimmung;
    private ComboBox cmbBestimmung;
    private Label lblAnzahl;
    private NumericUpDown numAnzahl;
    private Label lblAbzugeben;
    private NumericUpDown numAbzugeben;
    private Label lblPreis;
    private TextBox txtPreis;
    private Label lblNotiz;
    private TextBox txtNotiz;
    private FlowLayoutPanel fotokopf;
    private Button btnFotos;
    private Label lblFotos;
    private FlowLayoutPanel fotoleiste;
    private FlowLayoutPanel fuss;
    private Button btnSpeichern;
    private Button btnSchliessen;
    private Label lblMeldung;
}
