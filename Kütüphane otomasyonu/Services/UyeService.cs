using System;
using System.Collections.Generic;
using Kutuphane_otomasyonu.Models;
using Kutuphane_otomasyonu.Repositories;

namespace Kutuphane_otomasyonu.Services
{
    public class UyeService
    {
        private UyeRepository repository = new UyeRepository();

        public List<Uye> UyeleriGetir()
        {
            return repository.UyeleriGetir();
        }

        public void UyeEkle(Uye uye)
        {
            if (uye == null)
                throw new Exception("Üye bilgileri boş olamaz.");

            if (string.IsNullOrWhiteSpace(uye.Ad))
                throw new Exception("Üye adı boş bırakılamaz.");

            if (string.IsNullOrWhiteSpace(uye.Soyad))
                throw new Exception("Üye soyadı boş bırakılamaz.");

            repository.UyeEkle(uye);
        }

        public void UyeGuncelle(Uye uye)
        {
            if (uye == null || uye.Id <= 0)
                throw new Exception("Geçerli üye seçilmedi.");

            repository.UyeGuncelle(uye);
        }

        public void UyeSil(int id)
        {
            if (id <= 0)
                throw new Exception("Geçerli üye seçilmedi.");

            repository.UyeSil(id);
        }
    }
}