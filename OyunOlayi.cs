using System;
using System.Collections.Generic;
using System.Text;

namespace MiniTakimYonetimi
{
    internal class OyunOlayi
    {
        public string Baslik { get; set; } = string.Empty;

        public string Secenek1Metin { get; set; } = string.Empty;
        public int Butce1 { get; set; }
        public int Moral1 { get; set; }
        public int Puan1 { get; set; }

        public string Secenek2Metin { get; set; } = string.Empty;
        public int Butce2 { get; set; }
        public int Moral2 { get; set; }
        public int Puan2 { get; set; }

        public string Secenek3Metin { get; set; } = string.Empty;
        public int Butce3 { get; set; }
        public int Moral3 { get; set; }
        public int Puan3 { get; set; }
    }
}
