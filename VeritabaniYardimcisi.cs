using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;

namespace MiniTakimYonetimi
{
    public static class VeritabaniYardimcisi
    {
        private static string dbYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "oyun.db");
        private static string baglantiCumlesi = $"Data Source={dbYolu}";

        public static void VeritabaniOlustur()
        {
            SQLitePCL.Batteries.Init();
            using (var baglanti = new SqliteConnection(baglantiCumlesi))
            {
                baglanti.Open();
                string sql = @"
                    CREATE TABLE IF NOT EXISTS Kullanicilar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciAdi TEXT UNIQUE NOT NULL,
                        Sifre TEXT NOT NULL
                    );
                    CREATE TABLE IF NOT EXISTS KariyerSkorlari (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciId INTEGER NOT NULL,
                        Seviye INTEGER NOT NULL,
                        FinalPuani INTEGER NOT NULL,
                        KalanButce INTEGER NOT NULL,
                        OynananHafta INTEGER NOT NULL,
                        Sonuc TEXT NOT NULL,
                        Tarih TEXT NOT NULL,
                        FOREIGN KEY(KullaniciId) REFERENCES Kullanicilar(Id)
                    );";
                using (var komut = new SqliteCommand(sql, baglanti))
                {
                    komut.ExecuteNonQuery();
                }
            }
        }

        public static bool KullaniciKayit(string kullaniciAdi, string sifre)
        {
            try
            {
                using (var baglanti = new SqliteConnection(baglantiCumlesi))
                {
                    baglanti.Open();
                    string sql = "INSERT INTO Kullanicilar (KullaniciAdi, Sifre) VALUES (@k, @s)";
                    using (var komut = new SqliteCommand(sql, baglanti))
                    {
                        komut.Parameters.AddWithValue("@k", kullaniciAdi);
                        komut.Parameters.AddWithValue("@s", sifre);
                        komut.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch
            {
                return false; // Kullanıcı adı zaten alınmışsa
            }
        }

        public static bool KullaniciGiris(string kullaniciAdi, string sifre)
        {
            using (var baglanti = new SqliteConnection(baglantiCumlesi))
            {
                baglanti.Open();
                string sql = "SELECT Id, KullaniciAdi FROM Kullanicilar WHERE KullaniciAdi=@k AND Sifre=@s";
                using (var komut = new SqliteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@k", kullaniciAdi);
                    komut.Parameters.AddWithValue("@s", sifre);
                    using (var okuyucu = komut.ExecuteReader())
                    {
                        if (okuyucu.Read())
                        {
                            Oturum.KullaniciId = okuyucu.GetInt32(0);
                            Oturum.KullaniciAdi = okuyucu.GetString(1);
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        public static void SkorKaydet(int seviye, int finalPuani, int kalanButce, int hafta, string sonuc)
        {
            using (var baglanti = new SqliteConnection(baglantiCumlesi))
            {
                baglanti.Open();
                string sql = @"INSERT INTO KariyerSkorlari 
                               (KullaniciId, Seviye, FinalPuani, KalanButce, OynananHafta, Sonuc, Tarih)
                               VALUES (@kid, @sev, @puan, @butce, @hafta, @sonuc, @tarih)";
                using (var komut = new SqliteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@kid", Oturum.KullaniciId);
                    komut.Parameters.AddWithValue("@sev", seviye);
                    komut.Parameters.AddWithValue("@puan", finalPuani);
                    komut.Parameters.AddWithValue("@butce", kalanButce);
                    komut.Parameters.AddWithValue("@hafta", hafta);
                    komut.Parameters.AddWithValue("@sonuc", sonuc);
                    komut.Parameters.AddWithValue("@tarih", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                    komut.ExecuteNonQuery();
                }
            }
        }

        public static List<KariyerKaydi> KullaniciSkorlariniGetir(int kullaniciId)
        {
            var liste = new List<KariyerKaydi>();
            using (var baglanti = new SqliteConnection(baglantiCumlesi))
            {
                baglanti.Open();
                string sql = @"SELECT Id, Seviye, FinalPuani, KalanButce, OynananHafta, Sonuc, Tarih 
                               FROM KariyerSkorlari WHERE KullaniciId=@kid ORDER BY Id ASC";
                using (var komut = new SqliteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@kid", kullaniciId);
                    using (var okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            liste.Add(new KariyerKaydi
                            {
                                Id = okuyucu.GetInt32(0),
                                Seviye = okuyucu.GetInt32(1),
                                FinalPuani = okuyucu.GetInt32(2),
                                KalanButce = okuyucu.GetInt32(3),
                                OynananHafta = okuyucu.GetInt32(4),
                                Sonuc = okuyucu.GetString(5),
                                Tarih = okuyucu.GetString(6)
                            });
                        }
                    }
                }
            }
            return liste;
        }
        public static int GirisYap(string kullaniciAdi, string sifre)
        {
            SQLitePCL.Batteries.Init();

            using (var baglanti = new SqliteConnection(baglantiCumlesi))
            {
                baglanti.Open();
                string sql = "SELECT Id FROM Kullanicilar WHERE KullaniciAdi = @ad AND Sifre = @sifre LIMIT 1;";
                using (var komut = new SqliteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", kullaniciAdi);
                    komut.Parameters.AddWithValue("@sifre", sifre);
                    object sonuc = komut.ExecuteScalar();
                    return sonuc != null && sonuc != DBNull.Value ? Convert.ToInt32(sonuc) : 0;
                }
            }
        }
        public static List<LiderlikKaydi> GenelLiderlikTablosuGetir(int limit = 10)
        {
            SQLitePCL.Batteries.Init();
            var liste = new List<LiderlikKaydi>();

            using (var baglanti = new SqliteConnection(baglantiCumlesi))
            {
                baglanti.Open();
                string sql = @"
            SELECT u.KullaniciAdi, k.Seviye, k.FinalPuani, k.KalanButce, k.OynananHafta, k.Sonuc, k.Tarih
            FROM KariyerSkorlari k
            INNER JOIN Kullanicilar u ON u.Id = k.KullaniciId
            ORDER BY k.FinalPuani DESC, k.KalanButce DESC, k.Id ASC
            LIMIT @limit;";

                using (var komut = new SqliteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@limit", limit);
                    using (var okuyucu = komut.ExecuteReader())
                    {
                        int sira = 1;
                        while (okuyucu.Read())
                        {
                            liste.Add(new LiderlikKaydi
                            {
                                Sira = sira++,
                                KullaniciAdi = okuyucu.IsDBNull(0) ? "-" : okuyucu.GetString(0),
                                Seviye = okuyucu.GetInt32(1),
                                FinalPuani = okuyucu.GetInt32(2),
                                KalanButce = okuyucu.GetInt32(3),
                                OynananHafta = okuyucu.GetInt32(4),
                                Sonuc = okuyucu.IsDBNull(5) ? "-" : okuyucu.GetString(5),
                                Tarih = okuyucu.IsDBNull(6) ? "-" : okuyucu.GetString(6)
                            });
                        }
                    }
                }
            }

            return liste;
        }
        public class LiderlikKaydi
        {
            public int Sira { get; set; }
            public string KullaniciAdi { get; set; } = string.Empty;
            public int Seviye { get; set; }
            public int FinalPuani { get; set; }
            public int KalanButce { get; set; }
            public int OynananHafta { get; set; }
            public string Sonuc { get; set; } = string.Empty;
            public string Tarih { get; set; } = string.Empty;
        }



    }
}
