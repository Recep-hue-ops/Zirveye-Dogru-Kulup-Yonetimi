using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace MiniTakimYonetimi
{
    public partial class OyunFormu : Form
    {
        private class LigTakimi
        {
            public string Ad { get; set; } = string.Empty;
            public bool OyuncuMu { get; set; }
            public int Guc { get; set; }
            public int Oynanan { get; set; }
            public int Galibiyet { get; set; }
            public int Beraberlik { get; set; }
            public int Maglubiyet { get; set; }
            public int AtilanGol { get; set; }
            public int YenilenGol { get; set; }
            public int Averaj => AtilanGol - YenilenGol;
            public int Puan => (Galibiyet * 3) + Beraberlik;
        }

        private int seviye;
        private int moralEsigi;
        private int mevcutHafta = 1;
        private int toplamHafta;
        private int butce;
        private int moral = 75;
        private int puan = 0;
        private int hedefPuan;

        private List<OyunOlayi> olaylar = new List<OyunOlayi>();
        private List<OyunOlayi> kalanOlaylar = new List<OyunOlayi>();
        private OyunOlayi mevcutOlay = new OyunOlayi();

        private List<LigTakimi> ligTakimlari = new List<LigTakimi>();
        private LigTakimi oyuncuTakimi = new LigTakimi();
        private Font kalinSatirFont = new Font("Segoe UI", 8F, FontStyle.Bold);

        private Random rastgele = new Random();
        private string olaylarDosyaYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "olaylar.txt");

        public OyunFormu(int secilenSeviye)
        {
            InitializeComponent();
            seviye = secilenSeviye;

            if (seviye == 1)
            {
                butce = 100000;
                hedefPuan = 1200;
                moralEsigi = 50;
            }
            else
            {
                butce = 80000;
                moral = 70;
                hedefPuan = 3000;
                moralEsigi = 65;
            }

            LigTablosunuHazirla();
            TakimlariOlustur();

            // Hafta sayısını takım sayısına endeksle:
            // Seviye 1: 6 takım çift devreli (2 * 5 = 10 hafta)
            // Seviye 2: 16 takım tek devreli (15 hafta)
            toplamHafta = seviye == 1
                ? (ligTakimlari.Count - 1) * 2
                : (ligTakimlari.Count - 1);

            string ligAdi = seviye == 1 ? "1. Lig" : "Süper Lig";
            lblLigBaslik.Text = $"Puan Durumu — {ligAdi} ({ligTakimlari.Count} Takım, {toplamHafta} Hafta)";

            LigTablosunuGuncelle();
            OlaylariDosyadanYukle();
            ArayuzuGuncelle();
            SiradakiMaciGoster();
            RastgeleOlayGoster();
        }

        private void LigTablosunuHazirla()
        {
            dgvLig.Columns.Clear();
            dgvLig.RowHeadersVisible = false;
            dgvLig.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLig.MultiSelect = false;
            dgvLig.ReadOnly = true;
            dgvLig.AllowUserToResizeRows = false;
            dgvLig.AllowUserToResizeColumns = false;
            dgvLig.EnableHeadersVisualStyles = false;
            dgvLig.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvLig.ColumnHeadersHeight = 26;
            dgvLig.RowTemplate.Height = 22;
            dgvLig.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(27, 94, 32);
            dgvLig.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvLig.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            dgvLig.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvLig.DefaultCellStyle.Font = new Font("Segoe UI", 8F);
            dgvLig.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvLig.GridColor = Color.FromArgb(220, 226, 230);

            dgvLig.Columns.Add(new DataGridViewTextBoxColumn { Name = "Sira", HeaderText = "#", FillWeight = 24, SortMode = DataGridViewColumnSortMode.NotSortable });
            var colTakim = new DataGridViewTextBoxColumn { Name = "Takim", HeaderText = "Takım", FillWeight = 140, SortMode = DataGridViewColumnSortMode.NotSortable };
            colTakim.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvLig.Columns.Add(colTakim);
            dgvLig.Columns.Add(new DataGridViewTextBoxColumn { Name = "Guc", HeaderText = "Güç", FillWeight = 36, SortMode = DataGridViewColumnSortMode.NotSortable });
            dgvLig.Columns.Add(new DataGridViewTextBoxColumn { Name = "O", HeaderText = "O", FillWeight = 26, SortMode = DataGridViewColumnSortMode.NotSortable });
            dgvLig.Columns.Add(new DataGridViewTextBoxColumn { Name = "G", HeaderText = "G", FillWeight = 26, SortMode = DataGridViewColumnSortMode.NotSortable });
            dgvLig.Columns.Add(new DataGridViewTextBoxColumn { Name = "B", HeaderText = "B", FillWeight = 26, SortMode = DataGridViewColumnSortMode.NotSortable });
            dgvLig.Columns.Add(new DataGridViewTextBoxColumn { Name = "M", HeaderText = "M", FillWeight = 26, SortMode = DataGridViewColumnSortMode.NotSortable });
            dgvLig.Columns.Add(new DataGridViewTextBoxColumn { Name = "AV", HeaderText = "AV", FillWeight = 32, SortMode = DataGridViewColumnSortMode.NotSortable });
            dgvLig.Columns.Add(new DataGridViewTextBoxColumn { Name = "P", HeaderText = "P", FillWeight = 32, SortMode = DataGridViewColumnSortMode.NotSortable });
        }

        private void TakimlariOlustur()
        {
            ligTakimlari.Clear();
            string takimAdi = string.IsNullOrWhiteSpace(Oturum.TakimAdi) ? "Kulübüm" : Oturum.TakimAdi.Trim();

            // Seviye 1: Herkes eşit (70)
            // Seviye 2: Oyuncu 70, tüm rakipler +5 yüksek (75)
            int oyuncuGucu = 70;
            int rakipGucu = seviye == 1 ? oyuncuGucu : oyuncuGucu + 5;

            oyuncuTakimi = new LigTakimi { Ad = takimAdi, OyuncuMu = true, Guc = oyuncuGucu };
            ligTakimlari.Add(oyuncuTakimi);

            string[] rakipler = seviye == 1 ? Oturum.Lig1Rakipleri : Oturum.SuperLigRakipleri;
            foreach (string rakipAdi in rakipler)
            {
                ligTakimlari.Add(new LigTakimi { Ad = rakipAdi, Guc = rakipGucu });
            }
        }

        private int MoralGucFarkiHesapla(int guncelMoral)
        {
            if (guncelMoral < moralEsigi)
                return -5;
            if (guncelMoral == moralEsigi)
                return 0;

            if (seviye == 1)
                return 5;

            // Seviye 2: 66-79 arası +5 (beraberlik), 80+ ise +10 (galibiyet)
            return guncelMoral >= 80 ? 10 : 5;
        }


        private List<(LigTakimi Ev, LigTakimi Deplasman)> HaftaMaclariniOlustur(int haftaNo)
        {
            int n = ligTakimlari.Count;
            int r = haftaNo - 1;
            int kaydirma = r % (n - 1);
            bool tersSaha = ((r / (n - 1)) % 2) == 1;

            var sirali = new List<LigTakimi> { ligTakimlari[0] };
            for (int i = 0; i < n - 1; i++)
            {
                int idx = 1 + ((i - kaydirma) % (n - 1) + (n - 1)) % (n - 1);
                sirali.Add(ligTakimlari[idx]);
            }

            var maclar = new List<(LigTakimi, LigTakimi)>();
            for (int i = 0; i < n / 2; i++)
            {
                var a = sirali[i];
                var b = sirali[n - 1 - i];
                bool ters = i == 0 ? tersSaha ^ ((r % (n - 1)) % 2 == 1) : tersSaha;
                maclar.Add(ters ? (b, a) : (a, b));
            }
            return maclar;
        }

        private LigTakimi SiradakiRakip(int haftaNo)
        {
            var maclar = HaftaMaclariniOlustur(haftaNo);
            foreach (var mac in maclar)
            {
                if (mac.Ev.OyuncuMu) return mac.Deplasman;
                if (mac.Deplasman.OyuncuMu) return mac.Ev;
            }
            return ligTakimlari.FirstOrDefault(t => !t.OyuncuMu) ?? oyuncuTakimi;
        }

        private void SiradakiMaciGoster()
        {
            var rakip = SiradakiRakip(mevcutHafta);
            int fark = MoralGucFarkiHesapla(moral);
            int macGucu = oyuncuTakimi.Guc + fark;
            int pozitifBonus = seviye == 1 ? 5 : 10;

            pnlMacSonucu.BackColor = Color.White;
            lblMacBaslik.ForeColor = Color.FromArgb(27, 94, 32);
            lblMacBaslik.Text = $"{mevcutHafta}. HAFTA MAÇI";
            lblMacSonucu.ForeColor = Color.FromArgb(45, 55, 72);
            string kuralMetni = seviye == 1
            ? $"<{moralEsigi}: -5  |  ={moralEsigi}: 0  |  >{moralEsigi}: +5"
            : $"<65: -5  |  =65: 0  |  66-79: +5  |  80+: +10";
            lblMacSonucu.Text = $"{oyuncuTakimi.Ad} (Güç: {oyuncuTakimi.Guc} → {macGucu}) vs {rakip.Ad} (Güç: {rakip.Guc})\n{kuralMetni}";

        }

        private void HaftaninMaclariniOyna(int oynananHafta)
        {
            var maclar = HaftaMaclariniOlustur(oynananHafta);
            int moralFarki = MoralGucFarkiHesapla(moral);
            int oyuncuMacGucu = oyuncuTakimi.Guc + moralFarki;

            foreach (var mac in maclar)
            {
                int evGol;
                int depGol;

                if (mac.Ev.OyuncuMu || mac.Deplasman.OyuncuMu)
                {
                    var rakip = mac.Ev.OyuncuMu ? mac.Deplasman : mac.Ev;
                    int rakipGucu = rakip.Guc;

                    int oyuncuGol;
                    int rakipGol;
                    string durum;
                    Color zeminRenk;
                    Color yaziRenk;

                    if (oyuncuMacGucu > rakipGucu)
                    {
                        int gucFarki = oyuncuMacGucu - rakipGucu;
                        oyuncuGol = gucFarki >= 10 ? rastgele.Next(2, 5) : rastgele.Next(1, 4);
                        rakipGol = rastgele.Next(0, oyuncuGol);
                        durum = "GALİBİYET";
                        zeminRenk = Color.FromArgb(232, 245, 233);
                        yaziRenk = Color.FromArgb(27, 94, 32);
                    }
                    else if (oyuncuMacGucu == rakipGucu)
                    {
                        int g = rastgele.Next(0, 3);
                        oyuncuGol = g;
                        rakipGol = g;
                        durum = "BERABERLİK";
                        zeminRenk = Color.FromArgb(255, 248, 225);
                        yaziRenk = Color.FromArgb(230, 81, 0);
                    }
                    else
                    {
                        int gucFarki = rakipGucu - oyuncuMacGucu;
                        rakipGol = gucFarki >= 10 ? rastgele.Next(2, 5) : rastgele.Next(1, 4);
                        oyuncuGol = rastgele.Next(0, rakipGol);
                        durum = "MAĞLUBİYET";
                        zeminRenk = Color.FromArgb(255, 235, 238);
                        yaziRenk = Color.FromArgb(183, 28, 28);
                    }

                    evGol = mac.Ev.OyuncuMu ? oyuncuGol : rakipGol;
                    depGol = mac.Deplasman.OyuncuMu ? oyuncuGol : rakipGol;

                    string kisaSonuc = durum == "GALİBİYET" ? "G" : (durum == "BERABERLİK" ? "B" : "M");
                    string farkYazi = DegerYazi(moralFarki);
                    string skorMetni = $"{mac.Ev.Ad} {evGol} - {depGol} {mac.Deplasman.Ad}";
                    string sonucOzet = $"{skorMetni}  [{durum}]";

                    lstMacGecmisi.Items.Insert(0, $"H{oynananHafta}: {skorMetni} [{kisaSonuc}] ({oyuncuMacGucu} vs {rakipGucu})");

                    string altSatir;
                    if (oynananHafta < toplamHafta)
                    {
                        var sonraki = SiradakiRakip(oynananHafta + 1);
                        altSatir = $"Maç Gücü: {oyuncuMacGucu} ({oyuncuTakimi.Guc} {farkYazi}) vs {rakipGucu} • Sıradaki: {sonraki.Ad} ({sonraki.Guc})";
                    }
                    else
                    {
                        altSatir = $"Maç Gücü: {oyuncuMacGucu} ({oyuncuTakimi.Guc} {farkYazi}) vs {rakipGucu} • Sezon Tamamlandı";
                    }

                    pnlMacSonucu.BackColor = zeminRenk;
                    lblMacBaslik.ForeColor = yaziRenk;
                    lblMacBaslik.Text = $"{oynananHafta}. HAFTA MAÇ SONUCU";
                    lblMacSonucu.ForeColor = yaziRenk;
                    lblMacSonucu.Text = $"{sonucOzet}\n{altSatir}";
                }
                else
                {
                    int gucFarki = mac.Ev.Guc - mac.Deplasman.Guc;
                    evGol = Math.Max(0, Math.Min(5, rastgele.Next(0, 3) + (gucFarki >= 5 ? rastgele.Next(1, 3) : 0)));
                    depGol = Math.Max(0, Math.Min(5, rastgele.Next(0, 3) + (gucFarki <= -5 ? rastgele.Next(1, 3) : 0)));
                }

                MacIstatistigiIsle(mac.Ev, evGol, depGol);
                MacIstatistigiIsle(mac.Deplasman, depGol, evGol);
            }

            LigTablosunuGuncelle();
        }

        private void MacIstatistigiIsle(LigTakimi takim, int attigi, int yedigi)
        {
            takim.Oynanan++;
            takim.AtilanGol += attigi;
            takim.YenilenGol += yedigi;

            if (attigi > yedigi)
                takim.Galibiyet++;
            else if (attigi == yedigi)
                takim.Beraberlik++;
            else
                takim.Maglubiyet++;
        }

        private bool ErkenSampiyonlukGarantilendiMi(int oynananHafta)
        {
            int kalanHafta = toplamHafta - oynananHafta;
            if (kalanHafta <= 0)
                return false;

            int enYakinRakipPuan = ligTakimlari
                .Where(t => !t.OyuncuMu)
                .Max(t => t.Puan);

            int rakipMaksPuan = enYakinRakipPuan + (kalanHafta * 3);
            return oyuncuTakimi.Puan > rakipMaksPuan;
        }

        private int LigSiraPuaniHesapla(int finalSira)
        {
            // Tam lig ortası = (N + 1) / 2 -> 0 puan; her 1 sıra fark = +-50 puan
            return (ligTakimlari.Count + 1 - 2 * finalSira) * 25;
        }

        private List<LigTakimi> SiraliLigGetir()
        {
            return ligTakimlari
                .OrderByDescending(t => t.Puan)
                .ThenByDescending(t => t.Averaj)
                .ThenByDescending(t => t.AtilanGol)
                .ThenBy(t => t.Ad)
                .ToList();
        }

        private void LigTablosunuGuncelle()
        {
            var sirali = SiraliLigGetir();
            dgvLig.Rows.Clear();

            for (int i = 0; i < sirali.Count; i++)
            {
                var t = sirali[i];
                int rowIndex = dgvLig.Rows.Add(i + 1, t.Ad, t.Guc, t.Oynanan, t.Galibiyet, t.Beraberlik, t.Maglubiyet, t.Averaj, t.Puan);

                if (t.OyuncuMu)
                {
                    dgvLig.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(200, 230, 201);
                    dgvLig.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(27, 94, 32);
                    dgvLig.Rows[rowIndex].DefaultCellStyle.Font = kalinSatirFont;
                }
                else if (i == 0)
                {
                    dgvLig.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(245, 249, 245);
                }
            }

            dgvLig.ClearSelection();
        }

        private void OlaylariDosyadanYukle()
        {
            if (!File.Exists(olaylarDosyaYolu))
            {
                string[] varsayilanSatirlar = {
                    "Yıldız oyuncu sakatlandı!|Özel doktor tut|-20000|15|200|Dinlendir|0|-10|50|İğneyle oynat|-5000|-20|150",
                    "Sponsorluk teklifi geldi!|Büyük lansman yap|-15000|20|300|Anlaşmayı kabul et|25000|5|150|Reddet|0|-10|0",
                    "Derbi maçı öncesi prim bekleniyor!|Yüksek prim ver|-25000|25|350|Makul prim ver|-10000|10|150|Prim yok|0|-20|-50",
                    "Antrenman tesisleri eskidi!|Baştan yenile|-30000|20|300|Küçük bakım yap|-10000|5|100|Böyle devam et|0|-15|-50",
                    "Taraftar bilet fiyatlarına tepkili!|İndirim yap|-15000|20|200|Fiyatı koru|20000|-15|50|Kampanya düzenle|-5000|10|120",
                    "Genç oyuncu için transfer teklifi geldi!|Yüksek bedelle sat|40000|-15|100|Takımda tut|0|15|220|Kiralık gönder|15000|5|140",
                    "Yayıncı kuruluştan bonus ödemesi!|Kadroyu ödüllendir|10000|20|250|Kasaya aktar|30000|-5|150|Altyapıya yatır|5000|10|220",
                    "Altyapıdan yetenekli bir forvet çıktı!|A takıma al|-5000|15|220|Özel koç tut|-15000|20|300|U19'da bırak|0|-5|80",
                    "Yeni sezon forma satışı rekor kırdı!|Yeni seri üret|-10000|15|280|Stokla yetin|25000|10|180|Geliri prim yap|5000|25|230",
                    "Takım kaptanı basınla tartıştı!|Kaptanı savun|0|15|140|Para cezası ver|10000|-15|100|Özür dilettir|-5000|10|180",
                    "Yurt dışından hazırlık maçı teklifi var!|Kabul et|25000|-5|160|Lüks kamp yap|-10000|15|240|Reddet|0|5|60",
                    "Stadyum zemini ağır hasar gördü!|Tamamen yenile|-25000|15|260|Geçici onarım|-8000|-5|110|Dokunma|0|-20|-40",
                    "Federasyondan disiplin cezası riski!|İtiraz et|-10000|10|180|Cezayı öde|-15000|0|100|Yorum yapma|0|-15|20",
                    "Kupa maçında sürpriz galibiyet şansı!|As kadroyla çık|-10000|20|300|Rotasyon yap|10000|5|160|Gençlerle oyna|20000|-10|120",
                    "Başarılı analist rakip kulüpten teklif aldı!|Maaşını artır|-15000|15|240|Serbest bırak|15000|-15|60|Yeni uzman bul|-8000|5|150",
                    "Soyunma odasında iki oyuncu tartıştı!|Toplu barış yemeği|-10000|20|220|İkisini de kes|0|-15|80|Kaptanla çöz|0|10|170",
                    "Loca ve kombine yenileme dönemi başladı!|VIP paket sat|35000|5|180|İndirimli sat|20000|15|220|Standart devam|15000|5|140",
                    "Deplasman ulaşımı için uçak sorunu çıktı!|Özel uçak kirala|-20000|15|230|Otobüsle git|5000|-15|50|Erken yola çık|-5000|5|150",
                    "Yerel bir marka göğüs sponsoru olmak istiyor!|Peşin ödeme al|30000|5|170|Başarı primli yap|15000|10|260|Reddet|0|-5|0",
                    "Golcü oyuncu sözleşme zammı istiyor!|Zammı kabul et|-20000|20|280|Bonus ekle|-5000|10|190|Reddet|0|-20|30",
                    "Taraftar derneği sosyal sorumluluk istedi!|Büyük etkinlik yap|-10000|25|260|Forma bağışla|-5000|15|180|Katılma|0|-15|-30",
                    "Sezon ortası kısa kamp fırsatı doğdu!|Yurt dışı kamp|-20000|25|320|Tesislerde kal|0|5|140|İzin ver|5000|15|180",
                    "Sosyal medyada viral bir kulüp videosu!|Reklam ver|-5000|15|260|Ürün kampanyası|20000|10|210|Dokunma|0|10|130",
                    "Kulübün eski yıldızından jübile teklifi!|Büyük gece düzenle|15000|20|250|Basın toplantısı|-5000|10|160|Ertele|0|-10|20",
                    "Yedek kaleci forma şansı istiyor!|Kupada oynat|0|15|190|Satış listesine koy|15000|-10|100|Yedekte tut|0|-15|60"
                };
                File.WriteAllLines(olaylarDosyaYolu, varsayilanSatirlar, Encoding.UTF8);
            }

            foreach (var satir in File.ReadAllLines(olaylarDosyaYolu, Encoding.UTF8))
            {
                var parcalar = satir.Split('|');
                if (parcalar.Length == 13)
                {
                    olaylar.Add(new OyunOlayi
                    {
                        Baslik = parcalar[0],
                        Secenek1Metin = parcalar[1],
                        Butce1 = int.Parse(parcalar[2]),
                        Moral1 = int.Parse(parcalar[3]),
                        Puan1 = int.Parse(parcalar[4]),
                        Secenek2Metin = parcalar[5],
                        Butce2 = int.Parse(parcalar[6]),
                        Moral2 = int.Parse(parcalar[7]),
                        Puan2 = int.Parse(parcalar[8]),
                        Secenek3Metin = parcalar[9],
                        Butce3 = int.Parse(parcalar[10]),
                        Moral3 = int.Parse(parcalar[11]),
                        Puan3 = int.Parse(parcalar[12])
                    });
                }
            }
        }

        private void RastgeleOlayGoster()
        {
            if (olaylar.Count == 0)
            {
                MessageBox.Show("olaylar.txt dosyasında geçerli olay bulunamadı!");
                this.Close();
                return;
            }

            if (kalanOlaylar.Count == 0)
            {
                kalanOlaylar.AddRange(olaylar);
            }

            int secilenIndex = rastgele.Next(kalanOlaylar.Count);
            mevcutOlay = kalanOlaylar[secilenIndex];
            kalanOlaylar.RemoveAt(secilenIndex);

            lblOlayBaslik.Text = mevcutOlay.Baslik;
            btnSecenek1.Text = $"{mevcutOlay.Secenek1Metin}  (Bütçe: {DegerYazi(mevcutOlay.Butce1)} | Moral: {DegerYazi(mevcutOlay.Moral1)} | Puan: {DegerYazi(mevcutOlay.Puan1)})";
            btnSecenek2.Text = $"{mevcutOlay.Secenek2Metin}  (Bütçe: {DegerYazi(mevcutOlay.Butce2)} | Moral: {DegerYazi(mevcutOlay.Moral2)} | Puan: {DegerYazi(mevcutOlay.Puan2)})";
            btnSecenek3.Text = $"{mevcutOlay.Secenek3Metin}  (Bütçe: {DegerYazi(mevcutOlay.Butce3)} | Moral: {DegerYazi(mevcutOlay.Moral3)} | Puan: {DegerYazi(mevcutOlay.Puan3)})";
        }

        private string DegerYazi(int deger)
        {
            return deger > 0 ? $"+{deger:N0}" : $"{deger:N0}";
        }

        private void btnSecenek1_Click(object sender, EventArgs e)
        {
            KararUygula(mevcutOlay.Butce1, mevcutOlay.Moral1, mevcutOlay.Puan1);
        }

        private void btnSecenek2_Click(object sender, EventArgs e)
        {
            KararUygula(mevcutOlay.Butce2, mevcutOlay.Moral2, mevcutOlay.Puan2);
        }

        private void btnSecenek3_Click(object sender, EventArgs e)
        {
            KararUygula(mevcutOlay.Butce3, mevcutOlay.Moral3, mevcutOlay.Puan3);
        }

        private void KararUygula(int butceDegisim, int moralDegisim, int puanDegisim)
        {
            butce += butceDegisim;
            moral = Math.Max(0, Math.Min(100, moral + moralDegisim));
            puan += puanDegisim;

            int oynananHafta = mevcutHafta;
            HaftaninMaclariniOyna(oynananHafta);

            mevcutHafta++;
            ArayuzuGuncelle();

            if (butce <= 0 || moral <= 0)
            {
                OyunuBitir(false, true);
            }
            else if (ErkenSampiyonlukGarantilendiMi(oynananHafta))
            {
                OyunuBitir(true, false);
            }
            else if (mevcutHafta > toplamHafta)
            {
                OyunuBitir(false, false);
            }
            else
            {
                RastgeleOlayGoster();
            }
        }

        private void ArayuzuGuncelle()
        {
            int fark = MoralGucFarkiHesapla(moral);
            int macGucu = oyuncuTakimi.Guc + fark;

            lblBilgi.Text = $"Seviye: {seviye} | Hafta: {Math.Min(mevcutHafta, toplamHafta)}/{toplamHafta} | Bütçe: {butce:N0} ₺ | Puan: {puan}/{hedefPuan}";
            lblMoralEtiket.Text = $"Takım Morali: %{moral} (Eşik: {moralEsigi})";
            lblEsikBilgi.Text = $"Güç: {oyuncuTakimi.Guc} → Maç Gücü: {macGucu} ({DegerYazi(fark)})";
            progressBarMoral.Value = moral;
        }

        private void OyunuBitir(bool erkenSampiyon, bool iflasIstifa)
        {
            var sirali = SiraliLigGetir();
            int finalSira = sirali.IndexOf(oyuncuTakimi) + 1;
            int oynananToplamHafta = mevcutHafta - 1;

            int etkinlikPuani = puan;
            int ligSiraPuani = LigSiraPuaniHesapla(finalSira);
            int erkenSampiyonBonus = erkenSampiyon ? 250 : 0;

            puan += ligSiraPuani + erkenSampiyonBonus;

            string sonuc;
            if (iflasIstifa)
            {
                sonuc = "İflas / İstifa";
            }
            else if (erkenSampiyon)
            {
                sonuc = "Erken Şampiyon";
            }
            else
            {
                sonuc = puan >= hedefPuan ? "Kazandı" : "Hedef Tutmadı";
            }

            if (erkenSampiyon)
            {
                pnlMacSonucu.BackColor = Color.FromArgb(232, 245, 233);
                lblMacBaslik.ForeColor = Color.FromArgb(27, 94, 32);
                lblMacBaslik.Text = $"{oynananToplamHafta}. HAFTADA ERKEN ŞAMPİYONLUK!";
                lblMacSonucu.ForeColor = Color.FromArgb(27, 94, 32);
                lblMacSonucu.Text = $"{oyuncuTakimi.Ad} şampiyonluğu garantiledi!\nRakipler kalan {toplamHafta - oynananToplamHafta} haftada yetişemiyor (+250 Puan)";
            }

            btnSecenek1.Enabled = false;
            btnSecenek2.Enabled = false;
            btnSecenek3.Enabled = false;
            ArayuzuGuncelle();

            VeritabaniYardimcisi.SkorKaydet(seviye, puan, butce, oynananToplamHafta, sonuc);

            string erkenSatir = erkenSampiyon
                ? "Erken Şampiyonluk Bonusu: +250\n"
                : string.Empty;

            MessageBox.Show(
                $"Oyun Bitti!\n\n" +
                $"Sonuç: {sonuc}\n" +
                $"Oynanan Hafta: {oynananToplamHafta} / {toplamHafta}\n" +
                $"Lig Sıralaması: {finalSira} / {sirali.Count} ({oyuncuTakimi.Puan} Puan, AV: {oyuncuTakimi.Averaj})\n\n" +
                $"Etkinlik Puanı: {etkinlikPuani:N0}\n" +
                $"Lig Sırası Bonusu ({finalSira}. sıra): {DegerYazi(ligSiraPuani)}\n" +
                erkenSatir +
                $"Toplam Final Puanı: {puan:N0}\n" +
                $"Kalan Bütçe: {butce:N0} ₺",
                erkenSampiyon ? "Erken Şampiyonluk!" : "Sezon Özeti",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            this.Close();
        }
    }
}
