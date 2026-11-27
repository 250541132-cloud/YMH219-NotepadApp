namespace YMH219.NotepadApp.Services;

/// <summary>
/// Dosyadan not yükleme işleminin sonucunu ve varsa uyarı/hata bilgisini taşır.
/// </summary>
public sealed class YuklemeSonucu
{
    public bool Basarili { get; init; }
    public bool DosyaBulunamadi { get; init; }
    public bool BozukDosyaKurtarildi { get; init; }
    public int YuklenenNotSayisi { get; init; }
    public string Mesaj { get; init; } = string.Empty;
    public string? YedekDosyaYolu { get; init; }
}
