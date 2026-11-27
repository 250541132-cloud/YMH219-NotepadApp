using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using YMH219.NotepadApp.Models;

namespace YMH219.NotepadApp.Services;

/// <summary>
/// Not koleksiyonunu (List&lt;Not&gt;), JSON serileştirmeyi ve düz metin (.txt) dosya işlemlerini yönetir.
/// </summary>
public class NotYoneticisi
{
    private static readonly JsonSerializerOptions JsonAyarlari = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        PropertyNameCaseInsensitive = true
    };

    private readonly List<Not> _notlar = [];

    /// <summary>
    /// Belirtilen JSON dosya yoluyla yöneticiyi başlatır; yol verilmezse AppData altında varsayılan dosya kullanılır.
    /// </summary>
    public NotYoneticisi(string? veriDosyaYolu = null)
    {
        VeriDosyaYolu = string.IsNullOrWhiteSpace(veriDosyaYolu)
            ? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "YMH219-NotepadApp",
                "notlar.json")
            : Path.GetFullPath(veriDosyaYolu);
    }

    /// <summary>Notların serileştirildiği JSON dosyasının tam yolu.</summary>
    public string VeriDosyaYolu { get; }

    /// <summary>Son düzenlenme tarihine göre azalan sırada tüm notlar.</summary>
    public IReadOnlyList<Not> Notlar => _notlar
        .OrderByDescending(n => n.DuzenlemeTarihi)
        .ToList();

    /// <summary>Koleksiyona yeni bir not ekler.</summary>
    public Not NotEkle(string baslik, string icerik, string kategori = "Genel", string? zenginMetinRtf = null)
    {
        var yeniNot = new Not(baslik, icerik, kategori, zenginMetinRtf);
        _notlar.Add(yeniNot);
        return yeniNot;
    }

    /// <summary>Kimliği verilen mevcut bir notu günceller.</summary>
    public bool NotGuncelle(Guid id, string baslik, string icerik, string kategori, string? zenginMetinRtf = null)
    {
        var hedef = IdIleGetir(id);
        if (hedef is null)
        {
            return false;
        }

        hedef.Guncelle(baslik, icerik, kategori, zenginMetinRtf);
        return true;
    }

    /// <summary>Kimliği verilen notu koleksiyondan siler.</summary>
    public bool NotSil(Guid id)
    {
        var hedef = IdIleGetir(id);
        return hedef is not null && _notlar.Remove(hedef);
    }

    /// <summary>Benzersiz kimliğe göre tek bir notu getirir.</summary>
    public Not? IdIleGetir(Guid id) => _notlar.FirstOrDefault(n => n.Id == id);

    /// <summary>
    /// Arama metni ve kategori filtresine göre notları döndürür.
    /// </summary>
    public IReadOnlyList<Not> AraVeFiltrele(string? aramaMetni, string? kategori = null)
    {
        IEnumerable<Not> sorgu = _notlar;

        if (!string.IsNullOrWhiteSpace(kategori) &&
            !string.Equals(kategori, "Tümü", StringComparison.CurrentCultureIgnoreCase))
        {
            sorgu = sorgu.Where(n => string.Equals(n.Kategori, kategori, StringComparison.CurrentCultureIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(aramaMetni))
        {
            string aranan = aramaMetni.Trim();
            sorgu = sorgu.Where(n =>
                n.Baslik.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                n.Icerik.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                n.Kategori.Contains(aranan, StringComparison.CurrentCultureIgnoreCase));
        }

        return sorgu
            .OrderByDescending(n => n.DuzenlemeTarihi)
            .ToList();
    }

    /// <summary>Mevcut notlarda kullanılan benzersiz kategori adlarını döndürür.</summary>
    public IReadOnlyList<string> KategorileriGetir() => _notlar
        .Select(n => n.Kategori)
        .Where(k => !string.IsNullOrWhiteSpace(k))
        .Distinct(StringComparer.CurrentCultureIgnoreCase)
        .OrderBy(k => k, StringComparer.CurrentCultureIgnoreCase)
        .ToList();

    /// <summary>
    /// Not listesini JSON formatında serileştirip StreamWriter ile diske yazar.
    /// </summary>
    public void Kaydet()
    {
        string? klasor = Path.GetDirectoryName(VeriDosyaYolu);
        if (!string.IsNullOrEmpty(klasor) && !Directory.Exists(klasor))
        {
            Directory.CreateDirectory(klasor);
        }

        string json = JsonSerializer.Serialize(_notlar, JsonAyarlari);
        using var writer = new StreamWriter(VeriDosyaYolu, append: false, Encoding.UTF8);
        writer.Write(json);
    }

    /// <summary>
    /// JSON dosyasını okuyup notları yükler; eksik veya bozuk dosya durumlarını güvenle yönetir.
    /// </summary>
    public YuklemeSonucu Yukle()
    {
        _notlar.Clear();

        if (!File.Exists(VeriDosyaYolu))
        {
            return new YuklemeSonucu
            {
                Basarili = true,
                DosyaBulunamadi = true,
                YuklenenNotSayisi = 0,
                Mesaj = "Kayıt dosyası bulunamadı. Yeni boş bir not defteri başlatıldı."
            };
        }

        try
        {
            string icerik;
            using (var reader = new StreamReader(VeriDosyaYolu, Encoding.UTF8))
            {
                icerik = reader.ReadToEnd();
            }

            if (string.IsNullOrWhiteSpace(icerik))
            {
                return new YuklemeSonucu
                {
                    Basarili = true,
                    YuklenenNotSayisi = 0,
                    Mesaj = "Kayıt dosyası boş olduğundan sıfır not ile başlandı."
                };
            }

            var okunanlar = JsonSerializer.Deserialize<List<Not>>(icerik, JsonAyarlari);
            if (okunanlar is null)
            {
                throw new JsonException("JSON içeriği geçerli bir not listesine dönüştürülemedi.");
            }

            foreach (var not in okunanlar)
            {
                if (!string.IsNullOrWhiteSpace(not.Baslik))
                {
                    _notlar.Add(not);
                }
            }

            return new YuklemeSonucu
            {
                Basarili = true,
                YuklenenNotSayisi = _notlar.Count,
                Mesaj = $"{_notlar.Count} adet not başarıyla yüklendi."
            };
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException or ArgumentException)
        {
            string? yedekYol = BozukDosyayiYedekle();
            _notlar.Clear();

            return new YuklemeSonucu
            {
                Basarili = false,
                BozukDosyaKurtarildi = true,
                YuklenenNotSayisi = 0,
                YedekDosyaYolu = yedekYol,
                Mesaj = $"Kayıt dosyası bozuk görünüyor ({ex.Message}). Bozuk dosya yedeklendi ve uygulama temiz liste ile açıldı."
            };
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new YuklemeSonucu
            {
                Basarili = false,
                YuklenenNotSayisi = 0,
                Mesaj = $"Not dosyası okunurken erişim/disk hatası oluştu: {ex.Message}"
            };
        }
    }

    /// <summary>
    /// Seçili bir notu StreamWriter kullanarak düz metin (.txt) dosyasına aktarır.
    /// </summary>
    public static void MetinOlarakDisaAktar(Not not, string hedefDosyaYolu)
    {
        ArgumentNullException.ThrowIfNull(not);
        if (string.IsNullOrWhiteSpace(hedefDosyaYolu))
        {
            throw new ArgumentException("Hedef dosya yolu boş olamaz.", nameof(hedefDosyaYolu));
        }

        string? klasor = Path.GetDirectoryName(hedefDosyaYolu);
        if (!string.IsNullOrEmpty(klasor) && !Directory.Exists(klasor))
        {
            Directory.CreateDirectory(klasor);
        }

        using var writer = new StreamWriter(hedefDosyaYolu, append: false, Encoding.UTF8);
        writer.WriteLine($"Başlık: {not.Baslik}");
        writer.WriteLine($"Kategori: {not.Kategori}");
        writer.WriteLine($"Oluşturma Tarihi: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm:ss}");
        writer.WriteLine($"Son Düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm:ss}");
        writer.WriteLine(new string('-', 50));
        writer.Write(not.Icerik);
    }

    /// <summary>
    /// StreamReader kullanarak bir .txt dosyasını okur ve yeni not olarak koleksiyona ekler.
    /// </summary>
    public Not MetinDosyasindanIceAktar(string kaynakDosyaYolu, string kategori = "Genel")
    {
        if (string.IsNullOrWhiteSpace(kaynakDosyaYolu))
        {
            throw new ArgumentException("Kaynak dosya yolu boş olamaz.", nameof(kaynakDosyaYolu));
        }

        if (!File.Exists(kaynakDosyaYolu))
        {
            throw new FileNotFoundException("İçe aktarılacak metin dosyası bulunamadı.", kaynakDosyaYolu);
        }

        using var reader = new StreamReader(kaynakDosyaYolu, Encoding.UTF8);
        string icerik = reader.ReadToEnd();
        string baslik = Path.GetFileNameWithoutExtension(kaynakDosyaYolu);
        if (string.IsNullOrWhiteSpace(baslik))
        {
            baslik = "İçe Aktarılan Not";
        }

        return NotEkle(baslik, icerik, kategori);
    }

    private string? BozukDosyayiYedekle()
    {
        try
        {
            string zamanDamgasi = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string yedekYol = $"{VeriDosyaYolu}.{zamanDamgasi}.corrupt.bak";
            File.Copy(VeriDosyaYolu, yedekYol, overwrite: true);
            return yedekYol;
        }
        catch
        {
            return null;
        }
    }
}
