using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Kutuphane_otomasyonu.Models;
using Kutuphane_otomasyonu.Database;

namespace Kutuphane_otomasyonu.Repositories
{
    public class UyeRepository
    {
        // Üyeleri listeleme
        public List<Uye> UyeleriGetir()
        {
            List<Uye> uyeler = new List<Uye>();

            using (MySqlConnection baglanti = Baglanti.Baglan())
            {
                baglanti.Open();

                string sorgu = "SELECT * FROM Uyeler";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                MySqlDataReader okuyucu = komut.ExecuteReader();

                while (okuyucu.Read())
                {
                    Uye uye = new Uye();

                    uye.Id = Convert.ToInt32(okuyucu["Id"]);
                    uye.Ad = okuyucu["Ad"].ToString();
                    uye.Soyad = okuyucu["Soyad"].ToString();
                    uye.Telefon = okuyucu["Telefon"].ToString();
                    uye.Eposta = okuyucu["Eposta"].ToString();
                    uye.Adres = okuyucu["Adres"].ToString();
                    uye.KayitTarihi = Convert.ToDateTime(okuyucu["KayitTarihi"]);

                    uyeler.Add(uye);
                }
            }

            return uyeler;
        }

        // Üye ekleme
        public void UyeEkle(Uye uye)
        {
            using (MySqlConnection baglanti = Baglanti.Baglan())
            {
                baglanti.Open();

                string sorgu = @"INSERT INTO Uyeler
                (Ad, Soyad, Telefon, Eposta, Adres)
                VALUES
                (@ad, @soyad, @telefon, @eposta, @adres)";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@ad", uye.Ad);
                komut.Parameters.AddWithValue("@soyad", uye.Soyad);
                komut.Parameters.AddWithValue("@telefon", uye.Telefon);
                komut.Parameters.AddWithValue("@eposta", uye.Eposta);
                komut.Parameters.AddWithValue("@adres", uye.Adres);

                komut.ExecuteNonQuery();
            }
        }

        // Üye güncelleme
        public void UyeGuncelle(Uye uye)
        {
            using (MySqlConnection baglanti = Baglanti.Baglan())
            {
                baglanti.Open();

                string sorgu = @"UPDATE Uyeler SET
                Ad=@ad, Soyad=@soyad, Telefon=@telefon,
                Eposta=@eposta, Adres=@adres
                WHERE Id=@id";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@ad", uye.Ad);
                komut.Parameters.AddWithValue("@soyad", uye.Soyad);
                komut.Parameters.AddWithValue("@telefon", uye.Telefon);
                komut.Parameters.AddWithValue("@eposta", uye.Eposta);
                komut.Parameters.AddWithValue("@adres", uye.Adres);
                komut.Parameters.AddWithValue("@id", uye.Id);

                komut.ExecuteNonQuery();
            }
        }

        // Üye silme
        public void UyeSil(int id)
        {
            using (MySqlConnection baglanti = Baglanti.Baglan())
            {
                baglanti.Open();

                string sorgu = "DELETE FROM Uyeler WHERE Id=@id";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@id", id);

                komut.ExecuteNonQuery();
            }
        }
    }
}