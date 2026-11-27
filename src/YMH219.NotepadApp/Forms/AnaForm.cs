using YMH219.NotepadApp.Models;
using YMH219.NotepadApp.Services;

namespace YMH219.NotepadApp.Forms;

/// <summary>
/// Not defteri uygulamasının ana kullanıcı arayüzü penceresi.
/// CRUD işlemleri, JSON serileştirme ve hata yönetimi olaylarını koordine eder.
/// </summary>
public partial class AnaForm : Form
{
    private static readonly string[] VarsayilanKategoriler =
    [
        "Genel",
        "Ders",
        "Proje",
        "Kişisel",
        "Yapılacaklar"
    ];

    private readonly NotYoneticisi _yonetici;
    private readonly System.Windows.Forms.Timer _otomatikKayitZamanlayici;
    private Not? _seciliNot;
    private bool _formGuncelleniyor;
    private bool _degisiklikVar;

    public AnaForm() : this(new NotYoneticisi())
    {
    }

    public AnaForm(NotYoneticisi yonetici)
    {
        _yonetici = yonetici ?? throw new ArgumentNullException(nameof(yonetici));
        _otomatikKayitZamanlayici = new System.Windows.Forms.Timer { Interval = 2000 };

        InitializeComponent();
        OlaylariBagla();
    }

    private bool OtomatikKayitAktif => menuOtomatikKaydet.Checked;

