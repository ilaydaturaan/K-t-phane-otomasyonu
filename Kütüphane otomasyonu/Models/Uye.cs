using System;

namespace Kutuphane_otomasyonu.Models
{
    public class Uye
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Telefon { get; set; }
        public string Eposta { get; set; }
        public string Adres { get; set; }
        public DateTime KayitTarihi { get; set; }
    }
}