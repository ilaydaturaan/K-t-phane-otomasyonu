using Kutuphane_otomasyonu.Models;
using Kutuphane_otomasyonu.Services;
using Kutuphane_otomasyonu.Validators;
using Kütüphane_otomasyonu.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Kütüphane_otomasyonu
{
    public partial class UC_OduncIslemleri : Form
    {
        private readonly OduncService _oduncService = new OduncService();
        private readonly OduncValidator _oduncValidator = new OduncValidator();
        private readonly KitapService _kitapService = new KitapService();
        private readonly UyeService _uyeService = new UyeService();

        private List<Odunc> _tumOduncler = new List<Odunc>();
        private Dictionary<int, string> _kitapAdlari = new Dictionary<int, string>();
        private Dictionary<int, string> _uyeAdlari = new Dictionary<int, string>();
        private int _seciliOduncId = 0;
        private bool _seciliTeslimEdildi = false;
        private bool _yukleniyor = false;

        public UC_OduncIslemleri()
        {
            InitializeComponent();
        }

        private void UC_OduncIslemleri_Load(object sender, EventArgs e)
        {
            if (DesignMode)
                return;

            GridBicimlendir();
            dtpOduncTarihi.Value = DateTime.Today;
            dtpSonTeslimTarihi.Value = DateTime.Today.AddDays(14);
            cmbFiltre.SelectedIndex = 0;
            VerileriYukle(ilkYukleme: true);
        }

        private void GridBicimlendir()
        {
            dgvOduncler.EnableHeadersVisualStyles = false;
            dgvOduncler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 38, 59);
            dgvOduncler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvOduncler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvOduncler.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvOduncler.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            dgvOduncler.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvOduncler.DefaultCellStyle.SelectionForeColor = Color.FromArgb(25, 38, 59);
            dgvOduncler.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }

        private void VerileriYukle(bool ilkYukleme = false)
        {
            try
            {
                _yukleniyor = true;

                List<Kitap> kitaplar = _kitapService.KitaplariGetir();
                List<Uye> uyeler = _uyeService.UyeleriGetir();
                _tumOduncler = _oduncService.OduncleriGetir();

                _kitapAdlari = kitaplar.ToDictionary(k => k.Id, k => k.KitapAdi ?? string.Empty);
                _uyeAdlari = uyeler.ToDictionary(u => u.Id, u => (u.Ad + " " + u.Soyad).Trim());

                var kitapSecimListesi = kitaplar
                    .Where(k => k.StokAdedi > 0)
                    .Select(k => new { k.Id, Gorunum = string.Format("{0} — {1} (Stok: {2})", k.KitapAdi, k.Yazar, k.StokAdedi) })
                    .ToList();

                cmbKitap.DataSource = null;
                cmbKitap.DisplayMember = "Gorunum";
                cmbKitap.ValueMember = "Id";
                cmbKitap.DataSource = kitapSecimListesi;

                var uyeSecimListesi = uyeler
                    .Select(u => new { u.Id, Gorunum = (u.Ad + " " + u.Soyad).Trim() })
                    .ToList();

                cmbUye.DataSource = null;
                cmbUye.DisplayMember = "Gorunum";
                cmbUye.ValueMember = "Id";
                cmbUye.DataSource = uyeSecimListesi;

                int aktif = _tumOduncler.Count(o => !o.TeslimEdildi);
                int geciken = _tumOduncler.Count(o => !o.TeslimEdildi && o.SonTeslimTarihi.Date < DateTime.Today);
                lblOzet.Text = string.Format("Aktif Ödünç: {0}  |  Geciken: {1}", aktif, geciken);

                ListeyiFiltrele();
            }
            catch (Exception ex)
            {
                lblSecili.Text = "Veritabanı bağlantısı kurulamadı.";
                if (ilkYukleme)
                {
                    MessageBox.Show("MySQL veritabanına bağlanılamadı:\n" + ex.Message, "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Ödünç kayıtları yüklenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                _yukleniyor = false;
            }
        }

        private void ListeyiFiltrele()
        {
            string filtre = cmbFiltre.SelectedItem != null ? cmbFiltre.SelectedItem.ToString() : "Tümü";
            string arama = (txtAra.Text ?? string.Empty).Trim().ToLowerInvariant();

            IEnumerable<Odunc> sorgu = _tumOduncler;

            if (filtre == "Aktif Ödünçler")
                sorgu = sorgu.Where(o => !o.TeslimEdildi);
            else if (filtre == "Gecikmişler")
                sorgu = sorgu.Where(o => !o.TeslimEdildi && o.SonTeslimTarihi.Date < DateTime.Today);
            else if (filtre == "İade Edilenler")
                sorgu = sorgu.Where(o => o.TeslimEdildi);

            var gorunum = sorgu.Select(o =>
            {
                string kitapAdi = _kitapAdlari.ContainsKey(o.KitapId) ? _kitapAdlari[o.KitapId] : ("#" + o.KitapId);
                string uyeAdi = _uyeAdlari.ContainsKey(o.UyeId) ? _uyeAdlari[o.UyeId] : ("#" + o.UyeId);
                bool gecikti = !o.TeslimEdildi && o.SonTeslimTarihi.Date < DateTime.Today;
                int gecikmeGunu = gecikti ? (DateTime.Today - o.SonTeslimTarihi.Date).Days : 0;

                return new
                {
                    o.Id,
                    Kitap = kitapAdi,
                    Uye = uyeAdi,
                    o.OduncTarihi,
                    o.SonTeslimTarihi,
                    o.IadeTarihi,
                    Durum = o.TeslimEdildi
                        ? "İade Edildi"
                        : (gecikti ? string.Format("Gecikti ({0} gün)", gecikmeGunu) : "Ödünçte"),
                    o.TeslimEdildi
                };
            });

            if (!string.IsNullOrEmpty(arama))
            {
                gorunum = gorunum.Where(x =>
                    (x.Kitap ?? string.Empty).ToLowerInvariant().Contains(arama) ||
                    (x.Uye ?? string.Empty).ToLowerInvariant().Contains(arama));
            }

            var liste = gorunum.ToList();

            bool eski = _yukleniyor;
            _yukleniyor = true;
            try
            {
                dgvOduncler.DataSource = null;
                dgvOduncler.DataSource = liste;
                KolonlariAyarla();
                dgvOduncler.ClearSelection();
                _seciliOduncId = 0;
                _seciliTeslimEdildi = false;
                lblSecili.Text = "İade almak veya silmek için sağdaki tablodan bir ödünç kaydı seçin.";
            }
            finally
            {
                _yukleniyor = eski;
            }
        }

        private void KolonlariAyarla()
        {
            if (dgvOduncler.Columns["Id"] != null)
            {
                dgvOduncler.Columns["Id"].HeaderText = "ID";
                dgvOduncler.Columns["Id"].FillWeight = 40;
            }
            if (dgvOduncler.Columns["Kitap"] != null)
            {
                dgvOduncler.Columns["Kitap"].HeaderText = "Kitap";
                dgvOduncler.Columns["Kitap"].FillWeight = 150;
            }
            if (dgvOduncler.Columns["Uye"] != null)
            {
                dgvOduncler.Columns["Uye"].HeaderText = "Üye";
                dgvOduncler.Columns["Uye"].FillWeight = 125;
            }
            if (dgvOduncler.Columns["OduncTarihi"] != null)
            {
                dgvOduncler.Columns["OduncTarihi"].HeaderText = "Ödünç Tarihi";
                dgvOduncler.Columns["OduncTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy";
                dgvOduncler.Columns["OduncTarihi"].FillWeight = 90;
            }
            if (dgvOduncler.Columns["SonTeslimTarihi"] != null)
            {
                dgvOduncler.Columns["SonTeslimTarihi"].HeaderText = "Son Teslim";
                dgvOduncler.Columns["SonTeslimTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy";
                dgvOduncler.Columns["SonTeslimTarihi"].FillWeight = 90;
            }
            if (dgvOduncler.Columns["IadeTarihi"] != null)
            {
                dgvOduncler.Columns["IadeTarihi"].HeaderText = "İade Tarihi";
                dgvOduncler.Columns["IadeTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy";
                dgvOduncler.Columns["IadeTarihi"].FillWeight = 90;
            }
            if (dgvOduncler.Columns["Durum"] != null)
            {
                dgvOduncler.Columns["Durum"].HeaderText = "Durum";
                dgvOduncler.Columns["Durum"].FillWeight = 105;
            }
            if (dgvOduncler.Columns["TeslimEdildi"] != null)
            {
                dgvOduncler.Columns["TeslimEdildi"].Visible = false;
            }
        }

        private void btnOduncVer_Click(object sender, EventArgs e)
        {
            int kitapId = cmbKitap.SelectedValue is int kId ? kId : 0;
            int uyeId = cmbUye.SelectedValue is int uId ? uId : 0;

            Odunc odunc = new Odunc
            {
                KitapId = kitapId,
                UyeId = uyeId,
                OduncTarihi = dtpOduncTarihi.Value.Date,
                SonTeslimTarihi = dtpSonTeslimTarihi.Value.Date,
                TeslimEdildi = false
            };

            if (!_oduncValidator.KontrolEt(odunc, out string hata))
            {
                MessageBox.Show(hata, "Eksik veya Hatalı Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _oduncService.OduncVer(odunc);
                VerileriYukle();
                MessageBox.Show("Kitap başarıyla ödünç verildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ödünç verme sırasında hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIadeAl_Click(object sender, EventArgs e)
        {
            if (_seciliOduncId <= 0)
            {
                MessageBox.Show("Lütfen iade almak için tablodan bir kayıt seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (_seciliTeslimEdildi)
            {
                MessageBox.Show("Bu kitap zaten iade edilmiş.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                _oduncService.KitapIadeAl(_seciliOduncId);
                VerileriYukle();
                MessageBox.Show("Kitap iade alındı ve stok güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("İade alınırken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliOduncId <= 0)
            {
                MessageBox.Show("Lütfen silmek için tablodan bir kayıt seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult onay = MessageBox.Show(
                "Seçili ödünç kaydını silmek istediğinize emin misiniz?\n(Kitap henüz iade edilmediyse stok +1 güncellenir.)",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            try
            {
                _oduncService.OduncSil(_seciliOduncId);
                VerileriYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt silinirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            VerileriYukle();
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            if (_yukleniyor)
                return;
            ListeyiFiltrele();
        }

        private void cmbFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_yukleniyor)
                return;
            ListeyiFiltrele();
        }

        private void dgvOduncler_SelectionChanged(object sender, EventArgs e)
        {
            if (_yukleniyor || dgvOduncler.CurrentRow == null || dgvOduncler.SelectedRows.Count == 0)
                return;

            object idObj = dgvOduncler.CurrentRow.Cells["Id"].Value;
            if (idObj == null)
                return;

            _seciliOduncId = Convert.ToInt32(idObj);
            string kitap = dgvOduncler.CurrentRow.Cells["Kitap"].Value?.ToString() ?? "";
            string uye = dgvOduncler.CurrentRow.Cells["Uye"].Value?.ToString() ?? "";
            string durum = dgvOduncler.CurrentRow.Cells["Durum"].Value?.ToString() ?? "";
            object teslimObj = dgvOduncler.CurrentRow.Cells["TeslimEdildi"].Value;
            _seciliTeslimEdildi = teslimObj != null && Convert.ToBoolean(teslimObj);

            lblSecili.Text = string.Format("Seçili: #{0} — {1} ({2})\nDurum: {3}", _seciliOduncId, kitap, uye, durum);
        }

        private void dgvOduncler_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvOduncler.Rows.Count)
                return;

            var row = dgvOduncler.Rows[e.RowIndex];
            string durum = row.Cells["Durum"].Value?.ToString() ?? string.Empty;

            if (durum.StartsWith("Gecikti"))
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
            }
            else if (durum == "İade Edildi")
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(220, 252, 231);
            }
        }
    }
}
