using System;
using System.Windows.Forms;

namespace MiniTakimYonetimi
{
    public partial class GirisFormu : Form
    {
        public GirisFormu()
        {
            InitializeComponent();
            VeritabaniYardimcisi.VeritabaniOlustur();
        }

        private void btnKayit_Click(object sender, EventArgs e)
        {
            string kullanici = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            if (string.IsNullOrEmpty(kullanici) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş olamaz!");
                return;
            }

            if (VeritabaniYardimcisi.KullaniciKayit(kullanici, sifre))
                MessageBox.Show("Kayıt başarılı! Giriş yapabilirsiniz.");
            else
                MessageBox.Show("Bu kullanıcı adı zaten alınmış.");
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;
            string takimAdi = txtTakimAdi.Text.Trim();

            // 1. Boş alan kontrolleri
            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre girin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(takimAdi))
            {
                MessageBox.Show("Lütfen bir takım adı girin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTakimAdi.Focus();
                return;
            }

            // 2. Gerçek lig takımı ismi kontrolü
            if (Oturum.YasakliTakimMi(takimAdi))
            {
                MessageBox.Show(
                    "Gerçek lig takımlarının isimlerini kullanamazsınız.\nLütfen farklı, kurgusal bir takım adı girin.",
                    "Geçersiz Takım Adı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtTakimAdi.Focus();
                txtTakimAdi.SelectAll();
                return;
            }

            // 3. SQLite üzerinden kullanıcı doğrulama (takım adı SQLite'a gönderilmez)
            int kullaniciId = VeritabaniYardimcisi.GirisYap(kullaniciAdi, sifre);
            if (kullaniciId <= 0)
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSifre.Clear();
                txtSifre.Focus();
                return;
            }

            // 4. Oturum bilgilerini belleğe al ve Ana Menü'yü aç
            Oturum.KullaniciId = kullaniciId;
            Oturum.KullaniciAdi = kullaniciAdi;
            Oturum.TakimAdi = takimAdi;

            this.Hide();
            using (AnaMenuFormu menu = new AnaMenuFormu())
            {
                menu.ShowDialog();
            }

            // 5. Çıkış yapıp giriş ekranına dönüldüğünde oturumu ve kutuları temizle
            Oturum.KullaniciId = 0;
            Oturum.KullaniciAdi = string.Empty;
            Oturum.TakimAdi = string.Empty;
            txtSifre.Clear();
            txtTakimAdi.Clear();
            this.Show();
        }

    }
}
