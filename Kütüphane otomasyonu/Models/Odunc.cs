using System;

namespace Kutuphane_otomasyonu.Models
{
    public class Odunc
    {
        public int Id { get; set; }
        public int KitapId { get; set; }
        public int UyeId { get; set; }
        public DateTime OduncTarihi { get; set; }
        public DateTime SonTeslimTarihi { get; set; }
        public DateTime? IadeTarihi { get; set; }
        public bool TeslimEdildi { get; set; }
    }
}