using System;
using System.Windows.Forms;

namespace Kütüphane_otomasyonu.Models
{
    public class Kitap
    {
        public int Id { get; set; }
        public string KitapAdi { get; set; }
        public string Yazar {  get; set; }
        public int KategoriId { get; set; }
        public string Yayinevi { get; set; }
        public string ISBN { get; set; }
        public int StokAdedi {  get; set; }
        public DateTime EklenmeTarihi { get; set; }
    }
}
