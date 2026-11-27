#nullable enable

namespace YMH219.NotepadApp.Forms;

partial class AnaForm
{
    private System.ComponentModel.IContainer? components = null;

    private MenuStrip menuStripAna = null!;
    private ToolStripMenuItem menuDosya = null!;
    private ToolStripMenuItem menuYeniNot = null!;
    private ToolStripMenuItem menuKaydet = null!;
    private ToolStripMenuItem menuDisaAktarTxt = null!;
    private ToolStripMenuItem menuIceAktarTxt = null!;
    private ToolStripMenuItem menuOtomatikKaydet = null!;
    private ToolStripMenuItem menuCikis = null!;
    private ToolStripMenuItem menuDuzen = null!;
    private ToolStripMenuItem menuNotSil = null!;
    private ToolStripMenuItem menuKalin = null!;
    private ToolStripMenuItem menuItalik = null!;
    private ToolStripMenuItem menuAltiCizili = null!;
    private ToolStripMenuItem menuYaziTipi = null!;
    private ToolStripMenuItem menuMetinRengi = null!;
    private ToolStripMenuItem menuGorunum = null!;
    private ToolStripMenuItem menuAramayaOdaklan = null!;
    private ToolStripMenuItem menuFiltreTemizle = null!;
    private ToolStripMenuItem menuYardim = null!;
    private ToolStripMenuItem menuVeriKonumu = null!;
    private ToolStripMenuItem menuHakkinda = null!;

    private ToolStrip toolStripAna = null!;
    private ToolStripButton tsbYeniNot = null!;
    private ToolStripButton tsbKaydet = null!;
    private ToolStripButton tsbSil = null!;
    private ToolStripButton tsbDisaAktarTxt = null!;
    private ToolStripButton tsbIceAktarTxt = null!;
    private ToolStripButton tsbKalin = null!;
    private ToolStripButton tsbItalik = null!;
    private ToolStripButton tsbAltiCizili = null!;
    private ToolStripButton tsbYaziTipi = null!;
    private ToolStripButton tsbMetinRengi = null!;
    private ToolStripButton tsbOtomatikKaydet = null!;

    private SplitContainer splitContainerAna = null!;
    private TableLayoutPanel tlpSolPanel = null!;
    private Label lblArama = null!;
    private TextBox txtArama = null!;
    private Label lblKategoriFiltre = null!;
    private ComboBox cmbKategoriFiltre = null!;
    private Label lblNotSayisi = null!;
    private ListBox lstNotlar = null!;

    private TableLayoutPanel tlpSagPanel = null!;
    private TableLayoutPanel tlpUstBilgi = null!;
    private Label lblBaslik = null!;
    private TextBox txtBaslik = null!;
    private Label lblKategori = null!;
    private ComboBox cmbKategori = null!;
    private Label lblTarihBilgisi = null!;
    private RichTextBox rtbIcerik = null!;
    private FlowLayoutPanel flpAltButonlar = null!;
    private Button btnYeniNot = null!;
    private Button btnKaydet = null!;
    private Button btnSil = null!;
    private Button btnDisaAktarTxt = null!;

    private StatusStrip statusStripAna = null!;
    private ToolStripStatusLabel lblDurum = null!;
    private ToolStripStatusLabel lblKarakterSayisi = null!;
    private ToolStripStatusLabel lblKayitModu = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        menuStripAna = new MenuStrip();
        menuDosya = new ToolStripMenuItem();
        menuYeniNot = new ToolStripMenuItem();
        menuKaydet = new ToolStripMenuItem();
        menuDisaAktarTxt = new ToolStripMenuItem();
        menuIceAktarTxt = new ToolStripMenuItem();
        menuOtomatikKaydet = new ToolStripMenuItem();
        menuCikis = new ToolStripMenuItem();

        menuDuzen = new ToolStripMenuItem();
        menuNotSil = new ToolStripMenuItem();
        menuKalin = new ToolStripMenuItem();
        menuItalik = new ToolStripMenuItem();
        menuAltiCizili = new ToolStripMenuItem();
        menuYaziTipi = new ToolStripMenuItem();
        menuMetinRengi = new ToolStripMenuItem();

