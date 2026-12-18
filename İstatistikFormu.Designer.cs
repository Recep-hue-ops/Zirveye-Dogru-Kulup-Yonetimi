namespace MiniTakimYonetimi
{
    partial class IstatistikFormu
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;

        private System.Windows.Forms.Button btnBenimSkorlar;
        private System.Windows.Forms.Button btnGenelLiderlik;

        private System.Windows.Forms.Panel pnlOyunSayisi;
        private System.Windows.Forms.Label lblOyunSayisiBaslik;
        private System.Windows.Forms.Label lblOyunSayisiDeger;

        private System.Windows.Forms.Panel pnlEnYuksek;
        private System.Windows.Forms.Label lblEnYuksekBaslik;
        private System.Windows.Forms.Label lblEnYuksekDeger;

        private System.Windows.Forms.Panel pnlOrtalama;
        private System.Windows.Forms.Label lblOrtalamaBaslik;
        private System.Windows.Forms.Label lblOrtalamaDeger;

        private System.Windows.Forms.Panel pnlKazanilan;
        private System.Windows.Forms.Label lblKazanilanBaslik;
        private System.Windows.Forms.Label lblKazanilanDeger;

        private System.Windows.Forms.Panel pnlGrafik;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSkor;

        private System.Windows.Forms.Label lblTabloBaslik;
        private System.Windows.Forms.DataGridView dgvSkorlar;

        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.Button btnDisaAktar;
        private System.Windows.Forms.Button btnKapat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.btnBenimSkorlar = new System.Windows.Forms.Button();
            this.btnGenelLiderlik = new System.Windows.Forms.Button();
            this.pnlOyunSayisi = new System.Windows.Forms.Panel();
            this.lblOyunSayisiDeger = new System.Windows.Forms.Label();
            this.lblOyunSayisiBaslik = new System.Windows.Forms.Label();
            this.pnlEnYuksek = new System.Windows.Forms.Panel();
            this.lblEnYuksekDeger = new System.Windows.Forms.Label();
            this.lblEnYuksekBaslik = new System.Windows.Forms.Label();
            this.pnlOrtalama = new System.Windows.Forms.Panel();
            this.lblOrtalamaDeger = new System.Windows.Forms.Label();
            this.lblOrtalamaBaslik = new System.Windows.Forms.Label();
            this.pnlKazanilan = new System.Windows.Forms.Panel();
            this.lblKazanilanDeger = new System.Windows.Forms.Label();
            this.lblKazanilanBaslik = new System.Windows.Forms.Label();
            this.pnlGrafik = new System.Windows.Forms.Panel();
            this.chartSkor = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblTabloBaslik = new System.Windows.Forms.Label();
            this.dgvSkorlar = new System.Windows.Forms.DataGridView();
            this.btnYenile = new System.Windows.Forms.Button();
            this.btnDisaAktar = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();
            this.pnlUst.SuspendLayout();
            this.pnlOyunSayisi.SuspendLayout();
            this.pnlEnYuksek.SuspendLayout();
            this.pnlOrtalama.SuspendLayout();
            this.pnlKazanilan.SuspendLayout();
            this.pnlGrafik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartSkor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSkorlar)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(27, 94, 32);
            this.pnlUst.Controls.Add(this.lblAltBaslik);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(920, 76);
            this.pnlUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(0, 10);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(920, 30);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "KARİYER İSTATİSTİKLERİ VE LİDERLİK";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(200, 230, 201);
            this.lblAltBaslik.Location = new System.Drawing.Point(0, 42);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(920, 24);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Oyuncu: -";
            this.lblAltBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnBenimSkorlar
            // 
            this.btnBenimSkorlar.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnBenimSkorlar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBenimSkorlar.FlatAppearance.BorderSize = 0;
            this.btnBenimSkorlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBenimSkorlar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBenimSkorlar.ForeColor = System.Drawing.Color.White;
            this.btnBenimSkorlar.Location = new System.Drawing.Point(25, 88);
            this.btnBenimSkorlar.Name = "btnBenimSkorlar";
            this.btnBenimSkorlar.Size = new System.Drawing.Size(210, 34);
            this.btnBenimSkorlar.TabIndex = 1;
            this.btnBenimSkorlar.Text = "Benim Skorlarım";
            this.btnBenimSkorlar.UseVisualStyleBackColor = false;
            this.btnBenimSkorlar.Click += this.btnBenimSkorlar_Click;
            // 
            // btnGenelLiderlik
            // 
            this.btnGenelLiderlik.BackColor = System.Drawing.Color.FromArgb(224, 230, 235);
            this.btnGenelLiderlik.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenelLiderlik.FlatAppearance.BorderSize = 0;
            this.btnGenelLiderlik.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenelLiderlik.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGenelLiderlik.ForeColor = System.Drawing.Color.FromArgb(45, 55, 72);
            this.btnGenelLiderlik.Location = new System.Drawing.Point(245, 88);
            this.btnGenelLiderlik.Name = "btnGenelLiderlik";
            this.btnGenelLiderlik.Size = new System.Drawing.Size(230, 34);
            this.btnGenelLiderlik.TabIndex = 2;
            this.btnGenelLiderlik.Text = "Genel Liderlik (Top 10)";
            this.btnGenelLiderlik.UseVisualStyleBackColor = false;
            this.btnGenelLiderlik.Click += this.btnGenelLiderlik_Click;
            // 
            // pnlOyunSayisi
            // 
            this.pnlOyunSayisi.BackColor = System.Drawing.Color.White;
            this.pnlOyunSayisi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOyunSayisi.Controls.Add(this.lblOyunSayisiDeger);
            this.pnlOyunSayisi.Controls.Add(this.lblOyunSayisiBaslik);
            this.pnlOyunSayisi.Location = new System.Drawing.Point(25, 134);
            this.pnlOyunSayisi.Name = "pnlOyunSayisi";
            this.pnlOyunSayisi.Size = new System.Drawing.Size(207, 66);
            this.pnlOyunSayisi.TabIndex = 3;
            // 
            // lblOyunSayisiBaslik
            // 
            this.lblOyunSayisiBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblOyunSayisiBaslik.ForeColor = System.Drawing.Color.FromArgb(90, 100, 110);
            this.lblOyunSayisiBaslik.Location = new System.Drawing.Point(0, 8);
            this.lblOyunSayisiBaslik.Name = "lblOyunSayisiBaslik";
            this.lblOyunSayisiBaslik.Size = new System.Drawing.Size(205, 18);
            this.lblOyunSayisiBaslik.TabIndex = 0;
            this.lblOyunSayisiBaslik.Text = "TOPLAM OYUN";
            this.lblOyunSayisiBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOyunSayisiDeger
            // 
            this.lblOyunSayisiDeger.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblOyunSayisiDeger.ForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
            this.lblOyunSayisiDeger.Location = new System.Drawing.Point(4, 28);
            this.lblOyunSayisiDeger.Name = "lblOyunSayisiDeger";
            this.lblOyunSayisiDeger.Size = new System.Drawing.Size(197, 30);
            this.lblOyunSayisiDeger.TabIndex = 1;
            this.lblOyunSayisiDeger.Text = "0";
            this.lblOyunSayisiDeger.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlEnYuksek
            // 
            this.pnlEnYuksek.BackColor = System.Drawing.Color.White;
            this.pnlEnYuksek.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEnYuksek.Controls.Add(this.lblEnYuksekDeger);
            this.pnlEnYuksek.Controls.Add(this.lblEnYuksekBaslik);
            this.pnlEnYuksek.Location = new System.Drawing.Point(246, 134);
            this.pnlEnYuksek.Name = "pnlEnYuksek";
            this.pnlEnYuksek.Size = new System.Drawing.Size(207, 66);
            this.pnlEnYuksek.TabIndex = 4;
            // 
            // lblEnYuksekBaslik
            // 
            this.lblEnYuksekBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEnYuksekBaslik.ForeColor = System.Drawing.Color.FromArgb(90, 100, 110);
            this.lblEnYuksekBaslik.Location = new System.Drawing.Point(0, 8);
            this.lblEnYuksekBaslik.Name = "lblEnYuksekBaslik";
            this.lblEnYuksekBaslik.Size = new System.Drawing.Size(205, 18);
            this.lblEnYuksekBaslik.TabIndex = 0;
            this.lblEnYuksekBaslik.Text = "EN YÜKSEK PUAN";
            this.lblEnYuksekBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblEnYuksekDeger
            // 
            this.lblEnYuksekDeger.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblEnYuksekDeger.ForeColor = System.Drawing.Color.FromArgb(21, 101, 192);
            this.lblEnYuksekDeger.Location = new System.Drawing.Point(4, 28);
            this.lblEnYuksekDeger.Name = "lblEnYuksekDeger";
            this.lblEnYuksekDeger.Size = new System.Drawing.Size(197, 30);
            this.lblEnYuksekDeger.TabIndex = 1;
            this.lblEnYuksekDeger.Text = "0";
            this.lblEnYuksekDeger.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlOrtalama
            // 
            this.pnlOrtalama.BackColor = System.Drawing.Color.White;
            this.pnlOrtalama.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOrtalama.Controls.Add(this.lblOrtalamaDeger);
            this.pnlOrtalama.Controls.Add(this.lblOrtalamaBaslik);
            this.pnlOrtalama.Location = new System.Drawing.Point(467, 134);
            this.pnlOrtalama.Name = "pnlOrtalama";
            this.pnlOrtalama.Size = new System.Drawing.Size(207, 66);
            this.pnlOrtalama.TabIndex = 5;
            // 
            // lblOrtalamaBaslik
            // 
            this.lblOrtalamaBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblOrtalamaBaslik.ForeColor = System.Drawing.Color.FromArgb(90, 100, 110);
            this.lblOrtalamaBaslik.Location = new System.Drawing.Point(0, 8);
            this.lblOrtalamaBaslik.Name = "lblOrtalamaBaslik";
            this.lblOrtalamaBaslik.Size = new System.Drawing.Size(205, 18);
            this.lblOrtalamaBaslik.TabIndex = 0;
            this.lblOrtalamaBaslik.Text = "ORTALAMA PUAN";
            this.lblOrtalamaBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOrtalamaDeger
            // 
            this.lblOrtalamaDeger.AutoEllipsis = true;
            this.lblOrtalamaDeger.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblOrtalamaDeger.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblOrtalamaDeger.Location = new System.Drawing.Point(4, 28);
            this.lblOrtalamaDeger.Name = "lblOrtalamaDeger";
            this.lblOrtalamaDeger.Size = new System.Drawing.Size(197, 30);
            this.lblOrtalamaDeger.TabIndex = 1;
            this.lblOrtalamaDeger.Text = "0";
            this.lblOrtalamaDeger.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlKazanilan
            // 
            this.pnlKazanilan.BackColor = System.Drawing.Color.White;
            this.pnlKazanilan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKazanilan.Controls.Add(this.lblKazanilanDeger);
            this.pnlKazanilan.Controls.Add(this.lblKazanilanBaslik);
            this.pnlKazanilan.Location = new System.Drawing.Point(688, 134);
            this.pnlKazanilan.Name = "pnlKazanilan";
            this.pnlKazanilan.Size = new System.Drawing.Size(207, 66);
            this.pnlKazanilan.TabIndex = 6;
            // 
            // lblKazanilanBaslik
            // 
            this.lblKazanilanBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKazanilanBaslik.ForeColor = System.Drawing.Color.FromArgb(90, 100, 110);
            this.lblKazanilanBaslik.Location = new System.Drawing.Point(0, 8);
            this.lblKazanilanBaslik.Name = "lblKazanilanBaslik";
            this.lblKazanilanBaslik.Size = new System.Drawing.Size(205, 18);
            this.lblKazanilanBaslik.TabIndex = 0;
            this.lblKazanilanBaslik.Text = "KAZANILAN SEZON";
            this.lblKazanilanBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblKazanilanDeger
            // 
            this.lblKazanilanDeger.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblKazanilanDeger.ForeColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.lblKazanilanDeger.Location = new System.Drawing.Point(4, 28);
            this.lblKazanilanDeger.Name = "lblKazanilanDeger";
            this.lblKazanilanDeger.Size = new System.Drawing.Size(197, 30);
            this.lblKazanilanDeger.TabIndex = 1;
            this.lblKazanilanDeger.Text = "0";
            this.lblKazanilanDeger.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlGrafik
            // 
            this.pnlGrafik.BackColor = System.Drawing.Color.White;
            this.pnlGrafik.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlGrafik.Controls.Add(this.chartSkor);
            this.pnlGrafik.Location = new System.Drawing.Point(25, 212);
            this.pnlGrafik.Name = "pnlGrafik";
            this.pnlGrafik.Size = new System.Drawing.Size(870, 190);
            this.pnlGrafik.TabIndex = 7;
            // 
            // chartSkor
            // 
            this.chartSkor.BackColor = System.Drawing.Color.White;
            chartArea1.Name = "ChartArea1";
            this.chartSkor.ChartAreas.Add(chartArea1);
            this.chartSkor.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "Legend1";
            this.chartSkor.Legends.Add(legend1);
            this.chartSkor.Location = new System.Drawing.Point(0, 0);
            this.chartSkor.Name = "chartSkor";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Final Puanı";
            this.chartSkor.Series.Add(series1);
            this.chartSkor.Size = new System.Drawing.Size(868, 188);
            this.chartSkor.TabIndex = 0;
            this.chartSkor.Text = "chartSkor";
            // 
            // lblTabloBaslik
            // 
            this.lblTabloBaslik.AutoSize = true;
            this.lblTabloBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTabloBaslik.ForeColor = System.Drawing.Color.FromArgb(45, 55, 72);
            this.lblTabloBaslik.Location = new System.Drawing.Point(25, 412);
            this.lblTabloBaslik.Name = "lblTabloBaslik";
            this.lblTabloBaslik.Size = new System.Drawing.Size(188, 23);
            this.lblTabloBaslik.TabIndex = 8;
            this.lblTabloBaslik.Text = "Kayıtlı Kariyer Geçmişi";
            // 
            // dgvSkorlar
            // 
            this.dgvSkorlar.AllowUserToAddRows = false;
            this.dgvSkorlar.AllowUserToDeleteRows = false;
            this.dgvSkorlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSkorlar.BackgroundColor = System.Drawing.Color.White;
            this.dgvSkorlar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvSkorlar.Location = new System.Drawing.Point(25, 437);
            this.dgvSkorlar.Name = "dgvSkorlar";
            this.dgvSkorlar.Size = new System.Drawing.Size(870, 180);
            this.dgvSkorlar.TabIndex = 9;
            this.dgvSkorlar.DataBindingComplete += this.dgvSkorlar_DataBindingComplete;
            // 
            // btnYenile
            // 
            this.btnYenile.BackColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.btnYenile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYenile.FlatAppearance.BorderSize = 0;
            this.btnYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYenile.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnYenile.ForeColor = System.Drawing.Color.White;
            this.btnYenile.Location = new System.Drawing.Point(25, 628);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(150, 38);
            this.btnYenile.TabIndex = 10;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.UseVisualStyleBackColor = false;
            this.btnYenile.Click += this.btnYenile_Click;
            // 
            // btnDisaAktar
            // 
            this.btnDisaAktar.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnDisaAktar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDisaAktar.FlatAppearance.BorderSize = 0;
            this.btnDisaAktar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisaAktar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDisaAktar.ForeColor = System.Drawing.Color.White;
            this.btnDisaAktar.Location = new System.Drawing.Point(187, 628);
            this.btnDisaAktar.Name = "btnDisaAktar";
            this.btnDisaAktar.Size = new System.Drawing.Size(210, 38);
            this.btnDisaAktar.TabIndex = 11;
            this.btnDisaAktar.Text = "CSV Olarak Dışa Aktar";
            this.btnDisaAktar.UseVisualStyleBackColor = false;
            this.btnDisaAktar.Click += this.btnDisaAktar_Click;
            // 
            // btnKapat
            // 
            this.btnKapat.BackColor = System.Drawing.Color.FromArgb(183, 28, 28);
            this.btnKapat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKapat.FlatAppearance.BorderSize = 0;
            this.btnKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKapat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnKapat.ForeColor = System.Drawing.Color.White;
            this.btnKapat.Location = new System.Drawing.Point(745, 628);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(150, 38);
            this.btnKapat.TabIndex = 12;
            this.btnKapat.Text = "Kapat";
            this.btnKapat.UseVisualStyleBackColor = false;
            this.btnKapat.Click += this.btnKapat_Click;
            // 
            // IstatistikFormu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(920, 680);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.btnDisaAktar);
            this.Controls.Add(this.btnYenile);
            this.Controls.Add(this.dgvSkorlar);
            this.Controls.Add(this.lblTabloBaslik);
            this.Controls.Add(this.pnlGrafik);
            this.Controls.Add(this.pnlKazanilan);
            this.Controls.Add(this.pnlOrtalama);
            this.Controls.Add(this.pnlEnYuksek);
            this.Controls.Add(this.pnlOyunSayisi);
            this.Controls.Add(this.btnGenelLiderlik);
            this.Controls.Add(this.btnBenimSkorlar);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "IstatistikFormu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mini Takım Yönetimi - İstatistikler ve Liderlik";
            this.pnlUst.ResumeLayout(false);
            this.pnlOyunSayisi.ResumeLayout(false);
            this.pnlEnYuksek.ResumeLayout(false);
            this.pnlOrtalama.ResumeLayout(false);
            this.pnlKazanilan.ResumeLayout(false);
            this.pnlGrafik.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartSkor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSkorlar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
