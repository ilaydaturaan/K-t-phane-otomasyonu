using Kutuphane_otomasyonu.Models;
using Kütüphane_otomasyonu.Models;
using Kutuphane_otomasyonu.Repositories;
using System;
using System.Collections.Generic;

namespace Kutuphane_otomasyonu.Services
{
    public class KitapService
    {
        private KitapRepository repository = new KitapRepository();

        public List<Kitap> KitaplariGetir()
        {
            return repository.KitaplariGetir();
        }

        public void KitapEkle(Kitap kitap)
        {
            if (kitap == null)
                throw new Exception("Kitap bilgileri boş olamaz.");

            if (string.IsNullOrWhiteSpace(kitap.KitapAdi))
                throw new Exception("Kitap adı boş bırakılamaz.");

            if (kitap.StokAdedi < 0)
                throw new Exception("Stok adedi negatif olamaz.");

            repository.KitapEkle(kitap);
        }

        public void KitapGuncelle(Kitap kitap)
        {
            if (kitap == null || kitap.Id <= 0)
                throw new Exception("Geçerli kitap seçilmedi.");

            if (string.IsNullOrWhiteSpace(kitap.KitapAdi))
                throw new Exception("Kitap adı boş bırakılamaz.");

            repository.KitapGuncelle(kitap);
        }

        public void KitapSil(int id)
        {
            if (id <= 0)
                throw new Exception("Geçerli kitap seçilmedi.");

            repository.KitapSil(id);
        }
    }
}