        menuGorunum = new ToolStripMenuItem();
        menuAramayaOdaklan = new ToolStripMenuItem();
        menuFiltreTemizle = new ToolStripMenuItem();

        menuYardim = new ToolStripMenuItem();
        menuVeriKonumu = new ToolStripMenuItem();
        menuHakkinda = new ToolStripMenuItem();

        toolStripAna = new ToolStrip();
        tsbYeniNot = new ToolStripButton();
        tsbKaydet = new ToolStripButton();
        tsbSil = new ToolStripButton();
        tsbDisaAktarTxt = new ToolStripButton();
        tsbIceAktarTxt = new ToolStripButton();
        tsbKalin = new ToolStripButton();
        tsbItalik = new ToolStripButton();
        tsbAltiCizili = new ToolStripButton();
        tsbYaziTipi = new ToolStripButton();
        tsbMetinRengi = new ToolStripButton();
        tsbOtomatikKaydet = new ToolStripButton();

        splitContainerAna = new SplitContainer();
        tlpSolPanel = new TableLayoutPanel();
        lblArama = new Label();
        txtArama = new TextBox();
        lblKategoriFiltre = new Label();
        cmbKategoriFiltre = new ComboBox();
        lblNotSayisi = new Label();
        lstNotlar = new ListBox();

        tlpSagPanel = new TableLayoutPanel();
        tlpUstBilgi = new TableLayoutPanel();
        lblBaslik = new Label();
        txtBaslik = new TextBox();
        lblKategori = new Label();
        cmbKategori = new ComboBox();
        lblTarihBilgisi = new Label();
        rtbIcerik = new RichTextBox();
        flpAltButonlar = new FlowLayoutPanel();
        btnYeniNot = new Button();
        btnKaydet = new Button();
        btnSil = new Button();
        btnDisaAktarTxt = new Button();

        statusStripAna = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        lblKarakterSayisi = new ToolStripStatusLabel();
        lblKayitModu = new ToolStripStatusLabel();

