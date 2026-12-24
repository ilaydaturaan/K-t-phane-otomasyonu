using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Kutuphane_otomasyonu.Models;
using Kutuphane_otomasyonu.Database;

namespace Kutuphane_otomasyonu.Repositories
{
    public class OduncRepository
    {
        // Ödünç işlemlerini listeleme
        public List<Odunc> OduncleriGetir()
        {
            List<Odunc> liste = new List<Odunc>();

            using (MySqlConnection baglanti = Baglanti.Baglan())
            {
                baglanti.Open();

                string sorgu = "SELECT * FROM OduncIslemleri";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                MySqlDataReader okuyucu = komut.ExecuteReader();

                while (okuyucu.Read())
                {
                    Odunc odunc = new Odunc();

                    odunc.Id = Convert.ToInt32(okuyucu["Id"]);
                    odunc.KitapId = Convert.ToInt32(okuyucu["KitapId"]);
                    odunc.UyeId = Convert.ToInt32(okuyucu["UyeId"]);
                    odunc.OduncTarihi = Convert.ToDateTime(okuyucu["OduncTarihi"]);
                    odunc.SonTeslimTarihi = Convert.ToDateTime(okuyucu["SonTeslimTarihi"]);

                    odunc.IadeTarihi = okuyucu["IadeTarihi"] == DBNull.Value
                        ? (DateTime?)null
                        : Convert.ToDateTime(okuyucu["IadeTarihi"]);

                    odunc.TeslimEdildi = Convert.ToBoolean(okuyucu["TeslimEdildi"]);

                    liste.Add(odunc);
                }
            }

            return liste;
        }

        // Kitap ödünç verme
        public void OduncVer(Odunc odunc)
        {
            using (MySqlConnection baglanti = Baglanti.Baglan())
            {
                baglanti.Open();

                MySqlTransaction islem = baglanti.BeginTransaction();

                try
                {
                    string stokSorgu = @"UPDATE Kitaplar
                    SET StokAdedi = StokAdedi - 1
                    WHERE Id = @kitapId AND StokAdedi > 0";

                    MySqlCommand stokKomut = new MySqlCommand(stokSorgu, baglanti, islem);
                    stokKomut.Parameters.AddWithValue("@kitapId", odunc.KitapId);

                    if (stokKomut.ExecuteNonQuery() == 0)
                    {
                        throw new Exception("Kitap bulunamadı veya stokta kitap yok.");
                    }

                    string sorgu = @"INSERT INTO OduncIslemleri
                    (KitapId, UyeId, OduncTarihi, SonTeslimTarihi, TeslimEdildi)
                    VALUES
                    (@kitap, @uye, @tarih, @sonTeslim, FALSE)";

                    MySqlCommand komut = new MySqlCommand(sorgu, baglanti, islem);

                    komut.Parameters.AddWithValue("@kitap", odunc.KitapId);
                    komut.Parameters.AddWithValue("@uye", odunc.UyeId);
                    komut.Parameters.AddWithValue("@tarih", odunc.OduncTarihi);
                    komut.Parameters.AddWithValue("@sonTeslim", odunc.SonTeslimTarihi);

                    komut.ExecuteNonQuery();

                    islem.Commit();
                }
                catch
                {
                    islem.Rollback();
                    throw;
                }
            }
        }

        // Kitap iade alma
        public void KitapIadeAl(int oduncId)
        {
            using (MySqlConnection baglanti = Baglanti.Baglan())
            {
                baglanti.Open();

                MySqlTransaction islem = baglanti.BeginTransaction();

                try
                {
                    string kitapSorgu = @"SELECT KitapId FROM OduncIslemleri
                    WHERE Id=@id AND TeslimEdildi=FALSE";

                    MySqlCommand kitapKomut = new MySqlCommand(kitapSorgu, baglanti, islem);
                    kitapKomut.Parameters.AddWithValue("@id", oduncId);

                    object sonuc = kitapKomut.ExecuteScalar();

                    if (sonuc == null)
                    {
                        throw new Exception("Ödünç işlemi bulunamadı veya kitap zaten iade edilmiş.");
                    }

                    int kitapId = Convert.ToInt32(sonuc);

                    string iadeSorgu = @"UPDATE OduncIslemleri
                    SET TeslimEdildi=TRUE, IadeTarihi=NOW()
                    WHERE Id=@id";

                    MySqlCommand iadeKomut = new MySqlCommand(iadeSorgu, baglanti, islem);
                    iadeKomut.Parameters.AddWithValue("@id", oduncId);
                    iadeKomut.ExecuteNonQuery();

                    string stokSorgu = @"UPDATE Kitaplar
                    SET StokAdedi=StokAdedi+1
                    WHERE Id=@kitapId";

                    MySqlCommand stokKomut = new MySqlCommand(stokSorgu, baglanti, islem);
                    stokKomut.Parameters.AddWithValue("@kitapId", kitapId);
                    stokKomut.ExecuteNonQuery();

                    islem.Commit();
                }
                catch
                {
                    islem.Rollback();
                    throw;
                }
            }
        }
    }
}