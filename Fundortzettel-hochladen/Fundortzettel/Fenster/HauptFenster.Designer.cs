#nullable disable
namespace Fundortzettel.Fenster;

partial class HauptFenster {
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
        menue = new MenuStrip();
        mnuSammlung = new ToolStripMenuItem();
        mnuOrdner = new ToolStripMenuItem();
        mnuExplorer = new ToolStripMenuItem();
        mnuUebernehmen = new ToolStripMenuItem();
        mnuTrenner = new ToolStripSeparator();
        mnuBeenden = new ToolStripMenuItem();
        mnuStufe = new ToolStripMenuItem();
        mnuNeu = new ToolStripMenuItem();
        mnuBearbeiten = new ToolStripMenuItem();
        mnuLoeschen = new ToolStripMenuItem();
        kopf = new TableLayoutPanel();
        txtSuche = new TextBox();
        cmbFilter = new ComboBox();
        btnNeu = new Button();
        btnBearbeiten = new Button();
        btnKarte = new Button();
        mnuKarte = new ToolStripMenuItem();
        mnuEtiketten = new ToolStripMenuItem();
        lblAuskunft = new Label();
        teiler = new SplitContainer();
        gitter = new DataGridView();
        spalteNr = new DataGridViewTextBoxColumn();
        spalteMineral = new DataGridViewTextBoxColumn();
        spalteBegleiter = new DataGridViewTextBoxColumn();
        spalteFundort = new DataGridViewTextBoxColumn();
        spalteAnzahl = new DataGridViewTextBoxColumn();
        spalteAbzugeben = new DataGridViewTextBoxColumn();
        spalteFotos = new DataGridViewTextBoxColumn();
        vorschau = new TableLayoutPanel();
        bildFoto = new PictureBox();
        lblFoto = new Label();
        btnFotoWeiter = new Button();
        txtDetails = new TextBox();
        kristallleiste = new FlowLayoutPanel();
        hinweise = new ToolTip(components);
        fusszeile = new StatusStrip();
        lblStand = new ToolStripStatusLabel();
        menue.SuspendLayout();
        kopf.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)teiler).BeginInit();
        teiler.Panel1.SuspendLayout();
        teiler.Panel2.SuspendLayout();
        teiler.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gitter).BeginInit();
        vorschau.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)bildFoto).BeginInit();
        fusszeile.SuspendLayout();
        SuspendLayout();
        //
        // menue
        //
        menue.Items.AddRange(new ToolStripItem[] { mnuSammlung, mnuStufe });
        menue.Name = "menue";
        //
        // mnuSammlung
        //
        mnuSammlung.Text = "&Sammlung";
        mnuSammlung.Name = "mnuSammlung";
        mnuSammlung.DropDownItems.AddRange(new ToolStripItem[] { mnuKarte, mnuEtiketten, mnuOrdner, mnuExplorer, mnuUebernehmen, mnuTrenner, mnuBeenden });
        //
        // mnuKarte
        //
        mnuKarte.Text = "&Karte zeigen";
        mnuKarte.ShortcutKeys = Keys.Control | Keys.K;
        mnuKarte.Name = "mnuKarte";
        mnuKarte.Click += Karte_Click;
        //
        // mnuEtiketten
        //
        mnuEtiketten.Text = "E&tiketten drucken …";
        mnuEtiketten.ShortcutKeys = Keys.Control | Keys.P;
        mnuEtiketten.Name = "mnuEtiketten";
        mnuEtiketten.Click += Etiketten_Click;
        //
        // mnuOrdner
        //
        mnuOrdner.Text = "&Ordner öffnen …";
        mnuOrdner.ShortcutKeys = Keys.Control | Keys.O;
        mnuOrdner.Name = "mnuOrdner";
        mnuOrdner.Click += Ordner_Click;
        //
        // mnuExplorer
        //
        mnuExplorer.Text = "Ordner im &Explorer zeigen";
        mnuExplorer.Name = "mnuExplorer";
        mnuExplorer.Click += Explorer_Click;
        //
        // mnuUebernehmen
        //
        mnuUebernehmen.Text = "Stufen aus anderer Datei ü&bernehmen …";
        mnuUebernehmen.Name = "mnuUebernehmen";
        mnuUebernehmen.Click += Uebernehmen_Click;
        //
        // mnuTrenner
        //
        mnuTrenner.Name = "mnuTrenner";
        //
        // mnuBeenden
        //
        mnuBeenden.Text = "B&eenden";
        mnuBeenden.Name = "mnuBeenden";
        mnuBeenden.Click += Beenden_Click;
        //
        // mnuStufe
        //
        mnuStufe.Text = "S&tufe";
        mnuStufe.Name = "mnuStufe";
        mnuStufe.DropDownItems.AddRange(new ToolStripItem[] { mnuNeu, mnuBearbeiten, mnuLoeschen });
        //
        // mnuNeu
        //
        mnuNeu.Text = "&Neue Stufe";
        mnuNeu.ShortcutKeys = Keys.Control | Keys.N;
        mnuNeu.Name = "mnuNeu";
        mnuNeu.Click += Neu_Click;
        //
        // mnuBearbeiten
        //
        mnuBearbeiten.Text = "&Bearbeiten";
        mnuBearbeiten.ShortcutKeys = Keys.F2;
        mnuBearbeiten.Name = "mnuBearbeiten";
        mnuBearbeiten.Click += Bearbeiten_Click;
        //
        // mnuLoeschen
        //
        mnuLoeschen.Text = "&Löschen …";
        mnuLoeschen.Name = "mnuLoeschen";
        mnuLoeschen.Click += Loeschen_Click;
        //
        // kopf
        //
        kopf.AutoSize = true;
        kopf.ColumnCount = 5;
        kopf.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        kopf.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        kopf.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        kopf.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        kopf.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        kopf.Controls.Add(txtSuche, 0, 0);
        kopf.Controls.Add(cmbFilter, 1, 0);
        kopf.Controls.Add(btnKarte, 2, 0);
        kopf.Controls.Add(btnBearbeiten, 3, 0);
        kopf.Controls.Add(btnNeu, 4, 0);
        kopf.Controls.Add(lblAuskunft, 0, 1);
        kopf.Dock = DockStyle.Top;
        kopf.Name = "kopf";
        kopf.Padding = new Padding(8);
        kopf.RowCount = 2;
        kopf.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        kopf.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        kopf.SetColumnSpan(lblAuskunft, 5);
        //
        // txtSuche
        //
        txtSuche.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtSuche.Font = new Font("Segoe UI", 12F);
        txtSuche.PlaceholderText = "Mineral, Fundort, Nummer, Tauschpartner …";
        txtSuche.TabIndex = 0;
        txtSuche.Name = "txtSuche";
        txtSuche.TextChanged += Suche_Changed;
        //
        // cmbFilter
        //
        cmbFilter.Anchor = AnchorStyles.Left;
        cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFilter.Size = new Size(130, 25);
        cmbFilter.TabIndex = 1;
        cmbFilter.Name = "cmbFilter";
        cmbFilter.SelectedIndexChanged += Suche_Changed;
        //
        // btnKarte
        //
        btnKarte.Anchor = AnchorStyles.Left;
        btnKarte.AutoSize = true;
        btnKarte.Padding = new Padding(6, 2, 6, 2);
        btnKarte.TabIndex = 2;
        btnKarte.Text = "Karte";
        btnKarte.UseVisualStyleBackColor = true;
        btnKarte.Name = "btnKarte";
        btnKarte.Click += Karte_Click;
        //
        // btnBearbeiten
        //
        btnBearbeiten.Anchor = AnchorStyles.Left;
        btnBearbeiten.AutoSize = true;
        btnBearbeiten.Padding = new Padding(6, 2, 6, 2);
        btnBearbeiten.TabIndex = 2;
        btnBearbeiten.Text = "Bearbeiten";
        btnBearbeiten.UseVisualStyleBackColor = true;
        btnBearbeiten.Name = "btnBearbeiten";
        btnBearbeiten.Click += Bearbeiten_Click;
        //
        // btnNeu
        //
        btnNeu.Anchor = AnchorStyles.Left;
        btnNeu.AutoSize = true;
        btnNeu.Padding = new Padding(6, 2, 6, 2);
        btnNeu.TabIndex = 3;
        btnNeu.Text = "Neue Stufe";
        btnNeu.UseVisualStyleBackColor = true;
        btnNeu.Name = "btnNeu";
        btnNeu.Click += Neu_Click;
        //
        // lblAuskunft
        //
        lblAuskunft.AutoSize = true;
        lblAuskunft.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblAuskunft.Margin = new Padding(3, 6, 3, 0);
        lblAuskunft.Visible = false;
        lblAuskunft.Name = "lblAuskunft";
        //
        // teiler
        //
        teiler.Dock = DockStyle.Fill;
        teiler.FixedPanel = FixedPanel.Panel2;
        teiler.Name = "teiler";
        teiler.Panel1.Controls.Add(gitter);
        teiler.Panel2.Controls.Add(vorschau);
        teiler.Size = new Size(1184, 600);
        teiler.SplitterDistance = 840;
        teiler.TabIndex = 4;
        //
        // gitter
        //
        gitter.AllowUserToAddRows = false;
        gitter.AllowUserToDeleteRows = false;
        gitter.AllowUserToResizeRows = false;
        gitter.BackgroundColor = SystemColors.Window;
        gitter.BorderStyle = BorderStyle.None;
        gitter.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        gitter.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gitter.Dock = DockStyle.Fill;
        gitter.GridColor = SystemColors.ControlLight;
        gitter.MultiSelect = false;
        gitter.ReadOnly = true;
        gitter.RowHeadersVisible = false;
        gitter.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gitter.StandardTab = true;
        gitter.TabIndex = 0;
        gitter.VirtualMode = true;
        gitter.Name = "gitter";
        gitter.RowTemplate.Height = 28;
        gitter.Columns.AddRange(new DataGridViewColumn[] { spalteNr, spalteMineral, spalteBegleiter, spalteFundort, spalteAnzahl, spalteAbzugeben, spalteFotos });
        gitter.CellValueNeeded += Gitter_CellValueNeeded;
        gitter.CellFormatting += Gitter_CellFormatting;
        gitter.CellDoubleClick += Gitter_CellDoubleClick;
        gitter.CurrentCellChanged += Gitter_CurrentCellChanged;
        gitter.KeyDown += Gitter_KeyDown;
        //
        // spalteNr
        //
        spalteNr.HeaderText = "Nummer";
        spalteNr.ReadOnly = true;
        spalteNr.SortMode = DataGridViewColumnSortMode.NotSortable;
        spalteNr.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
        spalteNr.Width = 100;
        spalteNr.Name = "spalteNr";
        //
        // spalteMineral
        //
        spalteMineral.HeaderText = "Mineral";
        spalteMineral.ReadOnly = true;
        spalteMineral.SortMode = DataGridViewColumnSortMode.NotSortable;
        spalteMineral.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        spalteMineral.FillWeight = 25F;
        spalteMineral.Name = "spalteMineral";
        //
        // spalteBegleiter
        //
        spalteBegleiter.HeaderText = "Begleiter";
        spalteBegleiter.ReadOnly = true;
        spalteBegleiter.SortMode = DataGridViewColumnSortMode.NotSortable;
        spalteBegleiter.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        spalteBegleiter.FillWeight = 25F;
        spalteBegleiter.Name = "spalteBegleiter";
        //
        // spalteFundort
        //
        spalteFundort.HeaderText = "Fundort";
        spalteFundort.ReadOnly = true;
        spalteFundort.SortMode = DataGridViewColumnSortMode.NotSortable;
        spalteFundort.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        spalteFundort.FillWeight = 50F;
        spalteFundort.Name = "spalteFundort";
        //
        // spalteAnzahl
        //
        spalteAnzahl.HeaderText = "Stück";
        spalteAnzahl.ReadOnly = true;
        spalteAnzahl.SortMode = DataGridViewColumnSortMode.NotSortable;
        spalteAnzahl.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
        spalteAnzahl.Width = 55;
        spalteAnzahl.Name = "spalteAnzahl";
        //
        // spalteAbzugeben
        //
        spalteAbzugeben.HeaderText = "Abzugeben";
        spalteAbzugeben.ReadOnly = true;
        spalteAbzugeben.SortMode = DataGridViewColumnSortMode.NotSortable;
        spalteAbzugeben.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
        spalteAbzugeben.Width = 85;
        spalteAbzugeben.Name = "spalteAbzugeben";
        //
        // spalteFotos
        //
        spalteFotos.HeaderText = "Fotos";
        spalteFotos.ReadOnly = true;
        spalteFotos.SortMode = DataGridViewColumnSortMode.NotSortable;
        spalteFotos.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
        spalteFotos.Width = 55;
        spalteFotos.Name = "spalteFotos";
        //
        // vorschau
        //
        vorschau.BackColor = SystemColors.Window;
        vorschau.ColumnCount = 2;
        vorschau.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        vorschau.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        vorschau.Controls.Add(bildFoto, 0, 0);
        vorschau.Controls.Add(lblFoto, 0, 1);
        vorschau.Controls.Add(btnFotoWeiter, 1, 1);
        vorschau.Controls.Add(kristallleiste, 0, 2);
        vorschau.Controls.Add(txtDetails, 0, 3);
        vorschau.Dock = DockStyle.Fill;
        vorschau.Name = "vorschau";
        vorschau.Padding = new Padding(6);
        vorschau.RowCount = 4;
        vorschau.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        vorschau.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        vorschau.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        vorschau.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        vorschau.SetColumnSpan(bildFoto, 2);
        vorschau.SetColumnSpan(kristallleiste, 2);
        vorschau.SetColumnSpan(txtDetails, 2);
        //
        // bildFoto
        //
        bildFoto.Dock = DockStyle.Fill;
        bildFoto.SizeMode = PictureBoxSizeMode.Zoom;
        bildFoto.TabStop = false;
        bildFoto.Name = "bildFoto";
        bildFoto.SizeChanged += Vorschau_SizeChanged;
        //
        // lblFoto
        //
        lblFoto.Anchor = AnchorStyles.Left;
        lblFoto.AutoSize = true;
        lblFoto.Name = "lblFoto";
        //
        // btnFotoWeiter
        //
        btnFotoWeiter.Anchor = AnchorStyles.Right;
        btnFotoWeiter.AutoSize = true;
        btnFotoWeiter.TabIndex = 0;
        btnFotoWeiter.Text = "Nächstes Foto";
        btnFotoWeiter.UseVisualStyleBackColor = true;
        btnFotoWeiter.Visible = false;
        btnFotoWeiter.Name = "btnFotoWeiter";
        btnFotoWeiter.Click += FotoWeiter_Click;
        //
        // kristallleiste
        //
        kristallleiste.AutoSize = true;
        kristallleiste.Dock = DockStyle.Fill;
        kristallleiste.Margin = new Padding(0);
        kristallleiste.Name = "kristallleiste";
        kristallleiste.Visible = false;
        //
        // txtDetails
        //
        txtDetails.BackColor = SystemColors.Window;
        txtDetails.BorderStyle = BorderStyle.None;
        txtDetails.Dock = DockStyle.Fill;
        txtDetails.Multiline = true;
        txtDetails.ReadOnly = true;
        txtDetails.ScrollBars = ScrollBars.Vertical;
        txtDetails.TabIndex = 1;
        txtDetails.Name = "txtDetails";
        //
        // fusszeile
        //
        fusszeile.Items.AddRange(new ToolStripItem[] { lblStand });
        fusszeile.Name = "fusszeile";
        lblStand.Name = "lblStand";
        //
        // HauptFenster
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1184, 720);
        Controls.Add(teiler);
        Controls.Add(kopf);
        Controls.Add(fusszeile);
        Controls.Add(menue);
        Font = new Font("Segoe UI", 10F);
        MainMenuStrip = menue;
        MinimumSize = new Size(760, 480);
        Name = "HauptFenster";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Fundortzettel";
        menue.ResumeLayout(false);
        menue.PerformLayout();
        kopf.ResumeLayout(false);
        kopf.PerformLayout();
        teiler.Panel1.ResumeLayout(false);
        teiler.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)teiler).EndInit();
        teiler.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gitter).EndInit();
        vorschau.ResumeLayout(false);
        vorschau.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)bildFoto).EndInit();
        fusszeile.ResumeLayout(false);
        fusszeile.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menue;
    private ToolStripMenuItem mnuSammlung;
    private ToolStripMenuItem mnuOrdner;
    private ToolStripMenuItem mnuExplorer;
    private ToolStripMenuItem mnuUebernehmen;
    private ToolStripSeparator mnuTrenner;
    private ToolStripMenuItem mnuBeenden;
    private ToolStripMenuItem mnuStufe;
    private ToolStripMenuItem mnuNeu;
    private ToolStripMenuItem mnuBearbeiten;
    private ToolStripMenuItem mnuLoeschen;
    private TableLayoutPanel kopf;
    private TextBox txtSuche;
    private ComboBox cmbFilter;
    private Button btnNeu;
    private Button btnBearbeiten;
    private Button btnKarte;
    private ToolStripMenuItem mnuKarte;
    private ToolStripMenuItem mnuEtiketten;
    private Label lblAuskunft;
    private SplitContainer teiler;
    private DataGridView gitter;
    private DataGridViewTextBoxColumn spalteNr;
    private DataGridViewTextBoxColumn spalteMineral;
    private DataGridViewTextBoxColumn spalteBegleiter;
    private DataGridViewTextBoxColumn spalteFundort;
    private DataGridViewTextBoxColumn spalteAnzahl;
    private DataGridViewTextBoxColumn spalteAbzugeben;
    private DataGridViewTextBoxColumn spalteFotos;
    private TableLayoutPanel vorschau;
    private PictureBox bildFoto;
    private Label lblFoto;
    private Button btnFotoWeiter;
    private TextBox txtDetails;
    private FlowLayoutPanel kristallleiste;
    private ToolTip hinweise;
    private StatusStrip fusszeile;
    private ToolStripStatusLabel lblStand;
}