        SuspendLayout();
        menuStripAna.SuspendLayout();
        toolStripAna.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitContainerAna).BeginInit();
        splitContainerAna.Panel1.SuspendLayout();
        splitContainerAna.Panel2.SuspendLayout();
        splitContainerAna.SuspendLayout();
        tlpSolPanel.SuspendLayout();
        tlpSagPanel.SuspendLayout();
        tlpUstBilgi.SuspendLayout();
        flpAltButonlar.SuspendLayout();
        statusStripAna.SuspendLayout();

        // 
        // MenuStrip
        // 
        menuStripAna.BackColor = Color.FromArgb(248, 250, 252);
        menuStripAna.Items.AddRange([menuDosya, menuDuzen, menuGorunum, menuYardim]);
        menuStripAna.Location = new Point(0, 0);
        menuStripAna.Name = "menuStripAna";
        menuStripAna.Size = new Size(1060, 28);

        menuDosya.Text = "&Dosya";
        menuDosya.DropDownItems.AddRange([
            menuYeniNot,
            menuKaydet,
            new ToolStripSeparator(),
            menuDisaAktarTxt,
            menuIceAktarTxt,
            new ToolStripSeparator(),
            menuOtomatikKaydet,
            new ToolStripSeparator(),
            menuCikis
        ]);

        menuYeniNot.Text = "&Yeni Not";
        menuYeniNot.ShortcutKeys = Keys.Control | Keys.N;

        menuKaydet.Text = "&Kaydet";
        menuKaydet.ShortcutKeys = Keys.Control | Keys.S;

        menuDisaAktarTxt.Text = ".TXT Olarak &Dışa Aktar...";
        menuDisaAktarTxt.ShortcutKeys = Keys.Control | Keys.E;

        menuIceAktarTxt.Text = ".TXT Dosyasından &İçe Aktar...";
        menuIceAktarTxt.ShortcutKeys = Keys.Control | Keys.O;

        menuOtomatikKaydet.Text = "İşlem Sonrası &Otomatik Kaydet";
        menuOtomatikKaydet.CheckOnClick = true;
        menuOtomatikKaydet.Checked = true;

        menuCikis.Text = "&Çıkış";
        menuCikis.ShortcutKeys = Keys.Alt | Keys.F4;

        menuDuzen.Text = "Dü&zen";
        menuDuzen.DropDownItems.AddRange([
            menuNotSil,
            new ToolStripSeparator(),
            menuKalin,
            menuItalik,
            menuAltiCizili,
            new ToolStripSeparator(),
            menuYaziTipi,
            menuMetinRengi
        ]);

        menuNotSil.Text = "Seçili Notu &Sil";
        menuNotSil.ShortcutKeys = Keys.Delete;

        menuKalin.Text = "&Kalın";
        menuKalin.ShortcutKeys = Keys.Control | Keys.B;

        menuItalik.Text = "&İtalik";
        menuItalik.ShortcutKeys = Keys.Control | Keys.I;

        menuAltiCizili.Text = "&Altı Çizili";
        menuAltiCizili.ShortcutKeys = Keys.Control | Keys.U;

        menuYaziTipi.Text = "&Yazı Tipi...";
        menuMetinRengi.Text = "Metin &Rengi...";

        menuGorunum.Text = "&Görünüm";
        menuGorunum.DropDownItems.AddRange([menuAramayaOdaklan, menuFiltreTemizle]);

        menuAramayaOdaklan.Text = "&Notlarda Ara";
        menuAramayaOdaklan.ShortcutKeys = Keys.Control | Keys.F;

        menuFiltreTemizle.Text = "&Filtreleri Temizle";

        menuYardim.Text = "&Yardım";
        menuYardim.DropDownItems.AddRange([menuVeriKonumu, menuHakkinda]);

        menuVeriKonumu.Text = "&Veri Dosyası Konumunu Göster";
        menuHakkinda.Text = "&Hakkında";

        // 
        // ToolStrip
        // 
        toolStripAna.BackColor = Color.FromArgb(241, 245, 249);
        toolStripAna.GripStyle = ToolStripGripStyle.Hidden;
        toolStripAna.Padding = new Padding(6, 3, 6, 3);
        toolStripAna.Items.AddRange([
            tsbYeniNot,
            tsbKaydet,
            tsbSil,
            new ToolStripSeparator(),
            tsbDisaAktarTxt,
            tsbIceAktarTxt,
            new ToolStripSeparator(),
            tsbKalin,
            tsbItalik,
            tsbAltiCizili,
            tsbYaziTipi,
            tsbMetinRengi,
            new ToolStripSeparator(),
            tsbOtomatikKaydet
        ]);

        tsbYeniNot.Text = "Yeni Not";
        tsbYeniNot.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tsbYeniNot.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

        tsbKaydet.Text = "Kaydet";
        tsbKaydet.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tsbKaydet.ForeColor = Color.FromArgb(29, 78, 216);
        tsbKaydet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

        tsbSil.Text = "Sil";
        tsbSil.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tsbSil.ForeColor = Color.FromArgb(185, 28, 28);

        tsbDisaAktarTxt.Text = ".TXT Dışa Aktar";
        tsbDisaAktarTxt.DisplayStyle = ToolStripItemDisplayStyle.Text;

        tsbIceAktarTxt.Text = ".TXT İçe Aktar";
        tsbIceAktarTxt.DisplayStyle = ToolStripItemDisplayStyle.Text;

        tsbKalin.Text = "K";
        tsbKalin.ToolTipText = "Kalın (Ctrl+B)";
        tsbKalin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        tsbKalin.DisplayStyle = ToolStripItemDisplayStyle.Text;

        tsbItalik.Text = "İ";
        tsbItalik.ToolTipText = "İtalik (Ctrl+I)";
        tsbItalik.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
        tsbItalik.DisplayStyle = ToolStripItemDisplayStyle.Text;

        tsbAltiCizili.Text = "A";
        tsbAltiCizili.ToolTipText = "Altı Çizili (Ctrl+U)";
        tsbAltiCizili.Font = new Font("Segoe UI", 9.5F, FontStyle.Underline);
        tsbAltiCizili.DisplayStyle = ToolStripItemDisplayStyle.Text;

        tsbYaziTipi.Text = "Yazı Tipi";
        tsbYaziTipi.DisplayStyle = ToolStripItemDisplayStyle.Text;

        tsbMetinRengi.Text = "Renk";
        tsbMetinRengi.DisplayStyle = ToolStripItemDisplayStyle.Text;

        tsbOtomatikKaydet.Text = "Otomatik Kayıt: Açık";
        tsbOtomatikKaydet.CheckOnClick = true;
        tsbOtomatikKaydet.Checked = true;
        tsbOtomatikKaydet.DisplayStyle = ToolStripItemDisplayStyle.Text;

        // 
        // SplitContainer
        // 
        splitContainerAna.Dock = DockStyle.Fill;
        splitContainerAna.Size = new Size(1120, 580);
        splitContainerAna.FixedPanel = FixedPanel.Panel1;
        splitContainerAna.Panel1MinSize = 280;
        splitContainerAna.Panel2MinSize = 440;
        splitContainerAna.SplitterDistance = 350;
        splitContainerAna.SplitterWidth = 5;
        splitContainerAna.BackColor = Color.FromArgb(226, 232, 240);

        // Sol Panel (Not Listesi ve Arama/Filtreleme)
        splitContainerAna.Panel1.BackColor = Color.FromArgb(248, 250, 252);
        splitContainerAna.Panel1.Padding = new Padding(12);
        splitContainerAna.Panel1.Controls.Add(tlpSolPanel);

        tlpSolPanel.Dock = DockStyle.Fill;
        tlpSolPanel.ColumnCount = 1;
        tlpSolPanel.RowCount = 6;
        tlpSolPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSolPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSolPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSolPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSolPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSolPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        lblArama.Text = "Notlarda Ara:";
        lblArama.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblArama.ForeColor = Color.FromArgb(51, 65, 85);
        lblArama.AutoSize = true;
        lblArama.Margin = new Padding(0, 0, 0, 4);

        txtArama.Dock = DockStyle.Top;
        txtArama.Font = new Font("Segoe UI", 9.5F);
        txtArama.PlaceholderText = "Başlık veya içerikte ara...";
        txtArama.Margin = new Padding(0, 0, 0, 10);

        lblKategoriFiltre.Text = "Kategoriye Göre Filtrele:";
        lblKategoriFiltre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblKategoriFiltre.ForeColor = Color.FromArgb(51, 65, 85);
        lblKategoriFiltre.AutoSize = true;
        lblKategoriFiltre.Margin = new Padding(0, 0, 0, 4);

        cmbKategoriFiltre.Dock = DockStyle.Top;
        cmbKategoriFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKategoriFiltre.Font = new Font("Segoe UI", 9.5F);
        cmbKategoriFiltre.Margin = new Padding(0, 0, 0, 12);

        lblNotSayisi.Text = "Kayıtlı Notlar (0)";
        lblNotSayisi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblNotSayisi.ForeColor = Color.FromArgb(30, 41, 59);
        lblNotSayisi.AutoSize = true;
        lblNotSayisi.Margin = new Padding(0, 0, 0, 6);

        lstNotlar.Dock = DockStyle.Fill;
        lstNotlar.Font = new Font("Segoe UI", 9.5F);
        lstNotlar.BorderStyle = BorderStyle.FixedSingle;
        lstNotlar.IntegralHeight = false;
        lstNotlar.HorizontalScrollbar = true;
        lstNotlar.BackColor = Color.White;

        tlpSolPanel.Controls.Add(lblArama, 0, 0);
        tlpSolPanel.Controls.Add(txtArama, 0, 1);
        tlpSolPanel.Controls.Add(lblKategoriFiltre, 0, 2);
        tlpSolPanel.Controls.Add(cmbKategoriFiltre, 0, 3);
        tlpSolPanel.Controls.Add(lblNotSayisi, 0, 4);
        tlpSolPanel.Controls.Add(lstNotlar, 0, 5);

        // Sağ Panel (Not Editörü)
        splitContainerAna.Panel2.BackColor = Color.White;
        splitContainerAna.Panel2.Padding = new Padding(16);
        splitContainerAna.Panel2.Controls.Add(tlpSagPanel);

        tlpSagPanel.Dock = DockStyle.Fill;
        tlpSagPanel.ColumnCount = 1;
        tlpSagPanel.RowCount = 3;
        tlpSagPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSagPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpSagPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        tlpUstBilgi.Dock = DockStyle.Top;
        tlpUstBilgi.AutoSize = true;
        tlpUstBilgi.ColumnCount = 4;
        tlpUstBilgi.RowCount = 2;
        tlpUstBilgi.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpUstBilgi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
        tlpUstBilgi.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpUstBilgi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        tlpUstBilgi.Margin = new Padding(0, 0, 0, 10);

        lblBaslik.Text = "Başlık:";
        lblBaslik.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblBaslik.ForeColor = Color.FromArgb(30, 41, 59);
        lblBaslik.Anchor = AnchorStyles.Left;
        lblBaslik.AutoSize = true;
        lblBaslik.Margin = new Padding(0, 4, 8, 6);

        txtBaslik.Dock = DockStyle.Fill;
        txtBaslik.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        txtBaslik.PlaceholderText = "Not başlığını yazın...";
        txtBaslik.Margin = new Padding(0, 0, 16, 6);

        lblKategori.Text = "Kategori:";
        lblKategori.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblKategori.ForeColor = Color.FromArgb(30, 41, 59);
        lblKategori.Anchor = AnchorStyles.Left;
        lblKategori.AutoSize = true;
        lblKategori.Margin = new Padding(0, 4, 8, 6);

        cmbKategori.Dock = DockStyle.Fill;
        cmbKategori.Font = new Font("Segoe UI", 10F);
        cmbKategori.DropDownStyle = ComboBoxStyle.DropDown;
        cmbKategori.Margin = new Padding(0, 0, 0, 6);

        lblTarihBilgisi.Text = "Yeni not — henüz kaydedilmedi";
        lblTarihBilgisi.Font = new Font("Segoe UI", 8.5F);
        lblTarihBilgisi.ForeColor = Color.FromArgb(100, 116, 139);
        lblTarihBilgisi.AutoSize = true;
        lblTarihBilgisi.Margin = new Padding(0, 2, 0, 4);

        tlpUstBilgi.Controls.Add(lblBaslik, 0, 0);
        tlpUstBilgi.Controls.Add(txtBaslik, 1, 0);
        tlpUstBilgi.Controls.Add(lblKategori, 2, 0);
        tlpUstBilgi.Controls.Add(cmbKategori, 3, 0);
        tlpUstBilgi.Controls.Add(lblTarihBilgisi, 0, 1);
        tlpUstBilgi.SetColumnSpan(lblTarihBilgisi, 4);

        rtbIcerik.Dock = DockStyle.Fill;
        rtbIcerik.Font = new Font("Segoe UI", 10.5F);
        rtbIcerik.BorderStyle = BorderStyle.FixedSingle;
        rtbIcerik.AcceptsTab = true;
        rtbIcerik.WordWrap = true;
        rtbIcerik.BackColor = Color.FromArgb(253, 253, 253);

        flpAltButonlar.Dock = DockStyle.Bottom;
        flpAltButonlar.AutoSize = true;
        flpAltButonlar.FlowDirection = FlowDirection.RightToLeft;
        flpAltButonlar.Padding = new Padding(0, 10, 0, 0);

        btnKaydet.Text = "Kaydet / Güncelle";
        btnKaydet.BackColor = Color.FromArgb(37, 99, 235);
        btnKaydet.ForeColor = Color.White;
        btnKaydet.FlatStyle = FlatStyle.Flat;
        btnKaydet.FlatAppearance.BorderSize = 0;
        btnKaydet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnKaydet.Size = new Size(185, 36);
        btnKaydet.Margin = new Padding(8, 0, 0, 0);
        btnKaydet.Cursor = Cursors.Hand;

        btnYeniNot.Text = "Yeni Not";
        btnYeniNot.BackColor = Color.FromArgb(226, 232, 240);
        btnYeniNot.ForeColor = Color.FromArgb(30, 41, 59);
        btnYeniNot.FlatStyle = FlatStyle.Flat;
        btnYeniNot.FlatAppearance.BorderSize = 0;
        btnYeniNot.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnYeniNot.Size = new Size(110, 36);
        btnYeniNot.Margin = new Padding(8, 0, 0, 0);
        btnYeniNot.Cursor = Cursors.Hand;

        btnSil.Text = "Seçili Notu Sil";
        btnSil.BackColor = Color.FromArgb(254, 226, 226);
        btnSil.ForeColor = Color.FromArgb(185, 28, 28);
        btnSil.FlatStyle = FlatStyle.Flat;
        btnSil.FlatAppearance.BorderSize = 0;
        btnSil.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSil.Size = new Size(130, 36);
        btnSil.Margin = new Padding(8, 0, 0, 0);
        btnSil.Cursor = Cursors.Hand;

        btnDisaAktarTxt.Text = ".TXT Dışa Aktar";
        btnDisaAktarTxt.BackColor = Color.FromArgb(241, 245, 249);
        btnDisaAktarTxt.ForeColor = Color.FromArgb(30, 41, 59);
        btnDisaAktarTxt.FlatStyle = FlatStyle.Flat;
        btnDisaAktarTxt.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnDisaAktarTxt.Font = new Font("Segoe UI", 9.5F);
        btnDisaAktarTxt.Size = new Size(140, 36);
        btnDisaAktarTxt.Margin = new Padding(0);
        btnDisaAktarTxt.Cursor = Cursors.Hand;

        flpAltButonlar.Controls.Add(btnKaydet);
        flpAltButonlar.Controls.Add(btnYeniNot);
        flpAltButonlar.Controls.Add(btnSil);
        flpAltButonlar.Controls.Add(btnDisaAktarTxt);

        tlpSagPanel.Controls.Add(tlpUstBilgi, 0, 0);
        tlpSagPanel.Controls.Add(rtbIcerik, 0, 1);
        tlpSagPanel.Controls.Add(flpAltButonlar, 0, 2);

        // 
        // StatusStrip
        // 
        statusStripAna.BackColor = Color.FromArgb(248, 250, 252);
        statusStripAna.Items.AddRange([lblDurum, lblKarakterSayisi, lblKayitModu]);

        lblDurum.Spring = true;
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        lblDurum.Text = "Hazır.";

        lblKarakterSayisi.Text = "0 karakter | 0 kelime";
        lblKarakterSayisi.BorderSides = ToolStripStatusLabelBorderSides.Left;
        lblKarakterSayisi.Margin = new Padding(6, 0, 6, 0);

        lblKayitModu.Text = "Otomatik Kayıt: Açık";
        lblKayitModu.BorderSides = ToolStripStatusLabelBorderSides.Left;
        lblKayitModu.Margin = new Padding(6, 0, 0, 0);

        // 
        // AnaForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1120, 680);
        MinimumSize = new Size(860, 540);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH 219 — Not Defteri Uygulaması";
        MainMenuStrip = menuStripAna;

        Controls.Add(splitContainerAna);
        Controls.Add(toolStripAna);
        Controls.Add(menuStripAna);
        Controls.Add(statusStripAna);

        menuStripAna.ResumeLayout(false);
        menuStripAna.PerformLayout();
        toolStripAna.ResumeLayout(false);
        toolStripAna.PerformLayout();
        splitContainerAna.Panel1.ResumeLayout(false);
        splitContainerAna.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitContainerAna).EndInit();
        splitContainerAna.ResumeLayout(false);
        tlpSolPanel.ResumeLayout(false);
        tlpSolPanel.PerformLayout();
        tlpSagPanel.ResumeLayout(false);
        tlpUstBilgi.ResumeLayout(false);
        tlpUstBilgi.PerformLayout();
        flpAltButonlar.ResumeLayout(false);
        statusStripAna.ResumeLayout(false);
        statusStripAna.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
