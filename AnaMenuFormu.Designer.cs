namespace MiniTakimYonetimi
{
    partial class AnaMenuFormu
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem oyunToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem seviye1ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem seviye2ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem istatistiklerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem skorlarVeGrafikToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cikisToolStripMenuItem;

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblHosgeldin;

        private System.Windows.Forms.Panel pnlIcerik;
        private System.Windows.Forms.Label lblMenuBilgi;
        private System.Windows.Forms.Button btnSeviye1;
        private System.Windows.Forms.Button btnSeviye2;
        private System.Windows.Forms.Button btnSkorlar;
        private System.Windows.Forms.Button btnCikis;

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
            menuStrip1 = new System.Windows.Forms.MenuStrip();
            oyunToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            seviye1ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            seviye2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            istatistiklerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            skorlarVeGrafikToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            cikisToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            pnlUst = new System.Windows.Forms.Panel();
            lblHosgeldin = new System.Windows.Forms.Label();
            lblBaslik = new System.Windows.Forms.Label();
            pnlIcerik = new System.Windows.Forms.Panel();
            lblMenuBilgi = new System.Windows.Forms.Label();
            btnSeviye1 = new System.Windows.Forms.Button();
            btnSeviye2 = new System.Windows.Forms.Button();
            btnSkorlar = new System.Windows.Forms.Button();
            btnCikis = new System.Windows.Forms.Button();
            menuStrip1.SuspendLayout();
            pnlUst.SuspendLayout();
            pnlIcerik.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = System.Drawing.Color.White;
            menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { oyunToolStripMenuItem, istatistiklerToolStripMenuItem, cikisToolStripMenuItem });
            menuStrip1.Location = new System.Drawing.Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new System.Drawing.Size(560, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // oyunToolStripMenuItem
            // 
            oyunToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { seviye1ToolStripMenuItem, seviye2ToolStripMenuItem });
            oyunToolStripMenuItem.Name = "oyunToolStripMenuItem";
            oyunToolStripMenuItem.Size = new System.Drawing.Size(58, 24);
            oyunToolStripMenuItem.Text = "Oyun";
            // 
            // seviye1ToolStripMenuItem
            // 
            seviye1ToolStripMenuItem.Name = "seviye1ToolStripMenuItem";
            seviye1ToolStripMenuItem.Size = new System.Drawing.Size(210, 26);
            seviye1ToolStripMenuItem.Text = "Seviye 1 (Alt Lig)";
            seviye1ToolStripMenuItem.Click += seviye1ToolStripMenuItem_Click;
            // 
            // seviye2ToolStripMenuItem
            // 
            seviye2ToolStripMenuItem.Name = "seviye2ToolStripMenuItem";
            seviye2ToolStripMenuItem.Size = new System.Drawing.Size(210, 26);
            seviye2ToolStripMenuItem.Text = "Seviye 2 (Üst Lig)";
            seviye2ToolStripMenuItem.Click += seviye2ToolStripMenuItem_Click;
            // 
            // istatistiklerToolStripMenuItem
            // 
            istatistiklerToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { skorlarVeGrafikToolStripMenuItem });
            istatistiklerToolStripMenuItem.Name = "istatistiklerToolStripMenuItem";
            istatistiklerToolStripMenuItem.Size = new System.Drawing.Size(96, 24);
            istatistiklerToolStripMenuItem.Text = "İstatistikler";
            // 
            // skorlarVeGrafikToolStripMenuItem
            // 
            skorlarVeGrafikToolStripMenuItem.Name = "skorlarVeGrafikToolStripMenuItem";
            skorlarVeGrafikToolStripMenuItem.Size = new System.Drawing.Size(205, 26);
            skorlarVeGrafikToolStripMenuItem.Text = "Skorlar ve Grafik";
            skorlarVeGrafikToolStripMenuItem.Click += skorlarVeGrafikToolStripMenuItem_Click;
            // 
            // cikisToolStripMenuItem
            // 
            cikisToolStripMenuItem.Name = "cikisToolStripMenuItem";
            cikisToolStripMenuItem.Size = new System.Drawing.Size(55, 24);
            cikisToolStripMenuItem.Text = "Çıkış";
            cikisToolStripMenuItem.Click += cikisToolStripMenuItem_Click;
            // 
            // pnlUst
            // 
            pnlUst.BackColor = System.Drawing.Color.FromArgb(27, 94, 32);
            pnlUst.Controls.Add(lblHosgeldin);
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            pnlUst.Location = new System.Drawing.Point(0, 28);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new System.Drawing.Size(560, 90);
            pnlUst.TabIndex = 1;
            // 
            // lblBaslik
            // 
            lblBaslik.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblBaslik.ForeColor = System.Drawing.Color.White;
            lblBaslik.Location = new System.Drawing.Point(0, 14);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new System.Drawing.Size(560, 34);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "MİNİ TAKIM YÖNETİMİ";
            lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHosgeldin
            // 
            lblHosgeldin.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblHosgeldin.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblHosgeldin.ForeColor = System.Drawing.Color.FromArgb(200, 230, 201);
            lblHosgeldin.Location = new System.Drawing.Point(0, 50);
            lblHosgeldin.Name = "lblHosgeldin";
            lblHosgeldin.Size = new System.Drawing.Size(560, 26);
            lblHosgeldin.TabIndex = 1;
            lblHosgeldin.Text = "Hoş geldin!";
            lblHosgeldin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlIcerik
            // 
            pnlIcerik.Controls.Add(btnCikis);
            pnlIcerik.Controls.Add(btnSkorlar);
            pnlIcerik.Controls.Add(btnSeviye2);
            pnlIcerik.Controls.Add(btnSeviye1);
            pnlIcerik.Controls.Add(lblMenuBilgi);
            pnlIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlIcerik.Location = new System.Drawing.Point(0, 118);
            pnlIcerik.Name = "pnlIcerik";
            pnlIcerik.Size = new System.Drawing.Size(560, 312);
            pnlIcerik.TabIndex = 2;
            // 
            // lblMenuBilgi
            // 
            lblMenuBilgi.AutoSize = true;
            lblMenuBilgi.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblMenuBilgi.ForeColor = System.Drawing.Color.FromArgb(45, 55, 72);
            lblMenuBilgi.Location = new System.Drawing.Point(40, 22);
            lblMenuBilgi.Name = "lblMenuBilgi";
            lblMenuBilgi.Size = new System.Drawing.Size(172, 24);
            lblMenuBilgi.TabIndex = 0;
            lblMenuBilgi.Text = "Kariyer Modu Seçin";
            // 
            // btnSeviye1
            // 
            btnSeviye1.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            btnSeviye1.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSeviye1.FlatAppearance.BorderSize = 0;
            btnSeviye1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSeviye1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnSeviye1.ForeColor = System.Drawing.Color.White;
            btnSeviye1.Location = new System.Drawing.Point(40, 56);
            btnSeviye1.Name = "btnSeviye1";
            btnSeviye1.Size = new System.Drawing.Size(230, 95);
            btnSeviye1.TabIndex = 1;
            btnSeviye1.Text = "SEVİYE 1 - ALT LİG\r\n10 Hafta • 100.000 ₺ Bütçe\r\nHedef: 1.200 Puan";
            btnSeviye1.UseVisualStyleBackColor = false;
            btnSeviye1.Click += seviye1ToolStripMenuItem_Click;
            // 
            // btnSeviye2
            // 
            btnSeviye2.BackColor = System.Drawing.Color.FromArgb(21, 101, 192);
            btnSeviye2.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSeviye2.FlatAppearance.BorderSize = 0;
            btnSeviye2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSeviye2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnSeviye2.ForeColor = System.Drawing.Color.White;
            btnSeviye2.Location = new System.Drawing.Point(290, 56);
            btnSeviye2.Name = "btnSeviye2";
            btnSeviye2.Size = new System.Drawing.Size(230, 95);
            btnSeviye2.TabIndex = 2;
            btnSeviye2.Text = "SEVİYE 2 - ÜST LİG\r\n15 Hafta • 80.000 ₺ Bütçe\r\nHedef: 2.500 Puan";
            btnSeviye2.UseVisualStyleBackColor = false;
            btnSeviye2.Click += seviye2ToolStripMenuItem_Click;
            // 
            // btnSkorlar
            // 
            btnSkorlar.BackColor = System.Drawing.Color.FromArgb(55, 71, 79);
            btnSkorlar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSkorlar.FlatAppearance.BorderSize = 0;
            btnSkorlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSkorlar.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            btnSkorlar.ForeColor = System.Drawing.Color.White;
            btnSkorlar.Location = new System.Drawing.Point(40, 170);
            btnSkorlar.Name = "btnSkorlar";
            btnSkorlar.Size = new System.Drawing.Size(480, 48);
            btnSkorlar.TabIndex = 3;
            btnSkorlar.Text = "Skorlar ve Kariyer Grafiği";
            btnSkorlar.UseVisualStyleBackColor = false;
            btnSkorlar.Click += skorlarVeGrafikToolStripMenuItem_Click;
            // 
            // btnCikis
            // 
            btnCikis.BackColor = System.Drawing.Color.FromArgb(183, 28, 28);
            btnCikis.Cursor = System.Windows.Forms.Cursors.Hand;
            btnCikis.FlatAppearance.BorderSize = 0;
            btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCikis.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnCikis.ForeColor = System.Drawing.Color.White;
            btnCikis.Location = new System.Drawing.Point(40, 232);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new System.Drawing.Size(480, 42);
            btnCikis.TabIndex = 4;
            btnCikis.Text = "Çıkış Yap";
            btnCikis.UseVisualStyleBackColor = false;
            btnCikis.Click += cikisToolStripMenuItem_Click;
            // 
            // AnaMenuFormu
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            ClientSize = new System.Drawing.Size(560, 430);
            Controls.Add(pnlIcerik);
            Controls.Add(pnlUst);
            Controls.Add(menuStrip1);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "AnaMenuFormu";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Mini Takım Yönetimi - Ana Menü";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            pnlUst.ResumeLayout(false);
            pnlIcerik.ResumeLayout(false);
            pnlIcerik.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