    private void OlaylariBagla()
    {
        Load += AnaForm_Load;
        FormClosing += AnaForm_FormClosing;
        _otomatikKayitZamanlayici.Tick += OtomatikKayitZamanlayici_Tick;

        // Menü ve butonlar — Temel CRUD
        menuYeniNot.Click += (_, _) => YeniNotHazirla();
        tsbYeniNot.Click += (_, _) => YeniNotHazirla();
        btnYeniNot.Click += (_, _) => YeniNotHazirla();

        menuKaydet.Click += (_, _) => AktifNotuKaydet(kullaniciBildirimiGoster: true);
        tsbKaydet.Click += (_, _) => AktifNotuKaydet(kullaniciBildirimiGoster: true);
        btnKaydet.Click += (_, _) => AktifNotuKaydet(kullaniciBildirimiGoster: true);

        menuNotSil.Click += (_, _) => SeciliNotuSil();
        tsbSil.Click += (_, _) => SeciliNotuSil();
        btnSil.Click += (_, _) => SeciliNotuSil();

        menuDisaAktarTxt.Click += (_, _) => SeciliNotuTxtOlarakDisaAktar();
        tsbDisaAktarTxt.Click += (_, _) => SeciliNotuTxtOlarakDisaAktar();
        btnDisaAktarTxt.Click += (_, _) => SeciliNotuTxtOlarakDisaAktar();

        menuIceAktarTxt.Click += (_, _) => TxtDosyasindanIceAktar();
        tsbIceAktarTxt.Click += (_, _) => TxtDosyasindanIceAktar();

        // Biçimlendirme ve arama/filtreleme olayları
        menuKalin.Click += (_, _) => SeciliMetinStiliniDegistir(FontStyle.Bold);
        tsbKalin.Click += (_, _) => SeciliMetinStiliniDegistir(FontStyle.Bold);

        menuItalik.Click += (_, _) => SeciliMetinStiliniDegistir(FontStyle.Italic);
        tsbItalik.Click += (_, _) => SeciliMetinStiliniDegistir(FontStyle.Italic);

        menuAltiCizili.Click += (_, _) => SeciliMetinStiliniDegistir(FontStyle.Underline);
        tsbAltiCizili.Click += (_, _) => SeciliMetinStiliniDegistir(FontStyle.Underline);

        menuYaziTipi.Click += (_, _) => YaziTipiSec();
        tsbYaziTipi.Click += (_, _) => YaziTipiSec();

        menuMetinRengi.Click += (_, _) => MetinRengiSec();
        tsbMetinRengi.Click += (_, _) => MetinRengiSec();

        menuAramayaOdaklan.Click += (_, _) =>
        {
            txtArama.Focus();
            txtArama.SelectAll();
        };
        menuFiltreTemizle.Click += (_, _) => FiltreleriTemizle();

        txtArama.TextChanged += (_, _) => FiltreUygula();
        cmbKategoriFiltre.SelectedIndexChanged += (_, _) => FiltreUygula();
        rtbIcerik.SelectionChanged += (_, _) => BicimButonlariniGuncelle();

        menuOtomatikKaydet.CheckedChanged += (_, _) => OtomatikKayitDurumunuEsitle(menuOtomatikKaydet.Checked);
        tsbOtomatikKaydet.CheckedChanged += (_, _) => OtomatikKayitDurumunuEsitle(tsbOtomatikKaydet.Checked);

        menuCikis.Click += (_, _) => Close();
        menuVeriKonumu.Click += (_, _) =>
            MessageBox.Show(
                $"Notlarınız aşağıdaki JSON dosyasında saklanmaktadır:\n\n{_yonetici.VeriDosyaYolu}",
                "Veri Dosyası Konumu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

        menuHakkinda.Click += (_, _) =>
            MessageBox.Show(
                "YMH 219 — Nesne Tabanlı Programlama\n" +
                "Not Defteri Uygulaması (File I/O + JSON Serialization)\n\n" +
                "Özellikler: Not ekleme/düzenleme/silme, otomatik JSON kaydı,\n" +
                ".TXT dışa/içe aktarma, kategori ve arama desteği, zengin metin biçimlendirme.",
                "Uygulama Hakkında",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

        // Liste ve editör değişiklik izleme
        lstNotlar.SelectedIndexChanged += LstNotlar_SelectedIndexChanged;
        txtBaslik.TextChanged += EditorIcerigiDegisti;
        cmbKategori.TextChanged += EditorIcerigiDegisti;
        rtbIcerik.TextChanged += EditorIcerigiDegisti;
    }

    private void AnaForm_Load(object? sender, EventArgs e)
    {
        KategorileriDoldur();
        NotlariBaslangictaYukle();
        DurumCubugunuGuncelle();
    }

    private void NotlariBaslangictaYukle()
    {
        YuklemeSonucu sonuc = _yonetici.Yukle();
        ListeyiYenile();

        if (_yonetici.Notlar.Count > 0)
        {
            lstNotlar.SelectedIndex = 0;
        }
        else
        {
            YeniNotHazirla(degisiklikKontroluYapma: true);
        }

        lblDurum.Text = sonuc.Mesaj;

        if (sonuc.BozukDosyaKurtarildi)
        {
            MessageBox.Show(
                $"{sonuc.Mesaj}\n\nYedek dosya:\n{sonuc.YedekDosyaYolu ?? "Oluşturulamadı"}",
                "Bozuk Dosya Kurtarma",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        else if (!sonuc.Basarili)
        {
            MessageBox.Show(
                sonuc.Mesaj,
                "Dosya Yükleme Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void KategorileriDoldur(string? seciliFiltre = null)
    {
        var kategoriler = new HashSet<string>(VarsayilanKategoriler, StringComparer.CurrentCultureIgnoreCase);
        foreach (string kat in _yonetici.KategorileriGetir())
        {
            kategoriler.Add(kat);
        }

        string oncekiEditorKat = cmbKategori.Text;
        string oncekiFiltre = seciliFiltre ?? cmbKategoriFiltre.SelectedItem?.ToString() ?? "Tümü";

        _formGuncelleniyor = true;
        try
        {
            cmbKategori.Items.Clear();
            cmbKategori.Items.AddRange(kategoriler.OrderBy(k => k).Cast<object>().ToArray());
            cmbKategori.Text = string.IsNullOrWhiteSpace(oncekiEditorKat) ? "Genel" : oncekiEditorKat;

            cmbKategoriFiltre.Items.Clear();
            cmbKategoriFiltre.Items.Add("Tümü");
            cmbKategoriFiltre.Items.AddRange(kategoriler.OrderBy(k => k).Cast<object>().ToArray());

            int filtreIndex = cmbKategoriFiltre.FindStringExact(oncekiFiltre);
            cmbKategoriFiltre.SelectedIndex = filtreIndex >= 0 ? filtreIndex : 0;
        }
        finally
        {
            _formGuncelleniyor = false;
        }
    }

    private void ListeyiYenile(Guid? secilecekId = null)
    {
        IReadOnlyList<Not> gosterilecekNotlar = _yonetici.AraVeFiltrele(
            txtArama.Text,
            cmbKategoriFiltre.SelectedItem?.ToString());

        _formGuncelleniyor = true;
        try
        {
            lstNotlar.BeginUpdate();
            lstNotlar.Items.Clear();
            foreach (var not in gosterilecekNotlar)
            {
                lstNotlar.Items.Add(not);
            }
            lstNotlar.EndUpdate();

            lblNotSayisi.Text = $"Kayıtlı Notlar ({gosterilecekNotlar.Count})";

            if (secilecekId.HasValue)
            {
                for (int i = 0; i < lstNotlar.Items.Count; i++)
                {
                    if (lstNotlar.Items[i] is Not item && item.Id == secilecekId.Value)
                    {
                        lstNotlar.SelectedIndex = i;
                        break;
                    }
                }
            }
        }
        finally
        {
            _formGuncelleniyor = false;
        }
    }

    private void LstNotlar_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_formGuncelleniyor)
        {
            return;
        }

        if (lstNotlar.SelectedItem is not Not secilen)
        {
            return;
        }

        if (_seciliNot is not null && secilen.Id == _seciliNot.Id)
        {
            return;
        }

        if (!KaydedilmemisDegisiklikleriSor())
        {
            _formGuncelleniyor = true;
            try
            {
                lstNotlar.SelectedItem = _seciliNot;
            }
            finally
            {
                _formGuncelleniyor = false;
            }
            return;
        }

        NotuEditoreYukle(secilen);
    }

    private void NotuEditoreYukle(Not not)
    {
        _otomatikKayitZamanlayici.Stop();
        _formGuncelleniyor = true;
        try
        {
            _seciliNot = not;
            txtBaslik.Text = not.Baslik;
            cmbKategori.Text = not.Kategori;

            if (!string.IsNullOrWhiteSpace(not.ZenginMetinRtf))
            {
                try
                {
                    rtbIcerik.Rtf = not.ZenginMetinRtf;
                }
                catch (ArgumentException)
                {
                    rtbIcerik.Text = not.Icerik;
                }
            }
            else
            {
                rtbIcerik.Text = not.Icerik;
            }

            lblTarihBilgisi.Text =
                $"Oluşturma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}  |  Son Düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
            _degisiklikVar = false;
            btnKaydet.Text = "Değişiklikleri Kaydet";
            lblDurum.Text = $"'{not.Baslik}' düzenlenmek üzere açıldı.";
        }
        finally
        {
            _formGuncelleniyor = false;
        }

        DurumCubugunuGuncelle();
    }

    private void YeniNotHazirla(bool degisiklikKontroluYapma = false)
    {
        if (!degisiklikKontroluYapma && !KaydedilmemisDegisiklikleriSor())
        {
            return;
        }

        _otomatikKayitZamanlayici.Stop();
        _formGuncelleniyor = true;
        try
        {
            _seciliNot = null;
            lstNotlar.ClearSelected();
            txtBaslik.Clear();
            cmbKategori.Text = "Genel";
            rtbIcerik.Clear();
            rtbIcerik.Font = new Font("Segoe UI", 10.5F);
            rtbIcerik.ForeColor = SystemColors.WindowText;
            lblTarihBilgisi.Text = "Yeni not — henüz kaydedilmedi";
            _degisiklikVar = false;
            btnKaydet.Text = "Yeni Not Ekle";
            lblDurum.Text = "Yeni not oluşturmaya hazır.";
        }
        finally
        {
            _formGuncelleniyor = false;
        }

        DurumCubugunuGuncelle();
        txtBaslik.Focus();
    }

    private bool AktifNotuKaydet(bool kullaniciBildirimiGoster)
    {
        _otomatikKayitZamanlayici.Stop();
        string baslik = txtBaslik.Text.Trim();
        if (string.IsNullOrWhiteSpace(baslik))
        {
            if (kullaniciBildirimiGoster)
            {
                MessageBox.Show(
                    "Lütfen not için bir başlık girin.",
                    "Eksik Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtBaslik.Focus();
            }
            return false;
        }

        string kategori = string.IsNullOrWhiteSpace(cmbKategori.Text) ? "Genel" : cmbKategori.Text.Trim();
        string duzMetin = rtbIcerik.Text;
        string zenginMetinRtf = rtbIcerik.Rtf ?? string.Empty;

        if (_seciliNot is null)
        {
            _seciliNot = _yonetici.NotEkle(baslik, duzMetin, kategori, zenginMetinRtf);
            lblDurum.Text = $"Yeni not eklendi: '{_seciliNot.Baslik}'";
        }
        else
        {
            _yonetici.NotGuncelle(_seciliNot.Id, baslik, duzMetin, kategori, zenginMetinRtf);
            lblDurum.Text = $"Not güncellendi: '{_seciliNot.Baslik}'";
        }

        _degisiklikVar = false;
        btnKaydet.Text = "Değişiklikleri Kaydet";
        lblTarihBilgisi.Text =
            $"Oluşturma: {_seciliNot.OlusturmaTarihi:dd.MM.yyyy HH:mm}  |  Son Düzenleme: {_seciliNot.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";

        KategorileriDoldur();
        ListeyiYenile(_seciliNot.Id);

        if (kullaniciBildirimiGoster || OtomatikKayitAktif)
        {
            return DiskeKaydetGuvenli();
        }

        return true;
    }

    private void SeciliNotuSil()
    {
        if (_seciliNot is null)
        {
            MessageBox.Show(
                "Silmek için listeden bir not seçmelisiniz.",
                "Not Seçilmedi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        DialogResult onay = MessageBox.Show(
            $"'{_seciliNot.Baslik}' başlıklı notu kalıcı olarak silmek istiyor musunuz?",
            "Not Silme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (onay != DialogResult.Yes)
        {
            return;
        }

        string silinenBaslik = _seciliNot.Baslik;
        _yonetici.NotSil(_seciliNot.Id);
        _degisiklikVar = false;

        if (OtomatikKayitAktif)
        {
            DiskeKaydetGuvenli();
        }

        KategorileriDoldur();
        ListeyiYenile();

        if (lstNotlar.Items.Count > 0)
        {
            lstNotlar.SelectedIndex = 0;
        }
        else
        {
            YeniNotHazirla(degisiklikKontroluYapma: true);
        }

        lblDurum.Text = $"'{silinenBaslik}' silindi.";
    }

    private bool DiskeKaydetGuvenli()
    {
        try
        {
            _yonetici.Kaydet();
            lblDurum.Text = $"Tüm notlar JSON dosyasına kaydedildi ({DateTime.Now:HH:mm:ss}).";
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(
                $"Notlar diske kaydedilirken hata oluştu:\n{ex.Message}",
                "Kaydetme Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            lblDurum.Text = "Kaydetme başarısız oldu.";
            return false;
        }
    }

    private bool KaydedilmemisDegisiklikleriSor()
    {
        if (!_degisiklikVar)
        {
            return true;
        }

        if (string.IsNullOrWhiteSpace(txtBaslik.Text) && string.IsNullOrWhiteSpace(rtbIcerik.Text))
        {
            return true;
        }

        DialogResult karar = MessageBox.Show(
            "Mevcut notta kaydedilmemiş değişiklikler var. Kaydetmek ister misiniz?",
            "Kaydedilmemiş Değişiklikler",
            MessageBoxButtons.YesNoCancel,
            MessageBoxIcon.Question);

        if (karar == DialogResult.Cancel)
        {
            return false;
        }

        if (karar == DialogResult.Yes)
        {
            return AktifNotuKaydet(kullaniciBildirimiGoster: true);
        }

        return true;
    }

    private void EditorIcerigiDegisti(object? sender, EventArgs e)
    {
        if (_formGuncelleniyor)
        {
            return;
        }

        _degisiklikVar = true;
        DurumCubugunuGuncelle();

        if (OtomatikKayitAktif && _seciliNot is not null && !string.IsNullOrWhiteSpace(txtBaslik.Text))
        {
            _otomatikKayitZamanlayici.Stop();
            _otomatikKayitZamanlayici.Start();
        }
    }

    private void OtomatikKayitZamanlayici_Tick(object? sender, EventArgs e)
    {
        _otomatikKayitZamanlayici.Stop();
        if (_degisiklikVar && _seciliNot is not null && !string.IsNullOrWhiteSpace(txtBaslik.Text))
        {
            AktifNotuKaydet(kullaniciBildirimiGoster: false);
        }
    }

    private void OtomatikKayitDurumunuEsitle(bool aktif)
    {
        if (menuOtomatikKaydet.Checked != aktif)
        {
            menuOtomatikKaydet.Checked = aktif;
        }

        if (tsbOtomatikKaydet.Checked != aktif)
        {
            tsbOtomatikKaydet.Checked = aktif;
        }

        string durumMetni = aktif ? "Otomatik Kayıt: Açık" : "Otomatik Kayıt: Kapalı";
        tsbOtomatikKaydet.Text = durumMetni;
        lblKayitModu.Text = durumMetni;
    }

    private void DurumCubugunuGuncelle()
    {
        string metin = rtbIcerik.Text ?? string.Empty;
        int karakter = metin.Length;
        int kelime = string.IsNullOrWhiteSpace(metin)
            ? 0
            : metin.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;

        lblKarakterSayisi.Text = $"{karakter} karakter | {kelime} kelime";
    }

    private void SeciliNotuTxtOlarakDisaAktar()
    {
        if (string.IsNullOrWhiteSpace(txtBaslik.Text))
        {
            MessageBox.Show(
                "Dışa aktarmak için listeden bir not seçin veya not başlığı girin.",
                "Dışa Aktarma",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        if (_seciliNot is null || _degisiklikVar)
        {
            if (!AktifNotuKaydet(kullaniciBildirimiGoster: false))
            {
                return;
            }
        }

        if (_seciliNot is null)
        {
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Notu Düz Metin (.txt) Olarak Dışa Aktar",
            Filter = "Metin Dosyaları (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*",
            DefaultExt = "txt",
            FileName = $"{GuvenliDosyaAdi(_seciliNot.Baslik)}.txt"
        };

        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            NotYoneticisi.MetinOlarakDisaAktar(_seciliNot, dialog.FileName);
            lblDurum.Text = $"Not dışa aktarıldı: {Path.GetFileName(dialog.FileName)}";
            MessageBox.Show(
                $"Not başarıyla düz metin olarak dışa aktarıldı:\n{dialog.FileName}",
                "Dışa Aktarma Tamamlandı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            MessageBox.Show(
                $"Metin dosyası yazılırken hata oluştu:\n{ex.Message}",
                "Dışa Aktarma Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void TxtDosyasindanIceAktar()
    {
        if (!KaydedilmemisDegisiklikleriSor())
        {
            return;
        }

        using var dialog = new OpenFileDialog
        {
            Title = "Düz Metin (.txt) Dosyasından Not İçe Aktar",
            Filter = "Metin Dosyaları (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*"
        };

        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            Not iceAktarilan = _yonetici.MetinDosyasindanIceAktar(dialog.FileName);
            if (OtomatikKayitAktif)
            {
                DiskeKaydetGuvenli();
            }

            KategorileriDoldur();
            ListeyiYenile(iceAktarilan.Id);
            NotuEditoreYukle(iceAktarilan);
            lblDurum.Text = $"'{iceAktarilan.Baslik}' metin dosyasından içe aktarıldı.";
        }
        catch (Exception ex) when (ex is FileNotFoundException or IOException or UnauthorizedAccessException or ArgumentException)
        {
            MessageBox.Show(
                $"Metin dosyası okunurken hata oluştu:\n{ex.Message}",
                "İçe Aktarma Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private static string GuvenliDosyaAdi(string hamAd)
    {
        char[] gecersizKarakterler = Path.GetInvalidFileNameChars();
        string temiz = new(hamAd.Select(c => gecersizKarakterler.Contains(c) ? '_' : c).ToArray());
        return string.IsNullOrWhiteSpace(temiz) ? "not" : temiz;
    }

    private void FiltreUygula()
    {
        if (_formGuncelleniyor)
        {
            return;
        }

        ListeyiYenile(_seciliNot?.Id);
        if (!string.IsNullOrWhiteSpace(txtArama.Text) ||
            (cmbKategoriFiltre.SelectedIndex > 0))
        {
            lblDurum.Text = $"Filtre uygulandı: {lstNotlar.Items.Count} not listeleniyor.";
        }
    }

    private void FiltreleriTemizle()
    {
        _formGuncelleniyor = true;
        try
        {
            txtArama.Clear();
            if (cmbKategoriFiltre.Items.Count > 0)
            {
                cmbKategoriFiltre.SelectedIndex = 0;
            }
        }
        finally
        {
            _formGuncelleniyor = false;
        }

        ListeyiYenile(_seciliNot?.Id);
        lblDurum.Text = "Arama ve kategori filtreleri temizlendi.";
    }

    private void SeciliMetinStiliniDegistir(FontStyle hedefStil)
    {
        Font mevcutYaziTipi = rtbIcerik.SelectionFont ?? rtbIcerik.Font;
        FontStyle yeniStil = mevcutYaziTipi.Style.HasFlag(hedefStil)
            ? mevcutYaziTipi.Style & ~hedefStil
            : mevcutYaziTipi.Style | hedefStil;

        rtbIcerik.SelectionFont = new Font(mevcutYaziTipi, yeniStil);
        rtbIcerik.Focus();
        BicimButonlariniGuncelle();
        EditorIcerigiDegisti(rtbIcerik, EventArgs.Empty);
    }

    private void YaziTipiSec()
    {
        using var dialog = new FontDialog
        {
            Font = rtbIcerik.SelectionFont ?? rtbIcerik.Font,
            ShowEffects = true
        };

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            rtbIcerik.SelectionFont = dialog.Font;
            BicimButonlariniGuncelle();
            EditorIcerigiDegisti(rtbIcerik, EventArgs.Empty);
        }
    }

    private void MetinRengiSec()
    {
        using var dialog = new ColorDialog
        {
            Color = rtbIcerik.SelectionColor
        };

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            rtbIcerik.SelectionColor = dialog.Color;
            EditorIcerigiDegisti(rtbIcerik, EventArgs.Empty);
        }
    }

    private void BicimButonlariniGuncelle()
    {
        Font? seciliYaziTipi = rtbIcerik.SelectionFont;
        bool kalin = seciliYaziTipi?.Bold ?? false;
        bool italik = seciliYaziTipi?.Italic ?? false;
        bool altiCizili = seciliYaziTipi?.Underline ?? false;

        tsbKalin.Checked = kalin;
        tsbItalik.Checked = italik;
        tsbAltiCizili.Checked = altiCizili;

        menuKalin.Checked = kalin;
        menuItalik.Checked = italik;
        menuAltiCizili.Checked = altiCizili;
    }

    private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!KaydedilmemisDegisiklikleriSor())
        {
            e.Cancel = true;
            return;
        }

        if (OtomatikKayitAktif && !DiskeKaydetGuvenli())
        {
            DialogResult kapatYineDe = MessageBox.Show(
                "Son veriler diske yazılamadı. Yine de uygulamadan çıkmak istiyor musunuz?",
                "Kapanış Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (kapatYineDe == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
