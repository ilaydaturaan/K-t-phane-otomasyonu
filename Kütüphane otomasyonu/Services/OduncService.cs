using System;
using System.Collections.Generic;
using Kutuphane_otomasyonu.Models;
using Kutuphane_otomasyonu.Repositories;

namespace Kutuphane_otomasyonu.Services
{
    public class OduncService
    {
        private OduncRepository repository = new OduncRepository();

        public List<Odunc> OduncleriGetir()
        {
            return repository.OduncleriGetir();
        }

        public void OduncVer(Odunc odunc)
        {
            if (odunc == null)
                throw new Exception("Ödünç bilgileri boş olamaz.");

            if (odunc.KitapId <= 0)
                throw new Exception("Kitap seçilmelidir.");

            if (odunc.UyeId <= 0)
                throw new Exception("Üye seçilmelidir.");

            if (odunc.SonTeslimTarihi <= odunc.OduncTarihi)
                throw new Exception("Son teslim tarihi ödünç tarihinden sonra olmalıdır.");

            repository.OduncVer(odunc);
        }

        public void KitapIadeAl(int oduncId)
        {
            if (oduncId <= 0)
                throw new Exception("Geçerli ödünç işlemi seçilmedi.");

            repository.KitapIadeAl(oduncId);
        }
    }
}