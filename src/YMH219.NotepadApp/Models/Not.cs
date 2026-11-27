namespace YMH219.NotepadApp.Models;

/// <summary>
/// Not defteri uygulamasındaki tek bir not kaydını temsil eden domain sınıfı.
/// </summary>
public class Not
{
    private string _baslik = string.Empty;
    private string _kategori = "Genel";

    /// <summary>
    /// JSON serileştirme/deserileştirme için parametresiz yapıcı metot.
    /// </summary>
    public Not()
    {
    }

    /// <summary>
    /// Yeni bir not nesnesi oluşturur ve tarih bilgilerini başlatır.
    /// </summary>
    public Not(string baslik, string icerik, string kategori = "Genel", string? zenginMetinRtf = null)
    {
        Guncelle(baslik, icerik, kategori, zenginMetinRtf);
        OlusturmaTarihi = DateTime.Now;
        DuzenlemeTarihi = OlusturmaTarihi;
    }

    /// <summary>Notun benzersiz kimliği.</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Not başlığı (boş bırakılamaz).</summary>
    public string Baslik
    {
        get => _baslik;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Not başlığı boş bırakılamaz.", nameof(Baslik));
            }

            _baslik = value.Trim();
        }
    }

    /// <summary>Notun düz metin içeriği.</summary>
    public string Icerik { get; set; } = string.Empty;

    /// <summary>RichTextBox biçimlendirmelerini korumak için isteğe bağlı RTF içeriği.</summary>
    public string? ZenginMetinRtf { get; set; }

    /// <summary>Not kategorisi (varsayılan: Genel).</summary>
    public string Kategori
    {
        get => _kategori;
        set => _kategori = string.IsNullOrWhiteSpace(value) ? "Genel" : value.Trim();
    }

    /// <summary>Notun ilk oluşturulma tarihi ve saati.</summary>
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    /// <summary>Notun son düzenlenme tarihi ve saati.</summary>
    public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

    /// <summary>
    /// Not içeriğini günceller ve düzenleme tarihini yeniler.
    /// </summary>
    public void Guncelle(string baslik, string icerik, string? kategori = null, string? zenginMetinRtf = null)
    {
        Baslik = baslik;
        Icerik = icerik ?? string.Empty;
        if (kategori is not null)
        {
            Kategori = kategori;
        }

        ZenginMetinRtf = zenginMetinRtf;
        DuzenlemeTarihi = DateTime.Now;
    }

    /// <summary>
    /// ListBox içinde gösterilecek okunaklı özet satırını döndürür.
    /// </summary>
    public string OzetMetin() => $"[{Kategori}] {Baslik} ({DuzenlemeTarihi:dd.MM.yyyy HH:mm})";

    public override string ToString() => OzetMetin();
}
