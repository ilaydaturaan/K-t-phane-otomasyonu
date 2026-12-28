using Kutuphane_otomasyonu.Models;

namespace Kutuphane_otomasyonu.Validators
{
    public class KategoriValidator
    {
        public bool KontrolEt(Kategori kategori, out string hata)
        {
            hata = string.Empty;

            if (kategori == null)
            {
                hata = "Kategori bilgileri boş olamaz.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(kategori.KategoriAdi))
            {
                hata = "Kategori adı boş bırakılamaz.";
                return false;
            }

            if (kategori.KategoriAdi.Trim().Length > 100)
            {
                hata = "Kategori adı en fazla 100 karakter olabilir.";
                return false;
            }

            if (!string.IsNullOrEmpty(kategori.Aciklama) && kategori.Aciklama.Trim().Length > 255)
            {
                hata = "Açıklama en fazla 255 karakter olabilir.";
                return false;
            }

            return true;
        }

        public bool GuncellemeKontrolEt(Kategori kategori, out string hata)
        {
            if (kategori == null || kategori.Id <= 0)
            {
                hata = "Geçerli bir kategori seçilmedi.";
                return false;
            }

            return KontrolEt(kategori, out hata);
        }

        public bool SilmeKontrolEt(int id, out string hata)
        {
            hata = string.Empty;
            if (id <= 0)
            {
                hata = "Geçerli bir kategori seçilmedi.";
                return false;
            }

            return true;
        }
    }
}
