#nullable disable
namespace Fundortzettel.Fenster;

partial class TrachtFenster {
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
        bilder = new ImageList(components);
        tabelle = new TableLayoutPanel();
        listeFormen = new ListView();
        seite = new TableLayoutPanel();
        ansicht = new KristallAnsicht();
        lblForm = new Label();
        lblHinweis = new Label();
        lblAusbildung = new Label();
        listeAusbildung = new CheckedListBox();
        fuss = new FlowLayoutPanel();
        btnUebernehmen = new Button();
        btnAbbrechen = new Button();
        tabelle.SuspendLayout();
        seite.SuspendLayout();
        fuss.SuspendLayout();
        SuspendLayout();
        //
        // bilder
        //
        bilder.ColorDepth = ColorDepth.Depth32Bit;
        bilder.ImageSize = new Size(72, 72);
        //
        // tabelle
        //
        tabelle.ColumnCount = 2;
        tabelle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tabelle.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320F));
        tabelle.Controls.Add(listeFormen, 0, 0);
        tabelle.Controls.Add(seite, 1, 0);
        tabelle.Controls.Add(lblAusbildung, 0, 1);
        tabelle.Controls.Add(listeAusbildung, 0, 2);
        tabelle.Controls.Add(fuss, 0, 3);
        tabelle.SetColumnSpan(lblAusbildung, 2);
        tabelle.SetColumnSpan(listeAusbildung, 2);
        tabelle.SetColumnSpan(fuss, 2);
        tabelle.Dock = DockStyle.Fill;
        tabelle.Name = "tabelle";
        tabelle.Padding = new Padding(8);
        tabelle.RowCount = 4;
        tabelle.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tabelle.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tabelle.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
        tabelle.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        //
        // listeFormen
        //
        listeFormen.CheckBoxes = true;
        listeFormen.Dock = DockStyle.Fill;
        listeFormen.LargeImageList = bilder;
        listeFormen.TabIndex = 0;
        listeFormen.UseCompatibleStateImageBehavior = false;
        listeFormen.View = View.LargeIcon;
        listeFormen.HideSelection = false;
        listeFormen.MultiSelect = false;
        listeFormen.Name = "listeFormen";
        listeFormen.ItemSelectionChanged += Formen_ItemSelectionChanged;
        //
        // seite
        //
        seite.BackColor = SystemColors.Window;
        seite.ColumnCount = 1;
        seite.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        seite.Controls.Add(ansicht, 0, 0);
        seite.Controls.Add(lblForm, 0, 1);
        seite.Controls.Add(lblHinweis, 0, 2);
        seite.Dock = DockStyle.Fill;
        seite.Name = "seite";
        seite.RowCount = 3;
        seite.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        seite.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        seite.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        //
        // ansicht
        //
        ansicht.Dock = DockStyle.Fill;
        ansicht.Name = "ansicht";
        ansicht.TabStop = false;
        //
        // lblForm
        //
        lblForm.Anchor = AnchorStyles.None;
        lblForm.AutoSize = true;
        lblForm.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblForm.Name = "lblForm";
        lblForm.TextAlign = ContentAlignment.MiddleCenter;
        //
        // lblHinweis
        //
        lblHinweis.Anchor = AnchorStyles.None;
        lblHinweis.AutoSize = true;
        lblHinweis.ForeColor = SystemColors.GrayText;
        lblHinweis.Margin = new Padding(3, 3, 3, 8);
        lblHinweis.Name = "lblHinweis";
        lblHinweis.Text = "Mit der Maus drehen, Doppelklick: von selbst";
        //
        // lblAusbildung
        //
        lblAusbildung.AutoSize = true;
        lblAusbildung.Margin = new Padding(3, 8, 3, 3);
        lblAusbildung.Text = "Ausbildung";
        lblAusbildung.Name = "lblAusbildung";
        //
        // listeAusbildung
        //
        listeAusbildung.CheckOnClick = true;
        listeAusbildung.ColumnWidth = 150;
        listeAusbildung.Dock = DockStyle.Fill;
        listeAusbildung.MultiColumn = true;
        listeAusbildung.TabIndex = 1;
        listeAusbildung.Name = "listeAusbildung";
        //
        // fuss
        //
        fuss.AutoSize = true;
        fuss.Controls.Add(btnUebernehmen);
        fuss.Controls.Add(btnAbbrechen);
        fuss.Dock = DockStyle.Fill;
        fuss.Name = "fuss";
        //
        // btnUebernehmen
        //
        btnUebernehmen.AutoSize = true;
        btnUebernehmen.DialogResult = DialogResult.OK;
        btnUebernehmen.TabIndex = 0;
        btnUebernehmen.Text = "Übernehmen";
        btnUebernehmen.UseVisualStyleBackColor = true;
        btnUebernehmen.Name = "btnUebernehmen";
        //
        // btnAbbrechen
        //
        btnAbbrechen.AutoSize = true;
        btnAbbrechen.DialogResult = DialogResult.Cancel;
        btnAbbrechen.TabIndex = 1;
        btnAbbrechen.Text = "Abbrechen";
        btnAbbrechen.UseVisualStyleBackColor = true;
        btnAbbrechen.Name = "btnAbbrechen";
        //
        // TrachtFenster
        //
        AcceptButton = btnUebernehmen;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnAbbrechen;
        ClientSize = new Size(1000, 680);
        Controls.Add(tabelle);
        Font = new Font("Segoe UI", 10F);
        MinimizeBox = false;
        Name = "TrachtFenster";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Tracht und Ausbildung";
        seite.ResumeLayout(false);
        seite.PerformLayout();
        tabelle.ResumeLayout(false);
        tabelle.PerformLayout();
        fuss.ResumeLayout(false);
        fuss.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private ImageList bilder;
    private TableLayoutPanel tabelle;
    private ListView listeFormen;
    private TableLayoutPanel seite;
    private KristallAnsicht ansicht;
    private Label lblForm;
    private Label lblHinweis;
    private Label lblAusbildung;
    private CheckedListBox listeAusbildung;
    private FlowLayoutPanel fuss;
    private Button btnUebernehmen;
    private Button btnAbbrechen;
}
