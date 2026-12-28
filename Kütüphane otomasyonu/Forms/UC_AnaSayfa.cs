using Kutuphane_otomasyonu.Services;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Kütüphane_otomasyonu.Forms
{
    public partial class UC_AnaSayfa : Form
    {
        private readonly KitapService _kitapService = new KitapService();
        private readonly UyeService _uyeService = new UyeService();
        private readonly OduncService _oduncService = new OduncService();
        private readonly KategoriService _kategoriService = new KategoriService();

        public UC_AnaSayfa()
        {
            InitializeComponent();
        }

        private void UC_AnaSayfa_Load(object sender, EventArgs e)
        {
            if (DesignMode)
                return;

            GridBicimlendir(dgvSonKitaplar);
            GridBicimlendir(dgvSonOdunc);
            OzetleriYukle();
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

        private void OzetleriYukle()
        {
            try
            {
                var kitaplar = _kitapService.KitaplariGetir();
                var uyeler = _uyeService.UyeleriGetir();
                var oduncler = _oduncService.OduncleriGetir();
                var kategoriler = _kategoriService.KategorileriGetir()
                    .ToDictionary(k => k.Id, k => k.KategoriAdi ?? string.Empty);

                var kitapAdlari = kitaplar.ToDictionary(k => k.Id, k => k.KitapAdi ?? string.Empty);
                var uyeAdlari = uyeler.ToDictionary(u => u.Id, u => (u.Ad + " " + u.Soyad).Trim());

                int aktifOdunc = oduncler.Count(o => !o.TeslimEdildi);
                int geciken = oduncler.Count(o => !o.TeslimEdildi && o.SonTeslimTarihi.Date < DateTime.Today);

                lblKitapSayi.Text = kitaplar.Count.ToString();
                lblUyeSayi.Text = uyeler.Count.ToString();
                lblOduncSayi.Text = aktifOdunc.ToString();
                lblGecikenSayi.Text = geciken.ToString();

                dgvSonKitaplar.DataSource = kitaplar
                    .OrderByDescending(k => k.Id)
                    .Take(10)
                    .Select(k => new
                    {
                        Kitap = k.KitapAdi,
                        Yazar = k.Yazar,
                        Kategori = kategoriler.ContainsKey(k.KategoriId) ? kategoriler[k.KategoriId] : "-",
                        Stok = k.StokAdedi
                    })
                    .ToList();

                dgvSonOdunc.DataSource = oduncler
                    .OrderByDescending(o => o.Id)
                    .Take(10)
                    .Select(o => new
                    {
                        Kitap = kitapAdlari.ContainsKey(o.KitapId) ? kitapAdlari[o.KitapId] : ("#" + o.KitapId),
                        Uye = uyeAdlari.ContainsKey(o.UyeId) ? uyeAdlari[o.UyeId] : ("#" + o.UyeId),
                        SonTeslim = o.SonTeslimTarihi.ToString("dd.MM.yyyy"),
                        Durum = o.TeslimEdildi
                            ? "İade Edildi"
                            : (o.SonTeslimTarihi.Date < DateTime.Today ? "Gecikti" : "Ödünçte")
                    })
                    .ToList();

                if (dgvSonOdunc.Columns["Uye"] != null)
                    dgvSonOdunc.Columns["Uye"].HeaderText = "Üye";
                if (dgvSonOdunc.Columns["SonTeslim"] != null)
                    dgvSonOdunc.Columns["SonTeslim"].HeaderText = "Son Teslim";

                dgvSonKitaplar.ClearSelection();
                dgvSonOdunc.ClearSelection();
            }
            catch (Exception ex)
            {
                lblheaderaçıklama.Text = "Veritabanına bağlanılamadı — Ayarlar bölümünden MySQL bağlantısını kontrol edin.";
                System.Diagnostics.Debug.WriteLine("UC_AnaSayfa yükleme hatası: " + ex.Message);
            }
        }
    }
}
