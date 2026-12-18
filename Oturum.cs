using System;
using System.Globalization;
using System.Linq;

namespace MiniTakimYonetimi
{
    public static class Oturum
    {
        public static int KullaniciId { get; set; }
        public static string KullaniciAdi { get; set; } = string.Empty;

        // Sadece uygulama açıkken bellekte tutulur, SQLite'a yazılmaz
        public static string TakimAdi { get; set; } = string.Empty;

        // Tek kaynak: hem giriş doğrulamasında hem OyunFormu liglerinde kullanılır
        public static readonly string[] Lig1Rakipleri =
        {
            "Sakaryaspor",
            "Bandırmaspor",
            "Boluspor",
            "Erzurumspor FK",
            "Keçiörengücü"
        };

        public static readonly string[] SuperLigRakipleri =
        {
            "Galatasaray",
            "Fenerbahçe",
            "Beşiktaş",
            "Trabzonspor",
            "Başakşehir FK",
            "Samsunspor",
            "Göztepe",
            "Eyüpspor",
            "Kasımpaşa",
            "Konyaspor",
            "Alanyaspor",
            "Antalyaspor",
            "Kayserispor",
            "Çaykur Rizespor",
            "Gaziantep FK"
        };

        public static bool YasakliTakimMi(string girilenAd)
        {
            string hedef = IsimNormalizeEt(girilenAd);
            if (string.IsNullOrEmpty(hedef))
                return false;

            return Lig1Rakipleri
                .Concat(SuperLigRakipleri)
                .Any(takim => IsimNormalizeEt(takim) == hedef);
        }

        private static string IsimNormalizeEt(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
                return string.Empty;

            var tr = new CultureInfo("tr-TR");
            string temiz = metin.Trim().ToLower(tr)
                .Replace('ç', 'c')
                .Replace('ğ', 'g')
                .Replace('ı', 'i')
                .Replace('ö', 'o')
                .Replace('ş', 's')
                .Replace('ü', 'u')
                .Replace(" ", "")
                .Replace(".", "")
                .Replace("-", "");

            if (temiz.Length > 2 && (temiz.EndsWith("fk") || temiz.EndsWith("sk")))
            {
                temiz = temiz.Substring(0, temiz.Length - 2);
            }

            return temiz;
        }
    }
}
