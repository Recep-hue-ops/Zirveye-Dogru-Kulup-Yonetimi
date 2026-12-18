namespace MiniTakimYonetimi
{
    partial class OyunFormu
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblBilgi;

        private System.Windows.Forms.Panel pnlMoral;
        private System.Windows.Forms.Label lblMoralEtiket;
        private System.Windows.Forms.Label lblEsikBilgi;
        private System.Windows.Forms.ProgressBar progressBarMoral;

        private System.Windows.Forms.Panel pnlMacSonucu;
        private System.Windows.Forms.Label lblMacBaslik;
        private System.Windows.Forms.Label lblMacSonucu;

        private System.Windows.Forms.Panel pnlOlay;
        private System.Windows.Forms.Label lblKartBaslik;
        private System.Windows.Forms.Label lblOlayBaslik;

        private System.Windows.Forms.Label lblSecimBaslik;
        private System.Windows.Forms.Button btnSecenek1;
        private System.Windows.Forms.Button btnSecenek2;
        private System.Windows.Forms.Button btnSecenek3;

        private System.Windows.Forms.Label lblLigBaslik;
        private System.Windows.Forms.DataGridView dgvLig;
        private System.Windows.Forms.Label lblGecmisBaslik;
        private System.Windows.Forms.ListBox lstMacGecmisi;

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
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblBilgi = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlMoral = new System.Windows.Forms.Panel();
            this.lblEsikBilgi = new System.Windows.Forms.Label();
            this.progressBarMoral = new System.Windows.Forms.ProgressBar();
            this.lblMoralEtiket = new System.Windows.Forms.Label();
            this.pnlMacSonucu = new System.Windows.Forms.Panel();
            this.lblMacSonucu = new System.Windows.Forms.Label();
            this.lblMacBaslik = new System.Windows.Forms.Label();
            this.pnlOlay = new System.Windows.Forms.Panel();
            this.lblOlayBaslik = new System.Windows.Forms.Label();
            this.lblKartBaslik = new System.Windows.Forms.Label();
            this.lblSecimBaslik = new System.Windows.Forms.Label();
            this.btnSecenek1 = new System.Windows.Forms.Button();
            this.btnSecenek2 = new System.Windows.Forms.Button();
            this.btnSecenek3 = new System.Windows.Forms.Button();
            this.lblLigBaslik = new System.Windows.Forms.Label();
            this.dgvLig = new System.Windows.Forms.DataGridView();
            this.lblGecmisBaslik = new System.Windows.Forms.Label();
            this.lstMacGecmisi = new System.Windows.Forms.ListBox();
            this.pnlUst.SuspendLayout();
            this.pnlMoral.SuspendLayout();
            this.pnlMacSonucu.SuspendLayout();
            this.pnlOlay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLig)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(27, 94, 32);
            this.pnlUst.Controls.Add(this.lblBilgi);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(1080, 82);
            this.pnlUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(0, 10);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(1080, 32);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "MİNİ TAKIM YÖNETİMİ - KARİYER";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBilgi
            // 
            this.lblBilgi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBilgi.ForeColor = System.Drawing.Color.FromArgb(200, 230, 201);
            this.lblBilgi.Location = new System.Drawing.Point(0, 46);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(1080, 26);
            this.lblBilgi.TabIndex = 1;
            this.lblBilgi.Text = "Seviye: 1 | Hafta: 1/10 | Bütçe: 100.000 ₺ | Puan: 0/1200";
            this.lblBilgi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlMoral
            // 
            this.pnlMoral.BackColor = System.Drawing.Color.White;
            this.pnlMoral.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMoral.Controls.Add(this.lblEsikBilgi);
            this.pnlMoral.Controls.Add(this.progressBarMoral);
            this.pnlMoral.Controls.Add(this.lblMoralEtiket);
            this.pnlMoral.Location = new System.Drawing.Point(22, 96);
            this.pnlMoral.Name = "pnlMoral";
            this.pnlMoral.Size = new System.Drawing.Size(565, 58);
            this.pnlMoral.TabIndex = 1;
            // 
            // lblMoralEtiket
            // 
            this.lblMoralEtiket.AutoSize = true;
            this.lblMoralEtiket.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMoralEtiket.ForeColor = System.Drawing.Color.FromArgb(45, 55, 72);
            this.lblMoralEtiket.Location = new System.Drawing.Point(12, 8);
            this.lblMoralEtiket.Name = "lblMoralEtiket";
            this.lblMoralEtiket.Size = new System.Drawing.Size(210, 21);
            this.lblMoralEtiket.TabIndex = 0;
            this.lblMoralEtiket.Text = "Takım Morali: %75 (Eşik: 50)";
            // 
            // lblEsikBilgi
            // 
            this.lblEsikBilgi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEsikBilgi.ForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
            this.lblEsikBilgi.Location = new System.Drawing.Point(260, 8);
            this.lblEsikBilgi.Name = "lblEsikBilgi";
            this.lblEsikBilgi.Size = new System.Drawing.Size(292, 20);
            this.lblEsikBilgi.TabIndex = 2;
            this.lblEsikBilgi.Text = "Güç: 70 → Maç Gücü: 75 (+5)";
            this.lblEsikBilgi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // progressBarMoral
            // 
            this.progressBarMoral.Location = new System.Drawing.Point(12, 32);
            this.progressBarMoral.Name = "progressBarMoral";
            this.progressBarMoral.Size = new System.Drawing.Size(540, 16);
            this.progressBarMoral.TabIndex = 1;
            this.progressBarMoral.Value = 75;
            // 
            // pnlMacSonucu
            // 
            this.pnlMacSonucu.BackColor = System.Drawing.Color.White;
            this.pnlMacSonucu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMacSonucu.Controls.Add(this.lblMacSonucu);
            this.pnlMacSonucu.Controls.Add(this.lblMacBaslik);
            this.pnlMacSonucu.Location = new System.Drawing.Point(22, 166);
            this.pnlMacSonucu.Name = "pnlMacSonucu";
            this.pnlMacSonucu.Size = new System.Drawing.Size(565, 76);
            this.pnlMacSonucu.TabIndex = 2;
            // 
            // lblMacBaslik
            // 
            this.lblMacBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblMacBaslik.ForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
            this.lblMacBaslik.Location = new System.Drawing.Point(12, 6);
            this.lblMacBaslik.Name = "lblMacBaslik";
            this.lblMacBaslik.Size = new System.Drawing.Size(540, 20);
            this.lblMacBaslik.TabIndex = 0;
            this.lblMacBaslik.Text = "SON MAÇ SONUCU";
            this.lblMacBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMacSonucu
            // 
            this.lblMacSonucu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMacSonucu.ForeColor = System.Drawing.Color.FromArgb(45, 55, 72);
            this.lblMacSonucu.Location = new System.Drawing.Point(10, 26);
            this.lblMacSonucu.Name = "lblMacSonucu";
            this.lblMacSonucu.Size = new System.Drawing.Size(545, 44);
            this.lblMacSonucu.TabIndex = 1;
            this.lblMacSonucu.Text = "Maç bekleniyor...";
            this.lblMacSonucu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlOlay
            // 
            this.pnlOlay.BackColor = System.Drawing.Color.White;
            this.pnlOlay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOlay.Controls.Add(this.lblOlayBaslik);
            this.pnlOlay.Controls.Add(this.lblKartBaslik);
            this.pnlOlay.Location = new System.Drawing.Point(22, 254);
            this.pnlOlay.Name = "pnlOlay";
            this.pnlOlay.Size = new System.Drawing.Size(565, 124);
            this.pnlOlay.TabIndex = 3;
            // 
            // lblKartBaslik
            // 
            this.lblKartBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKartBaslik.ForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
            this.lblKartBaslik.Location = new System.Drawing.Point(12, 10);
            this.lblKartBaslik.Name = "lblKartBaslik";
            this.lblKartBaslik.Size = new System.Drawing.Size(540, 20);
            this.lblKartBaslik.TabIndex = 0;
            this.lblKartBaslik.Text = "HAFTALIK OLAY / KARAR";
            this.lblKartBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOlayBaslik
            // 
            this.lblOlayBaslik.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblOlayBaslik.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
            this.lblOlayBaslik.Location = new System.Drawing.Point(15, 34);
            this.lblOlayBaslik.Name = "lblOlayBaslik";
            this.lblOlayBaslik.Size = new System.Drawing.Size(535, 78);
            this.lblOlayBaslik.TabIndex = 1;
            this.lblOlayBaslik.Text = "Olay burada görünecek...";
            this.lblOlayBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSecimBaslik
            // 
            this.lblSecimBaslik.AutoSize = true;
            this.lblSecimBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSecimBaslik.ForeColor = System.Drawing.Color.FromArgb(45, 55, 72);
            this.lblSecimBaslik.Location = new System.Drawing.Point(22, 394);
            this.lblSecimBaslik.Name = "lblSecimBaslik";
            this.lblSecimBaslik.Size = new System.Drawing.Size(134, 21);
            this.lblSecimBaslik.TabIndex = 4;
            this.lblSecimBaslik.Text = "Ne yapacaksınız?";
            // 
            // btnSecenek1
            // 
            this.btnSecenek1.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnSecenek1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSecenek1.FlatAppearance.BorderSize = 0;
            this.btnSecenek1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSecenek1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSecenek1.ForeColor = System.Drawing.Color.White;
            this.btnSecenek1.Location = new System.Drawing.Point(22, 422);
            this.btnSecenek1.Name = "btnSecenek1";
            this.btnSecenek1.Size = new System.Drawing.Size(565, 58);
            this.btnSecenek1.TabIndex = 5;
            this.btnSecenek1.Text = "Seçenek 1";
            this.btnSecenek1.UseVisualStyleBackColor = false;
            this.btnSecenek1.Click += this.btnSecenek1_Click;
            // 
            // btnSecenek2
            // 
            this.btnSecenek2.BackColor = System.Drawing.Color.FromArgb(21, 101, 192);
            this.btnSecenek2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSecenek2.FlatAppearance.BorderSize = 0;
            this.btnSecenek2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSecenek2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSecenek2.ForeColor = System.Drawing.Color.White;
            this.btnSecenek2.Location = new System.Drawing.Point(22, 490);
            this.btnSecenek2.Name = "btnSecenek2";
            this.btnSecenek2.Size = new System.Drawing.Size(565, 58);
            this.btnSecenek2.TabIndex = 6;
            this.btnSecenek2.Text = "Seçenek 2";
            this.btnSecenek2.UseVisualStyleBackColor = false;
            this.btnSecenek2.Click += this.btnSecenek2_Click;
            // 
            // btnSecenek3
            // 
            this.btnSecenek3.BackColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.btnSecenek3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSecenek3.FlatAppearance.BorderSize = 0;
            this.btnSecenek3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSecenek3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSecenek3.ForeColor = System.Drawing.Color.White;
            this.btnSecenek3.Location = new System.Drawing.Point(22, 558);
            this.btnSecenek3.Name = "btnSecenek3";
            this.btnSecenek3.Size = new System.Drawing.Size(565, 58);
            this.btnSecenek3.TabIndex = 7;
            this.btnSecenek3.Text = "Seçenek 3";
            this.btnSecenek3.UseVisualStyleBackColor = false;
            this.btnSecenek3.Click += this.btnSecenek3_Click;
            // 
            // lblLigBaslik
            // 
            this.lblLigBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLigBaslik.ForeColor = System.Drawing.Color.FromArgb(45, 55, 72);
            this.lblLigBaslik.Location = new System.Drawing.Point(605, 94);
            this.lblLigBaslik.Name = "lblLigBaslik";
            this.lblLigBaslik.Size = new System.Drawing.Size(453, 22);
            this.lblLigBaslik.TabIndex = 8;
            this.lblLigBaslik.Text = "Puan Durumu";
            // 
            // dgvLig
            // 
            this.dgvLig.AllowUserToAddRows = false;
            this.dgvLig.AllowUserToDeleteRows = false;
            this.dgvLig.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLig.BackgroundColor = System.Drawing.Color.White;
            this.dgvLig.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvLig.Location = new System.Drawing.Point(605, 118);
            this.dgvLig.Name = "dgvLig";
            this.dgvLig.Size = new System.Drawing.Size(453, 384);
            this.dgvLig.TabIndex = 9;
            // 
            // lblGecmisBaslik
            // 
            this.lblGecmisBaslik.AutoSize = true;
            this.lblGecmisBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblGecmisBaslik.ForeColor = System.Drawing.Color.FromArgb(45, 55, 72);
            this.lblGecmisBaslik.Location = new System.Drawing.Point(605, 509);
            this.lblGecmisBaslik.Name = "lblGecmisBaslik";
            this.lblGecmisBaslik.Size = new System.Drawing.Size(102, 21);
            this.lblGecmisBaslik.TabIndex = 10;
            this.lblGecmisBaslik.Text = "Maç Geçmişi";
            // 
            // lstMacGecmisi
            // 
            this.lstMacGecmisi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstMacGecmisi.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lstMacGecmisi.FormattingEnabled = true;
            this.lstMacGecmisi.HorizontalScrollbar = true;
            this.lstMacGecmisi.IntegralHeight = false;
            this.lstMacGecmisi.ItemHeight = 19;
            this.lstMacGecmisi.Location = new System.Drawing.Point(605, 532);
            this.lstMacGecmisi.Name = "lstMacGecmisi";
            this.lstMacGecmisi.Size = new System.Drawing.Size(453, 84);
            this.lstMacGecmisi.TabIndex = 11;
            // 
            // OyunFormu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(1080, 646);
            this.Controls.Add(this.lstMacGecmisi);
            this.Controls.Add(this.lblGecmisBaslik);
            this.Controls.Add(this.dgvLig);
            this.Controls.Add(this.lblLigBaslik);
            this.Controls.Add(this.btnSecenek3);
            this.Controls.Add(this.btnSecenek2);
            this.Controls.Add(this.btnSecenek1);
            this.Controls.Add(this.lblSecimBaslik);
            this.Controls.Add(this.pnlOlay);
            this.Controls.Add(this.pnlMacSonucu);
            this.Controls.Add(this.pnlMoral);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "OyunFormu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mini Takım Yönetimi - Oyun";
            this.pnlUst.ResumeLayout(false);
            this.pnlMoral.ResumeLayout(false);
            this.pnlMoral.PerformLayout();
            this.pnlMacSonucu.ResumeLayout(false);
            this.pnlOlay.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLig)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
