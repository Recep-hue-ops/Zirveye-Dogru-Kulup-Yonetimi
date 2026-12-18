using System;
using System.Windows.Forms;

namespace MiniTakimYonetimi
{
    public partial class AnaMenuFormu : Form
    {
        public AnaMenuFormu()
        {
            InitializeComponent();
            lblHosgeldin.Text = $"Hoş geldin, {Oturum.KullaniciAdi}!";
        }

        private void seviye1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OyunuAc(1);
        }

        private void seviye2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OyunuAc(2);
        }

        private void OyunuAc(int seviye)
        {
            OyunFormu oyun = new OyunFormu(seviye);
            this.Hide();
            oyun.ShowDialog();
            this.Show();
        }

        private void skorlarVeGrafikToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IstatistikFormu istatistik = new IstatistikFormu();
            istatistik.ShowDialog();
        }

        private void cikisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
