using Kutuphane_otomasyonu.Database;
using Kutuphane_otomasyonu.Models;
using Kütüphane_otomasyonu.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Kutuphane_otomasyonu.Repositories
{
    public class KitapRepository
    {
        // Kitapları listeleme
        public List<Kitap> KitaplariGetir()
        {
            List<Kitap> kitaplar = new List<Kitap>();

            using (MySqlConnection baglanti = Baglanti.Baglan())
            {
                baglanti.Open();

                string sorgu = "SELECT * FROM Kitaplar";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);

                MySqlDataReader okuyucu = komut.ExecuteReader();

                while (okuyucu.Read())
                {
                    Kitap kitap = new Kitap();

                    kitap.Id = Convert.ToInt32(okuyucu["Id"]);
                    kitap.KitapAdi = okuyucu["KitapAdi"].ToString();
                    kitap.Yazar = okuyucu["Yazar"].ToString();
                    kitap.KategoriId = Convert.ToInt32(okuyucu["KategoriId"]);
                    kitap.Yayinevi = okuyucu["Yayinevi"].ToString();
                    kitap.ISBN = okuyucu["ISBN"].ToString();
                    kitap.StokAdedi = Convert.ToInt32(okuyucu["StokAdedi"]);
                    kitap.EklenmeTarihi = Convert.ToDateTime(okuyucu["EklenmeTarihi"]);

                    kitaplar.Add(kitap);
                }
            }

            return kitaplar;
        }

        // Kitap ekleme
        public void KitapEkle(Kitap kitap)
        {
            using (MySqlConnection baglanti = Baglanti.Baglan())
            {
                baglanti.Open();

                string sorgu = @"INSERT INTO Kitaplar
                (KitapAdi, Yazar, KategoriId, Yayinevi, ISBN, StokAdedi)
                VALUES
                (@ad, @yazar, @kategori, @yayinevi, @isbn, @stok)";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@ad", kitap.KitapAdi);
                komut.Parameters.AddWithValue("@yazar", kitap.Yazar);
                komut.Parameters.AddWithValue("@kategori", kitap.KategoriId);
                komut.Parameters.AddWithValue("@yayinevi", kitap.Yayinevi);
                komut.Parameters.AddWithValue("@isbn", kitap.ISBN);
                komut.Parameters.AddWithValue("@stok", kitap.StokAdedi);

                komut.ExecuteNonQuery();
            }
        }

        // Kitap güncelleme
        public void KitapGuncelle(Kitap kitap)
        {
            using (MySqlConnection baglanti = Baglanti.Baglan())
            {
                baglanti.Open();

                string sorgu = @"UPDATE Kitaplar SET
                KitapAdi=@ad,
                Yazar=@yazar,
                KategoriId=@kategori,
                Yayinevi=@yayinevi,
                ISBN=@isbn,
                StokAdedi=@stok
                WHERE Id=@id";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@ad", kitap.KitapAdi);
                komut.Parameters.AddWithValue("@yazar", kitap.Yazar);
                komut.Parameters.AddWithValue("@kategori", kitap.KategoriId);
                komut.Parameters.AddWithValue("@yayinevi", kitap.Yayinevi);
                komut.Parameters.AddWithValue("@isbn", kitap.ISBN);
                komut.Parameters.AddWithValue("@stok", kitap.StokAdedi);
                komut.Parameters.AddWithValue("@id", kitap.Id);

                komut.ExecuteNonQuery();
            }
        }

        // Kitap silme
        public void KitapSil(int id)
        {
            using (MySqlConnection baglanti = Baglanti.Baglan())
            {
                baglanti.Open();

                string sorgu = "DELETE FROM Kitaplar WHERE Id=@id";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@id", id);

                komut.ExecuteNonQuery();
            }
        }
    }
}
