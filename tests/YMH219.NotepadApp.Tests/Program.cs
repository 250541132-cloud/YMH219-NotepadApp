using YMH219.NotepadApp.Models;
using YMH219.NotepadApp.Services;

namespace YMH219.NotepadApp.Tests;

internal static class Program
{
    private static int _gecen;
    private static int _basarisiz;

    private static int Main()
    {
        Console.WriteLine("YMH219-NotepadApp Birim Testleri Çalıştırılıyor...\n");

        TestCalistir("Not sınıfı boş başlıkta ArgumentException fırlatır", Not_BosBaslik_ArgumentExceptionFirlatir);
        TestCalistir("Not güncelleme işleminde düzenleme tarihi yenilenir", Not_Guncelle_DuzenlemeTarihiniYenilerVeOlusturmaTarihiniKorur);
        TestCalistir("NotYoneticisi ekleme, güncelleme ve silme işlemleri", NotYoneticisi_EkleGuncelleSil_KoleksiyonuYonetir);
        TestCalistir("JSON serileştirme ile kaydetme ve geri yükleme", NotYoneticisi_KaydetVeYukle_JsonSerilestirmeIleVeriyiKorur);
        TestCalistir("Eksik JSON dosyası durumunda güvenli başlangıç", NotYoneticisi_EksikDosya_HataFirlatmadanBosListeBaslatir);
        TestCalistir("Bozuk JSON dosyasında yedekleme ve kurtarma", NotYoneticisi_BozukJsonDosyasi_KurtarirVeYedekOlusturur);
        TestCalistir("Başlık, içerik ve kategoriye göre arama/filtreleme", NotYoneticisi_AraVeFiltrele_BaslikIcerikVeKategoriIleFiltreler);
        TestCalistir("StreamWriter/StreamReader ile .txt dışa ve içe aktarma", NotYoneticisi_MetinDisaAktarVeIceAktar_StreamWriterVeStreamReaderIleCalisir);

        Console.WriteLine($"\nSonuç: {_gecen} geçti, {_basarisiz} başarısız.");
        return _basarisiz == 0 ? 0 : 1;
    }

    private static void TestCalistir(string ad, Action testMetodu)
    {
        try
        {
            testMetodu();
            _gecen++;
            Console.WriteLine($"[GEÇTİ] {ad}");
        }
        catch (Exception ex)
        {
            _basarisiz++;
            Console.WriteLine($"[BAŞARISIZ] {ad} -> {ex.Message}");
        }
    }

    private static void Dogrula(bool kosul, string mesaj)
    {
        if (!kosul)
        {
            throw new InvalidOperationException(mesaj);
        }
    }

