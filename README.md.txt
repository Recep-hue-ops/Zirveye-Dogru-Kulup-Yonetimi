# Mini Takım Yönetimi

C# Windows Forms ile geliştirilmiş mini futbol takımı yönetim ve lig simülasyonu oyunu.

## Özellikler
- **Kullanıcı Sistemi:** SQLite (`Microsoft.Data.Sqlite`) tabanlı kayıt ve giriş ekranı (takım adı sadece oturumda tutulur, gerçek lig takımları filtrelenir).
- **İki Seviye:**
  - **1. Lig (Seviye 1):** 6 takım, 10 hafta, eşit güç (70), moral eşiği 50.
  - **Süper Lig (Seviye 2):** 16 takım, 15 hafta, rakipler +5 güçlü (75), moral eşiği 65.
- **Simülasyon ve Puanlama:** Morale bağlı güç farkı (-5 / 0 / +5 ve +10), canlı puan durumu, lig sırası bonusu (sıra başı ±50 puan) ve erken şampiyonluk bonusu (+250 puan).
- **Olay Sistemi:** `olaylar.txt` dosyasından okunan 25 farklı kulüp olayı.
- **İstatistik ve Liderlik:** `WinForms.DataVisualization` sütun grafiği, kişisel skor geçmişi, `JOIN` tabanlı Genel Liderlik (Top 10) tablosu ve `.csv` dışa aktarma.

## Kurulum ve Çalıştırma
1. Depoyu klonlayın ve `.sln` dosyasını Visual Studio ile açın.
2. NuGet paketlerinin yüklendiğinden emin olun:
   - `Microsoft.Data.Sqlite`
   - `SQLitePCLRaw.bundle_e_sqlite3`
   - `WinForms.DataVisualization`
3. **`F5`** ile projeyi başlatın (`oyun.db` ve `olaylar.txt` ilk çalıştırmada otomatik oluşur).
