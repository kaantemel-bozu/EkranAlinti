# Ekran Alıntı ve OCR Aracı

Bölge seçerek ekran alıntısı alan ve Windows OCR ile metin çıkaran C# Windows Forms uygulaması.

## Özellikler
- Fareyle bölge seçerek ekran alıntısı
- Alıntıyı panoya kopyalama veya PNG/JPG olarak kaydetme
- Windows OCR ile görüntüden metin okuma (Türkçe destekli)
- Global kısayol: `Ctrl+Shift+S`

## Gereksinimler
- Windows 10 / 11
- .NET 10 Runtime (self-contained sürümde gerekmez)
- OCR için Windows'ta Türkçe dil paketi (Ayarlar > Zaman ve Dil > Dil)

## Kullanım
1. Programı aç ve pencereyi küçült
2. `Ctrl+Shift+S` ile alıntı modunu başlat
3. Fareyle bir alan seç (iptal için `ESC`)
4. **Kopyala**, **Kaydet** veya **Metni Oku** butonunu kullan

## Kullanılan teknolojiler
C#, .NET 10, Windows Forms, Windows.Media.Ocr, Win32 API (RegisterHotKey), async/await

## Lisans
MIT
