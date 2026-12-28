using Kutuphane_otomasyonu.Models;
using Kutuphane_otomasyonu.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Kütüphane_otomasyonu.Forms
{
    public partial class Uc_Raporlar : Form
    {
        private readonly KitapService _kitapService = new KitapService();
        private readonly UyeService _uyeService = new UyeService();
        private readonly OduncService _oduncService = new OduncService();
        private readonly KategoriService _kategoriService = new KategoriService();

        private List<Kitap> _kitaplar = new List<Kitap>();
        private List<Uye> _uyeler = new List<Uye>();
        private List<Odunc> _oduncler = new List<Odunc>();
        private Dictionary<int, string> _kategoriAdlari = new Dictionary<int, string>();

        public Uc_Raporlar()
        {
            InitializeComponent();
        }

        private void Uc_Raporlar_Load(object sender, EventArgs e)
        {
            if (DesignMode)
                return;

            GridBicimlendir(dgvGecikmisler);
            GridBicimlendir(dgvPopulerKitaplar);
            GridBicimlendir(dgvKategoriDagilim);
            RaporlariYukle(ilkYukleme: true);
        }

        private static void GridBicimlendir(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 38, 59);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 8.5F);
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(25, 38, 59);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }

        private void RaporlariYukle(bool ilkYukleme = false)
        {
            try
            {
                _kitaplar = _kitapService.KitaplariGetir();
                _uyeler = _uyeService.UyeleriGetir();
                _oduncler = _oduncService.OduncleriGetir();
                _kategoriAdlari = _kategoriService.KategorileriGetir()
                    .ToDictionary(k => k.Id, k => k.KategoriAdi ?? string.Empty);

                var kitapAdlari = _kitaplar.ToDictionary(k => k.Id, k => k.KitapAdi ?? string.Empty);
                var uyeAdlari = _uyeler.ToDictionary(u => u.Id, u => (u.Ad + " " + u.Soyad).Trim());

                var gecikmisler = _oduncler
                    .Where(o => !o.TeslimEdildi && o.SonTeslimTarihi.Date < DateTime.Today)
                    .OrderBy(o => o.SonTeslimTarihi)
                    .Select(o => new
                    {
                        Kitap = kitapAdlari.ContainsKey(o.KitapId) ? kitapAdlari[o.KitapId] : ("#" + o.KitapId),
                        Uye = uyeAdlari.ContainsKey(o.UyeId) ? uyeAdlari[o.UyeId] : ("#" + o.UyeId),
                        SonTeslim = o.SonTeslimTarihi.ToString("dd.MM.yyyy"),
                        GecikmeGun = (DateTime.Today - o.SonTeslimTarihi.Date).Days
                    })
                    .ToList();

                dgvGecikmisler.DataSource = gecikmisler;
                if (dgvGecikmisler.Columns["Uye"] != null)
                    dgvGecikmisler.Columns["Uye"].HeaderText = "Üye";
                if (dgvGecikmisler.Columns["SonTeslim"] != null)
                    dgvGecikmisler.Columns["SonTeslim"].HeaderText = "Son Teslim";
                if (dgvGecikmisler.Columns["GecikmeGun"] != null)
                    dgvGecikmisler.Columns["GecikmeGun"].HeaderText = "Gecikme (Gün)";

                var populer = _oduncler
                    .GroupBy(o => o.KitapId)
                    .Select(g => new
                    {
                        Kitap = kitapAdlari.ContainsKey(g.Key) ? kitapAdlari[g.Key] : ("#" + g.Key),
                        OduncSayisi = g.Count(),
                        AktifAdet = g.Count(x => !x.TeslimEdildi)
                    })
                    .OrderByDescending(x => x.OduncSayisi)
                    .Take(10)
                    .ToList();

                dgvPopulerKitaplar.DataSource = populer;
                if (dgvPopulerKitaplar.Columns["OduncSayisi"] != null)
                    dgvPopulerKitaplar.Columns["OduncSayisi"].HeaderText = "Ödünç Sayısı";
                if (dgvPopulerKitaplar.Columns["AktifAdet"] != null)
                    dgvPopulerKitaplar.Columns["AktifAdet"].HeaderText = "Şu An Ödünçte";

                var dagilim = _kitaplar
                    .GroupBy(k => _kategoriAdlari.ContainsKey(k.KategoriId) ? _kategoriAdlari[k.KategoriId] : "Kategorisiz")
                    .Select(g => new
                    {
                        Kategori = g.Key,
                        CesitSayisi = g.Count(),
                        ToplamStok = g.Sum(x => x.StokAdedi)
                    })
                    .OrderByDescending(x => x.CesitSayisi)
                    .ToList();

                dgvKategoriDagilim.DataSource = dagilim;
                if (dgvKategoriDagilim.Columns["CesitSayisi"] != null)
                    dgvKategoriDagilim.Columns["CesitSayisi"].HeaderText = "Kitap Çeşidi";
                if (dgvKategoriDagilim.Columns["ToplamStok"] != null)
                    dgvKategoriDagilim.Columns["ToplamStok"].HeaderText = "Toplam Stok";

                lblOzet.Text = string.Format("Toplam İşlem: {0}  |  Gecikmiş: {1}", _oduncler.Count, gecikmisler.Count);
                lblBilgi.Text = string.Format("Son güncelleme: {0:HH:mm:ss}", DateTime.Now);
            }
            catch (Exception ex)
            {
                lblBilgi.Text = "Veritabanı bağlantısı kurulamadı.";
                if (ilkYukleme)
                    MessageBox.Show("Raporlar yüklenirken veritabanına bağlanılamadı:\n" + ex.Message, "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Raporlar yenilenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            RaporlariYukle();
        }

        private void btnKitapCsv_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "Kitap Listesini CSV Olarak Kaydet";
                sfd.Filter = "CSV Dosyası (*.csv)|*.csv";
                sfd.FileName = "kitap_listesi_" + DateTime.Today.ToString("yyyyMMdd") + ".csv";

                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("ID;Kitap Adı;Yazar;Kategori;Yayınevi;ISBN;Stok Adedi;Eklenme Tarihi");
                    foreach (var k in _kitaplar)
                    {
                        string kat = _kategoriAdlari.ContainsKey(k.KategoriId) ? _kategoriAdlari[k.KategoriId] : string.Empty;
                        sb.AppendLine(string.Join(";",
                            k.Id,
                            CsvTemizle(k.KitapAdi),
                            CsvTemizle(k.Yazar),
                            CsvTemizle(kat),
                            CsvTemizle(k.Yayinevi),
                            CsvTemizle(k.ISBN),
                            k.StokAdedi,
                            k.EklenmeTarihi == DateTime.MinValue ? "" : k.EklenmeTarihi.ToString("dd.MM.yyyy HH:mm")));
                    }
                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    lblBilgi.Text = "Kitap listesi dışa aktarıldı.";
                    MessageBox.Show("Kitap listesi CSV olarak kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dışa aktarma hatası:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnOduncCsv_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "Ödünç Geçmişini CSV Olarak Kaydet";
                sfd.Filter = "CSV Dosyası (*.csv)|*.csv";
                sfd.FileName = "odunc_listesi_" + DateTime.Today.ToString("yyyyMMdd") + ".csv";

                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    var kitapAdlari = _kitaplar.ToDictionary(k => k.Id, k => k.KitapAdi ?? string.Empty);
                    var uyeAdlari = _uyeler.ToDictionary(u => u.Id, u => (u.Ad + " " + u.Soyad).Trim());

                    var sb = new StringBuilder();
                    sb.AppendLine("ID;Kitap;Üye;Ödünç Tarihi;Son Teslim Tarihi;İade Tarihi;Durum");
                    foreach (var o in _oduncler)
                    {
                        string kitap = kitapAdlari.ContainsKey(o.KitapId) ? kitapAdlari[o.KitapId] : ("#" + o.KitapId);
                        string uye = uyeAdlari.ContainsKey(o.UyeId) ? uyeAdlari[o.UyeId] : ("#" + o.UyeId);
                        string durum = o.TeslimEdildi
                            ? "İade Edildi"
                            : (o.SonTeslimTarihi.Date < DateTime.Today ? "Gecikti" : "Ödünçte");

                        sb.AppendLine(string.Join(";",
                            o.Id,
                            CsvTemizle(kitap),
                            CsvTemizle(uye),
                            o.OduncTarihi.ToString("dd.MM.yyyy"),
                            o.SonTeslimTarihi.ToString("dd.MM.yyyy"),
                            o.IadeTarihi.HasValue ? o.IadeTarihi.Value.ToString("dd.MM.yyyy") : "",
                            durum));
                    }
                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    lblBilgi.Text = "Ödünç listesi dışa aktarıldı.";
                    MessageBox.Show("Ödünç geçmişi CSV olarak kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dışa aktarma hatası:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static string CsvTemizle(string deger)
        {
            if (string.IsNullOrEmpty(deger))
                return string.Empty;
            string temiz = deger.Replace("\"", "\"\"").Replace("\r", " ").Replace("\n", " ");
            if (temiz.Contains(";") || temiz.Contains("\""))
                return "\"" + temiz + "\"";
            return temiz;
        }
    }
}
