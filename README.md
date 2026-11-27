# YMH219-NotepadApp — Not Defteri Uygulaması

**YMH 219 — Nesne Tabanlı Programlama** dersi kapsamında geliştirilmiş, **C# / .NET Windows Forms** tabanlı kalıcı not defteri uygulamasıdır.  
Projenin temel odağı; nesne yönelimli tasarım (`Not` sınıfı ve `NotYoneticisi` servisi), `System.IO` ile dosya okuma/yazma (`StreamReader` / `StreamWriter`), `System.Text.Json` ile nesne serileştirme ve eksik/bozuk dosya durumlarında güvenli hata yönetimidir.

---

## Öğrenci Bilgileri

- **Adı Soyadı:** Esmanur Ulu
- **Öğrenci Numarası:** 250541132
- **Ders:** Nesne Tabanlı Programlama (YMH 219)

---

## Kullanılan Teknolojiler ve Paketler

- **Dil & Çerçeve:** C# 13, .NET 10 (`net10.0-windows`)
- **Arayüz:** Windows Forms (`MenuStrip`, `ToolStrip`, `SplitContainer`, `ListBox`, `RichTextBox`, `ComboBox`, `TextBox`, `Button`, `StatusStrip`)
- **Serileştirme:** `System.Text.Json` (.NET standart kütüphanesi)
- **Dosya İşlemleri:** `System.IO` (`File`, `Directory`, `Path`, `StreamWriter`, `StreamReader`)
- **Harici NuGet Paketleri:** Harici NuGet paketi bağımlılığı **yoktur**; uygulama tamamen .NET 10 SDK ile yerleşik olarak derlenip çalıştırılabilir.

---

## Uygulamanın Temel Özellikleri

### Asgari Gereksinimler
- **Not Ekleme, Listeleme, Düzenleme ve Silme (CRUD):** Başlık, kategori ve içerikten oluşan notları oluşturma, düzenleme, onay penceresiyle silme ve son düzenleme tarihine göre sıralı listeleme.
- **JSON Serileştirme ile Kalıcı Depolama:** Notlar (`List<Not>`) `System.Text.Json` kullanılarak UTF-8 formatında JSON dosyasına serileştirilir ve uygulama her açıldığında otomatik olarak geri yüklenir.
- **Tarih Takibi:** Her not için `OlusturmaTarihi` ve `DuzenlemeTarihi` alanları tutulur ve arayüzde görüntülenir.
- **Düz Metin (`.txt`) Dışa / İçe Aktarma:** Seçili not `StreamWriter` ile `.txt` dosyasına (başlık, kategori, tarih bilgileri ve düz metin içerik dahil) dışa aktarılabilir; `.txt` dosyaları `StreamReader` ile yeni not olarak içe aktarılabilir.
- **Hata Yönetimi:**
  - İlk açılışta kayıt dosyası yoksa (`DosyaBulunamadi`) hata vermeden boş not defteri ile başlar.
  - JSON dosyası bozulmuşsa (`JsonException`) bozuk dosya `.corrupt.bak` uzantısıyla yedeklenir, kullanıcı uyarılır ve uygulama temiz liste ile güvenli şekilde açılır.
  - Disk/erişim hataları (`IOException`, `UnauthorizedAccessException`) kullanıcı dostu `MessageBox` bildirimleriyle yönetilir.

### Ek / İsteğe Bağlı Özellikler
- **Gerçek Zamanlı Arama ve Kategori Filtreleme:** Başlık, içerik ve kategori üzerinde anlık arama ile kategoriye göre filtreleme.
- **Otomatik Kaydetme:** Ekleme, düzenleme, silme ve içe aktarma işlemlerinden sonra (ve düzenleme sırasında 2 saniyelik gecikmeli zamanlayıcı ile) JSON dosyasına otomatik kayıt desteği (açılıp kapatılabilir).
- **Kategori Desteği:** Hazır kategoriler (`Genel`, `Ders`, `Proje`, `Kişisel`, `Yapılacaklar`) ve özel kategori tanımlayabilme.
- **Zengin Metin (`RichTextBox`) Biçimlendirme:** Kalın (`Ctrl+B`), İtalik (`Ctrl+I`), Altı Çizili (`Ctrl+U`), yazı tipi ve metin rengi seçimi (RTF biçimlendirmesi JSON içinde saklanır).

---

## Ekran Görüntüleri

### 1. Ana Ekran ve Zengin Metin Düzenleyici
![Ana Ekran](docs/screenshots/01-ana-ekran.png)

### 2. Arama ve Kategori Filtreleme
![Arama ve Filtreleme](docs/screenshots/02-arama-ve-filtreleme.png)

---

## Kurulum ve Çalıştırma Adımları

### Gereksinimler
- Windows 10 / 11
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (veya .NET 10 destekli Visual Studio)

### Yöntem 1: Visual Studio ile Çalıştırma
1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/250541132-cloud/YMH219-NotepadApp.git
   ```
2. `YMH219-NotepadApp.sln` çözüm dosyasını Visual Studio ile açın.
3. Başlangıç projesi olarak `YMH219.NotepadApp` projesinin seçili olduğundan emin olun.
4. **F5** (veya **Ctrl+F5**) tuşuna basarak uygulamayı başlatın.

### Yöntem 2: Komut Satırı (.NET CLI) ile Çalıştırma
```bash
git clone https://github.com/250541132-cloud/YMH219-NotepadApp.git
cd YMH219-NotepadApp
dotnet build YMH219-NotepadApp.sln
dotnet run --project src/YMH219.NotepadApp
```

### Birim Testlerini Çalıştırma
```bash
dotnet run --project tests/YMH219.NotepadApp.Tests
```

---

## Proje Yapısı

```text
YMH219-NotepadApp/
├── src/
│   └── YMH219.NotepadApp/
│       ├── Models/
│       │   └── Not.cs                 # Not domain sınıfı ve doğrulama
│       ├── Services/
│       │   ├── NotYoneticisi.cs       # List<Not> yönetimi, JSON ve .txt File I/O
│       │   └── YuklemeSonucu.cs       # Yükleme/kurtarma sonuç modeli
│       ├── Forms/
│       │   ├── AnaForm.cs             # Olay yönetimi ve iş mantığı bağlantısı
│       │   └── AnaForm.Designer.cs    # Windows Forms arayüz tasarımı
│       └── Program.cs                 # Uygulama giriş noktası
├── tests/
│   └── YMH219.NotepadApp.Tests/
│       └── Program.cs                 # Model, serileştirme ve hata kurtarma testleri
├── docs/
│   └── screenshots/                   # Uygulama ekran görüntüleri
├── .gitignore
├── YMH219-NotepadApp.sln
└── README.md
```

---

## Veri Depolama, Bilinen Sınırlamalar ve Geliştirme Notları

- **Veri Dosyası Konumu:** Notlar, yazma izni sorunlarını önlemek için kullanıcının yerel uygulama verisi klasöründe (`%LOCALAPPDATA%\YMH219-NotepadApp\notlar.json`) saklanır. Uygulama içinden **Yardım → Veri Dosyası Konumunu Göster** menüsü ile tam yol görüntülenebilir.
- **Düz Metin (`.txt`) Dışa Aktarma:** `.txt` dışa aktarımı yalnızca düz metin ve üst bilgi (başlık, kategori, tarihler) içerir; `RichTextBox` üzerindeki renk/kalınlık gibi RTF biçimlendirmeleri düz metin formatına aktarılmaz (ancak JSON kaydında korunur).
- **Platform:** Uygulama Windows Forms tabanlı olduğu için yalnızca Windows işletim sisteminde çalışır.
