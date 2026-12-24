using System;
using System.Collections.Generic;
using Kutuphane_otomasyonu.Models;
using Kutuphane_otomasyonu.Repositories;

namespace Kutuphane_otomasyonu.Services
{
    public class KategoriService
    {
        private KategoriRepository repository = new KategoriRepository();

        public List<Kategori> KategorileriGetir()
        {
            return repository.KategorileriGetir();
        }

        public void KategoriEkle(Kategori kategori)
        {
            if (kategori == null)
                throw new Exception("Kategori bilgileri boş olamaz.");

            if (string.IsNullOrWhiteSpace(kategori.KategoriAdi))
                throw new Exception("Kategori adı boş bırakılamaz.");

            repository.KategoriEkle(kategori);
        }

        public void KategoriSil(int id)
        {
            if (id <= 0)
                throw new Exception("Geçerli kategori seçilmedi.");

            repository.KategoriSil(id);
        }
    }
}