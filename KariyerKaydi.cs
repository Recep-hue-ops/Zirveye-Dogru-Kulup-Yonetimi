using System;
using System.Collections.Generic;
using System.Text;

namespace MiniTakimYonetimi
{
    public class KariyerKaydi
    {
        public int Id { get; set; }
        public int Seviye { get; set; }
        public int FinalPuani { get; set; }
        public int KalanButce { get; set; }
        public int OynananHafta { get; set; }
        public string Sonuc { get; set; } = string.Empty;
        public string Tarih { get; set; } = string.Empty;
    }
}
