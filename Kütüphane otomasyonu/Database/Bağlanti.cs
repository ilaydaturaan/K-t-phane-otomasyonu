using MySql.Data.MySqlClient;

namespace Kutuphane_otomasyonu.Database
{
    public class Baglanti
    {
        private static string adres =
            "Server=localhost;Database=kutuphane_db;Uid=root;Pwd=;";

        public static MySqlConnection Baglan()
        {
            return new MySqlConnection(adres);
        }
    }
}