    private static string GeciciKlasorOlustur()
    {
        string yol = Path.Combine(Path.GetTempPath(), "YMH219_Tests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(yol);
        return yol;
    }

    private static void Not_BosBaslik_ArgumentExceptionFirlatir()
    {
        bool firlatildi = false;
        try
        {
            _ = new Not("   ", "İçerik");
        }
        catch (ArgumentException)
        {
            firlatildi = true;
        }

        Dogrula(firlatildi, "Boş başlık için ArgumentException bekleniyordu.");
    }

    private static void Not_Guncelle_DuzenlemeTarihiniYenilerVeOlusturmaTarihiniKorur()
    {
        var not = new Not("İlk Başlık", "İlk İçerik", "Ders");
        DateTime ilkOlusturma = not.OlusturmaTarihi;
        Thread.Sleep(25);

        not.Guncelle("Yeni Başlık", "Güncel İçerik", "Proje");

        Dogrula(not.Baslik == "Yeni Başlık", "Başlık güncellenmedi.");
        Dogrula(not.Icerik == "Güncel İçerik", "İçerik güncellenmedi.");
        Dogrula(not.Kategori == "Proje", "Kategori güncellenmedi.");
        Dogrula(not.OlusturmaTarihi == ilkOlusturma, "Oluşturma tarihi değişmemeli.");
        Dogrula(not.DuzenlemeTarihi >= ilkOlusturma, "Düzenleme tarihi yenilenmeli.");
    }

    private static void NotYoneticisi_EkleGuncelleSil_KoleksiyonuYonetir()
    {
        string klasor = GeciciKlasorOlustur();
        try
        {
            var yonetici = new NotYoneticisi(Path.Combine(klasor, "notlar.json"));
            Not eklenen = yonetici.NotEkle("OOP Ödevi", "File I/O ve JSON", "Ders");
            Dogrula(yonetici.Notlar.Count == 1, "Not eklenemedi.");

            bool guncellendi = yonetici.NotGuncelle(eklenen.Id, "OOP Ödevi v2", "Tamamlandı", "Proje");
            Dogrula(guncellendi, "Güncelleme başarısız.");
            Dogrula(yonetici.IdIleGetir(eklenen.Id)?.Baslik == "OOP Ödevi v2", "Güncellenen başlık okunamadı.");

            bool silindi = yonetici.NotSil(eklenen.Id);
            Dogrula(silindi && yonetici.Notlar.Count == 0, "Not silinemedi.");
        }
        finally
        {
            Directory.Delete(klasor, recursive: true);
        }
    }

    private static void NotYoneticisi_KaydetVeYukle_JsonSerilestirmeIleVeriyiKorur()
    {
        string klasor = GeciciKlasorOlustur();
        string jsonYol = Path.Combine(klasor, "notlar.json");
        try
        {
            var yazici = new NotYoneticisi(jsonYol);
            Not not1 = yazici.NotEkle("Türkçe Karakter Şğüıöç", "İçerik metni burada.", "Ders", "{\\rtf1\\ansi Test}");
            yazici.NotEkle("Alışveriş Listesi", "Kahve, defter", "Kişisel");
            yazici.Kaydet();

            Dogrula(File.Exists(jsonYol), "JSON dosyası oluşturulmadı.");

            var okuyucu = new NotYoneticisi(jsonYol);
            YuklemeSonucu sonuc = okuyucu.Yukle();

            Dogrula(sonuc.Basarili && sonuc.YuklenenNotSayisi == 2, "2 not geri yüklenmeliydi.");
            Not? yuklenen1 = okuyucu.IdIleGetir(not1.Id);
            Dogrula(yuklenen1 is not null, "İlk not ID ile bulunamadı.");
            Dogrula(yuklenen1!.Baslik == "Türkçe Karakter Şğüıöç", "Türkçe karakterler korunmadı.");
            Dogrula(yuklenen1.ZenginMetinRtf == "{\\rtf1\\ansi Test}", "RTF içeriği korunmadı.");
        }
        finally
        {
            Directory.Delete(klasor, recursive: true);
        }
    }

    private static void NotYoneticisi_EksikDosya_HataFirlatmadanBosListeBaslatir()
    {
        string klasor = GeciciKlasorOlustur();
        try
        {
            var yonetici = new NotYoneticisi(Path.Combine(klasor, "olmayan.json"));
            YuklemeSonucu sonuc = yonetici.Yukle();

            Dogrula(sonuc.Basarili, "Eksik dosyada yükleme başarılı sayılmalı.");
            Dogrula(sonuc.DosyaBulunamadi, "DosyaBulunamadi bayrağı true olmalı.");
            Dogrula(yonetici.Notlar.Count == 0, "Liste boş olmalı.");
        }
        finally
        {
            Directory.Delete(klasor, recursive: true);
        }
    }

    private static void NotYoneticisi_BozukJsonDosyasi_KurtarirVeYedekOlusturur()
    {
        string klasor = GeciciKlasorOlustur();
        string jsonYol = Path.Combine(klasor, "bozuk.json");
        try
        {
            File.WriteAllText(jsonYol, "{ bozuk json verisi [[[");
            var yonetici = new NotYoneticisi(jsonYol);
            YuklemeSonucu sonuc = yonetici.Yukle();

            Dogrula(!sonuc.Basarili, "Bozuk dosyada Basarili false olmalı.");
            Dogrula(sonuc.BozukDosyaKurtarildi, "BozukDosyaKurtarildi true olmalı.");
            Dogrula(!string.IsNullOrEmpty(sonuc.YedekDosyaYolu) && File.Exists(sonuc.YedekDosyaYolu), "Yedek dosya oluşturulmalı.");
            Dogrula(yonetici.Notlar.Count == 0, "Kurtarma sonrası liste temiz olmalı.");
        }
        finally
        {
            Directory.Delete(klasor, recursive: true);
        }
    }

    private static void NotYoneticisi_AraVeFiltrele_BaslikIcerikVeKategoriIleFiltreler()
    {
        string klasor = GeciciKlasorOlustur();
        try
        {
            var yonetici = new NotYoneticisi(Path.Combine(klasor, "notlar.json"));
            yonetici.NotEkle("C# Kalıtım", "Base class ve türetilmiş sınıflar", "Ders");
            yonetici.NotEkle("Proje Planı", "GitHub teslim kuralları", "Proje");
            yonetici.NotEkle("Hafta Sonu", "Kitap okuma", "Kişisel");

            IReadOnlyList<Not> dersNotlari = yonetici.AraVeFiltrele(null, "Ders");
            Dogrula(dersNotlari.Count == 1 && dersNotlari[0].Baslik == "C# Kalıtım", "Kategori filtresi hatalı.");

            IReadOnlyList<Not> githubArama = yonetici.AraVeFiltrele("github", "Tümü");
            Dogrula(githubArama.Count == 1 && githubArama[0].Baslik == "Proje Planı", "Metin araması hatalı.");
        }
        finally
        {
            Directory.Delete(klasor, recursive: true);
        }
    }

    private static void NotYoneticisi_MetinDisaAktarVeIceAktar_StreamWriterVeStreamReaderIleCalisir()
    {
        string klasor = GeciciKlasorOlustur();
        string txtYol = Path.Combine(klasor, "ornek_not.txt");
        try
        {
            var not = new Not("Dışa Aktarım Testi", "Satır 1\nSatır 2", "Proje");
            NotYoneticisi.MetinOlarakDisaAktar(not, txtYol);

            Dogrula(File.Exists(txtYol), ".txt dosyası oluşturulmadı.");
            string dosyaIcerigi = File.ReadAllText(txtYol);
            Dogrula(dosyaIcerigi.Contains("Başlık: Dışa Aktarım Testi"), "Başlık .txt dosyasında yok.");
            Dogrula(dosyaIcerigi.Contains("Satır 1"), "İçerik .txt dosyasında yok.");

            var yonetici = new NotYoneticisi(Path.Combine(klasor, "notlar.json"));
            Not iceAktarilan = yonetici.MetinDosyasindanIceAktar(txtYol, "Ders");
            Dogrula(iceAktarilan.Baslik == "ornek_not", "İçe aktarılan başlık dosya adından alınmalı.");
            Dogrula(iceAktarilan.Icerik.Contains("Satır 2"), "İçe aktarılan içerik eksik.");
        }
        finally
        {
            Directory.Delete(klasor, recursive: true);
        }
    }
}
