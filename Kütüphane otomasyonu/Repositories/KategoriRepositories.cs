using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Kutuphane_otomasyonu.Models;
using Kutuphane_otomasyonu.Database;

namespace Kutuphane_otomasyonu.Repositories
{
    public class KategoriRepository
    {
        // Kategorileri listeleme
        public List<Kategori> KategorileriGetir()
        {
            List<Kategori> kategoriler = new List<Kategori>();

            using (MySqlConnection baglanti = Baglanti.Baglan())
            {
                baglanti.Open();

                string sorgu = "SELECT * FROM Kategoriler";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                MySqlDataReader okuyucu = komut.ExecuteReader();

                while (okuyucu.Read())
                {
                    Kategori kategori = new Kategori();

                    kategori.Id = Convert.ToInt32(okuyucu["Id"]);
                    kategori.KategoriAdi = okuyucu["KategoriAdi"].ToString();
                    kategori.Aciklama = okuyucu["Aciklama"].ToString();

                    kategoriler.Add(kategori);
                }
            }

            return kategoriler;
        }

        // Kategori ekleme
        public void KategoriEkle(Kategori kategori)
        {
            using (MySqlConnection baglanti = Baglanti.Baglan())
            {
                baglanti.Open();

                string sorgu = @"INSERT INTO Kategoriler
                (KategoriAdi, Aciklama)
                VALUES (@ad, @aciklama)";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@ad", kategori.KategoriAdi);
                komut.Parameters.AddWithValue("@aciklama", kategori.Aciklama);

                komut.ExecuteNonQuery();
            }
        }

        // Kategori silme
        public void KategoriSil(int id)
        {
            using (MySqlConnection baglanti = Baglanti.Baglan())
            {
                baglanti.Open();

                string sorgu = "DELETE FROM Kategoriler WHERE Id=@id";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@id", id);

                komut.ExecuteNonQuery();
            }
        }
    }
}
