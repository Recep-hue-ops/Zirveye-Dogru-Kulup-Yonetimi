using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static MiniTakimYonetimi.VeritabaniYardimcisi;

namespace MiniTakimYonetimi
{
    public partial class IstatistikFormu : Form
    {
        private List<KariyerKaydi> skorlar = new List<KariyerKaydi>();
        private List<LiderlikKaydi> liderlik = new List<LiderlikKaydi>();
        private bool genelMod = false;

        private Font normalKartDegerFont = new Font("Segoe UI", 14F, FontStyle.Bold);
        private Font kucukKartDegerFont = new Font("Segoe UI", 11F, FontStyle.Bold);
        private Font kalinTabloFont = new Font("Segoe UI", 9F, FontStyle.Bold);

        public IstatistikFormu()
        {
            InitializeComponent();
            string oyuncu = string.IsNullOrWhiteSpace(Oturum.KullaniciAdi) ? "-" : Oturum.KullaniciAdi;
            lblAltBaslik.Text = $"Oyuncu: {oyuncu}";
            TabloyuHazirla();
            VerileriYukle();
        }

        private void TabloyuHazirla()
        {
            dgvSkorlar.RowHeadersVisible = false;
            dgvSkorlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSkorlar.MultiSelect = false;
            dgvSkorlar.ReadOnly = true;
            dgvSkorlar.EnableHeadersVisualStyles = false;
            dgvSkorlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSkorlar.ColumnHeadersHeight = 30;
            dgvSkorlar.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(27, 94, 32);
            dgvSkorlar.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSkorlar.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvSkorlar.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSkorlar.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvSkorlar.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 230, 201);
            dgvSkorlar.DefaultCellStyle.SelectionForeColor = Color.FromArgb(27, 94, 32);
            dgvSkorlar.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSkorlar.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 249, 245);
            dgvSkorlar.GridColor = Color.FromArgb(220, 226, 230);
        }

        private void ModButonlariniGuncelle()
        {
            Color aktifArka = Color.FromArgb(46, 125, 50);
            Color aktifYazi = Color.White;
            Color pasifArka = Color.FromArgb(224, 230, 235);
            Color pasifYazi = Color.FromArgb(45, 55, 72);

            btnBenimSkorlar.BackColor = genelMod ? pasifArka : aktifArka;
            btnBenimSkorlar.ForeColor = genelMod ? pasifYazi : aktifYazi;
            btnGenelLiderlik.BackColor = genelMod ? aktifArka : pasifArka;
            btnGenelLiderlik.ForeColor = genelMod ? aktifYazi : pasifYazi;
        }

        private void VerileriYukle()
        {
            ModButonlariniGuncelle();

            if (genelMod)
            {
                liderlik = VeritabaniYardimcisi.GenelLiderlikTablosuGetir(10);

                lblOyunSayisiBaslik.Text = "LİSTEDEKİ KAYIT";
                lblEnYuksekBaslik.Text = "EN YÜKSEK SKOR";
                lblOrtalamaBaslik.Text = "LİDER OYUNCU";
                lblKazanilanBaslik.Text = "SENİN EN İYİ SIRAN";

                if (liderlik.Count > 0)
                {
                    string liderAd = liderlik[0].KullaniciAdi;
                    lblOyunSayisiDeger.Text = liderlik.Count.ToString();
                    lblEnYuksekDeger.Text = liderlik.Max(k => k.FinalPuani).ToString("N0");
                    lblOrtalamaDeger.Font = liderAd.Length > 11 ? kucukKartDegerFont : normalKartDegerFont;
                    lblOrtalamaDeger.Text = liderAd;

                    var kendiIlk = liderlik.FirstOrDefault(k =>
                        string.Equals(k.KullaniciAdi, Oturum.KullaniciAdi, StringComparison.OrdinalIgnoreCase));
                    lblKazanilanDeger.Text = kendiIlk != null ? $"#{kendiIlk.Sira}" : "-";
                }
                else
                {
                    lblOyunSayisiDeger.Text = "0";
                    lblEnYuksekDeger.Text = "0";
                    lblOrtalamaDeger.Font = normalKartDegerFont;
                    lblOrtalamaDeger.Text = "-";
                    lblKazanilanDeger.Text = "-";
                }

                lblTabloBaslik.Text = "Genel Liderlik Tablosu (Tüm Kullanıcılar - Top 10)";
                dgvSkorlar.DataSource = null;
                dgvSkorlar.DataSource = liderlik;
            }
            else
            {
                skorlar = VeritabaniYardimcisi.KullaniciSkorlariniGetir(Oturum.KullaniciId);

                lblOyunSayisiBaslik.Text = "TOPLAM OYUN";
                lblEnYuksekBaslik.Text = "EN YÜKSEK PUAN";
                lblOrtalamaBaslik.Text = "ORTALAMA PUAN";
                lblKazanilanBaslik.Text = "KAZANILAN SEZON";
                lblOrtalamaDeger.Font = normalKartDegerFont;

                if (skorlar.Count > 0)
                {
                    lblOyunSayisiDeger.Text = skorlar.Count.ToString();
                    lblEnYuksekDeger.Text = skorlar.Max(k => k.FinalPuani).ToString("N0");
                    lblOrtalamaDeger.Text = skorlar.Average(k => k.FinalPuani).ToString("N0");
                    lblKazanilanDeger.Text = skorlar.Count(k => k.Sonuc == "Kazandı" || k.Sonuc == "Erken Şampiyon").ToString();
                }
                else
                {
                    lblOyunSayisiDeger.Text = "0";
                    lblEnYuksekDeger.Text = "0";
                    lblOrtalamaDeger.Text = "0";
                    lblKazanilanDeger.Text = "0";
                }

                lblTabloBaslik.Text = "Kayıtlı Kariyer Geçmişi";
                dgvSkorlar.DataSource = null;
                dgvSkorlar.DataSource = skorlar;
            }

            SutunBasliklariniAyarla();
            TabloRenkleriniUygula();
            GrafigiGuncelle();
        }

        private void SutunBasliklariniAyarla()
        {
            var colSira = dgvSkorlar.Columns["Sira"];
            if (colSira != null)
            {
                colSira.HeaderText = "#";
                colSira.FillWeight = 36;
            }

            var colOyuncu = dgvSkorlar.Columns["KullaniciAdi"];
            if (colOyuncu != null)
            {
                colOyuncu.HeaderText = "Oyuncu";
                colOyuncu.FillWeight = 110;
            }

            var colId = dgvSkorlar.Columns["Id"];
            if (colId != null)
            {
                colId.HeaderText = "No";
                colId.FillWeight = 45;
            }

            var colSeviye = dgvSkorlar.Columns["Seviye"];
            if (colSeviye != null)
            {
                colSeviye.HeaderText = "Seviye";
                colSeviye.FillWeight = 55;
            }

            var colPuan = dgvSkorlar.Columns["FinalPuani"];
            if (colPuan != null)
            {
                colPuan.HeaderText = "Final Puanı";
                colPuan.DefaultCellStyle.Format = "N0";
                colPuan.FillWeight = 85;
            }

            var colButce = dgvSkorlar.Columns["KalanButce"];
            if (colButce != null)
            {
                colButce.HeaderText = "Kalan Bütçe (₺)";
                colButce.DefaultCellStyle.Format = "N0";
                colButce.FillWeight = 105;
            }

            var colHafta = dgvSkorlar.Columns["OynananHafta"];
            if (colHafta != null)
            {
                colHafta.HeaderText = "Hafta";
                colHafta.FillWeight = 55;
            }

            var colSonuc = dgvSkorlar.Columns["Sonuc"];
            if (colSonuc != null)
            {
                colSonuc.HeaderText = "Sonuç";
                colSonuc.FillWeight = 110;
            }

            var colTarih = dgvSkorlar.Columns["Tarih"];
            if (colTarih != null)
            {
                colTarih.HeaderText = "Tarih";
                colTarih.FillWeight = 120;
            }
        }

        private void TabloRenkleriniUygula()
        {
            if (genelMod)
            {
                foreach (DataGridViewRow row in dgvSkorlar.Rows)
                {
                    if (row.DataBoundItem is LiderlikKaydi kayit)
                    {
                        bool kendiMi = string.Equals(kayit.KullaniciAdi, Oturum.KullaniciAdi, StringComparison.OrdinalIgnoreCase);
                        if (kendiMi)
                        {
                            row.DefaultCellStyle.BackColor = Color.FromArgb(200, 230, 201);
                            row.DefaultCellStyle.ForeColor = Color.FromArgb(27, 94, 32);
                            row.DefaultCellStyle.Font = kalinTabloFont;
                        }
                        else if (kayit.Sira == 1)
                        {
                            row.DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 225);
                            row.DefaultCellStyle.ForeColor = Color.FromArgb(140, 80, 0);
                            row.DefaultCellStyle.Font = kalinTabloFont;
                        }
                    }
                }
            }

            dgvSkorlar.ClearSelection();
        }

        private void dgvSkorlar_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            TabloRenkleriniUygula();
        }

        private void GrafigiGuncelle()
        {
            chartSkor.Series.Clear();
            chartSkor.Titles.Clear();

            if (chartSkor.ChartAreas.Count == 0)
            {
                chartSkor.ChartAreas.Add(new ChartArea("ChartArea1"));
            }

            if (chartSkor.Legends.Count == 0)
            {
                chartSkor.Legends.Add(new Legend("Legend1"));
            }

            ChartArea alan = chartSkor.ChartAreas[0];
            alan.BackColor = Color.White;
            alan.AxisX.MajorGrid.Enabled = false;
            alan.AxisY.MajorGrid.LineColor = Color.FromArgb(225, 230, 235);
            alan.AxisX.Title = genelMod ? "Sıra ve Oyuncu" : "Oynanan Kariyerler";
            alan.AxisY.Title = "Final Puanı";
            alan.AxisX.TitleFont = new Font("Segoe UI", 9F, FontStyle.Bold);
            alan.AxisY.TitleFont = new Font("Segoe UI", 9F, FontStyle.Bold);
            alan.AxisX.LabelStyle.Font = new Font("Segoe UI", 8F);
            alan.AxisY.LabelStyle.Font = new Font("Segoe UI", 8.5F);
            alan.AxisX.Interval = 1;

            Legend legend = chartSkor.Legends[0];
            legend.Docking = Docking.Bottom;
            legend.Alignment = StringAlignment.Center;
            legend.Font = new Font("Segoe UI", 9F);

            Title baslik = new Title(
                genelMod ? "Genel Liderlik Tablosu - Top 10 (Mavi: Sen | Altın: #1)" : "Kariyer Puan Gelişimi");
            baslik.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            baslik.ForeColor = Color.FromArgb(45, 55, 72);
            chartSkor.Titles.Add(baslik);

            Series seri = new Series("Final Puanı")
            {
                ChartArea = alan.Name,
                Legend = legend.Name,
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(46, 125, 50),
                IsValueShownAsLabel = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                LabelForeColor = Color.FromArgb(33, 37, 41)
            };
            seri["PointWidth"] = "0.55";

            if (genelMod)
            {
                foreach (var k in liderlik)
                {
                    string ad = string.IsNullOrWhiteSpace(k.KullaniciAdi) ? "-" : k.KullaniciAdi;
                    string kisaAd = ad.Length > 10 ? ad.Substring(0, 9) + "." : ad;
                    int noktaIndex = seri.Points.AddXY($"#{k.Sira}\n{kisaAd}", k.FinalPuani);

                    bool kendiMi = string.Equals(k.KullaniciAdi, Oturum.KullaniciAdi, StringComparison.OrdinalIgnoreCase);
                    if (kendiMi)
                    {
                        seri.Points[noktaIndex].Color = Color.FromArgb(21, 101, 192);
                    }
                    else if (k.Sira == 1)
                    {
                        seri.Points[noktaIndex].Color = Color.FromArgb(230, 162, 0);
                    }
                }
            }
            else
            {
                for (int i = 0; i < skorlar.Count; i++)
                {
                    seri.Points.AddXY($"Oyun {i + 1}", skorlar[i].FinalPuani);
                }
            }

            chartSkor.Series.Add(seri);
        }

        private void btnBenimSkorlar_Click(object sender, EventArgs e)
        {
            if (genelMod)
            {
                genelMod = false;
                VerileriYukle();
            }
        }

        private void btnGenelLiderlik_Click(object sender, EventArgs e)
        {
            if (!genelMod)
            {
                genelMod = true;
                VerileriYukle();
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            VerileriYukle();
        }

        private void btnDisaAktar_Click(object sender, EventArgs e)
        {
            bool bosMu = genelMod ? liderlik.Count == 0 : skorlar.Count == 0;
            if (bosMu)
            {
                MessageBox.Show("Dışa aktarılacak kayıt bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV Dosyası (*.csv)|*.csv";
                sfd.Title = genelMod ? "Genel Liderlik Tablosunu Dışa Aktar" : "Kariyer Skorlarını Dışa Aktar";
                sfd.FileName = genelMod
                    ? $"genel_liderlik_{DateTime.Now:yyyyMMdd_HHmm}.csv"
                    : $"kariyer_skorlari_{DateTime.Now:yyyyMMdd_HHmm}.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        StringBuilder sb = new StringBuilder();
                        if (genelMod)
                        {
                            sb.AppendLine("Sıra;Oyuncu;Seviye;Final Puanı;Kalan Bütçe;Oynanan Hafta;Sonuç;Tarih");
                            foreach (var k in liderlik)
                            {
                                string temizAd = (k.KullaniciAdi ?? string.Empty).Replace(";", " ");
                                string temizSonuc = (k.Sonuc ?? string.Empty).Replace(";", " ");
                                sb.AppendLine($"{k.Sira};{temizAd};{k.Seviye};{k.FinalPuani};{k.KalanButce};{k.OynananHafta};{temizSonuc};{k.Tarih}");
                            }
                        }
                        else
                        {
                            sb.AppendLine("No;Seviye;Final Puanı;Kalan Bütçe;Oynanan Hafta;Sonuç;Tarih");
                            foreach (var k in skorlar)
                            {
                                string temizSonuc = (k.Sonuc ?? string.Empty).Replace(";", " ");
                                sb.AppendLine($"{k.Id};{k.Seviye};{k.FinalPuani};{k.KalanButce};{k.OynananHafta};{temizSonuc};{k.Tarih}");
                            }
                        }

                        File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                        MessageBox.Show("Veriler CSV dosyasına başarıyla kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Dosya kaydedilirken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
