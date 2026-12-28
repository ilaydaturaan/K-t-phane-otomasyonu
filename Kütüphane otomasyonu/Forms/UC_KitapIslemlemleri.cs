using Kutuphane_otomasyonu.Models;
using Kutuphane_otomasyonu.Services;
using Kutuphane_otomasyonu.Validators;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Kütüphane_otomasyonu.Forms
{
    public partial class UC_KitapIslemlemleri : UserControl
    {
        private readonly KitapService _kitapService;
        private readonly KategoriService _kategoriService;
        private readonly KitapValidator _kitapValidator;

        private List<Kitap> _tumKitaplar = new List<Kitap>();
        private Dictionary<int, string> _kategoriAdlari = new Dictionary<int, string>();
        private int _seciliKitapId = 0;
        private bool _yukleniyor = false;

        public UC_KitapIslemlemleri()
        {
            InitializeComponent();
            _kitapService = new KitapService();
            _kategoriService = new KategoriService();
            _kitapValidator = new KitapValidator();
        }

        private void UC_KitapIslemlemleri_Load(object sender, EventArgs e)
        {
            if (DesignMode)
                return;

            GridBicimlendir();
            VerileriYukle(ilkYukleme: true);
        }

        private void GridBicimlendir()
        {
            dgvKitaplar.EnableHeadersVisualStyles = false;
            dgvKitaplar.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 38, 59);
            dgvKitaplar.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvKitaplar.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvKitaplar.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvKitaplar.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            dgvKitaplar.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvKitaplar.DefaultCellStyle.SelectionForeColor = Color.FromArgb(25, 38, 59);
            dgvKitaplar.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }

        private void VerileriYukle(bool ilkYukleme = false)
        {
            try
            {
                _yukleniyor = true;

                List<Kategori> kategoriler = _kategoriService.KategorileriGetir();
                if (kategoriler.Count == 0)
                {
                    _kategoriService.VarsayilanKategorileriEkle();
                    kategoriler = _kategoriService.KategorileriGetir();
                }
                _kategoriAdlari = kategoriler.ToDictionary(k => k.Id, k => k.KategoriAdi ?? string.Empty);

                int? seciliKategori = cmbKategori.SelectedValue is int idForm ? (int?)idForm : null;
                int? seciliFiltre = cmbKategoriFiltre.SelectedValue is int idFiltre ? (int?)idFiltre : null;

                cmbKategori.DataSource = null;
                cmbKategori.DisplayMember = "KategoriAdi";
                cmbKategori.ValueMember = "Id";
                cmbKategori.DataSource = kategoriler.ToList();
                if (seciliKategori.HasValue && kategoriler.Any(k => k.Id == seciliKategori.Value))
                    cmbKategori.SelectedValue = seciliKategori.Value;
                else if (cmbKategori.Items.Count > 0)
                    cmbKategori.SelectedIndex = 0;

                List<Kategori> filtreListesi = new List<Kategori>
                {
                    new Kategori { Id = 0, KategoriAdi = "Tüm Kategoriler" }
                };
                filtreListesi.AddRange(kategoriler);

                cmbKategoriFiltre.DataSource = null;
                cmbKategoriFiltre.DisplayMember = "KategoriAdi";
                cmbKategoriFiltre.ValueMember = "Id";
                cmbKategoriFiltre.DataSource = filtreListesi;
                if (seciliFiltre.HasValue && filtreListesi.Any(k => k.Id == seciliFiltre.Value))
                    cmbKategoriFiltre.SelectedValue = seciliFiltre.Value;
                else
                    cmbKategoriFiltre.SelectedIndex = 0;

                _tumKitaplar = _kitapService.KitaplariGetir();
                ListeyiFiltrele();
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Veritabanı bağlantısı kurulamadı.";
                if (ilkYukleme)
                {
                    MessageBox.Show(
                        "MySQL veritabanına bağlanılamadı.\n\nLütfen MySQL sunucusunun çalıştığından ve kutuphane_db veritabanının kurulu olduğundan emin olun.\n\nHata: " + ex.Message,
                        "Bağlantı Hatası",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Veriler yüklenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                _yukleniyor = false;
            }
        }

        private void ListeyiFiltrele()
        {
            string arama = (txtAra.Text ?? string.Empty).Trim().ToLowerInvariant();
            int filtreKategoriId = 0;
            if (cmbKategoriFiltre.SelectedValue is int secili)
                filtreKategoriId = secili;

            IEnumerable<Kitap> sorgu = _tumKitaplar;

            if (filtreKategoriId > 0)
            {
                sorgu = sorgu.Where(k => k.KategoriId == filtreKategoriId);
            }

            if (!string.IsNullOrEmpty(arama))
            {
                sorgu = sorgu.Where(k =>
                    (k.KitapAdi ?? string.Empty).ToLowerInvariant().Contains(arama) ||
                    (k.Yazar ?? string.Empty).ToLowerInvariant().Contains(arama) ||
                    (k.Yayinevi ?? string.Empty).ToLowerInvariant().Contains(arama) ||
                    (k.ISBN ?? string.Empty).ToLowerInvariant().Contains(arama));
            }

            var gorunum = sorgu.Select(k => new
            {
                k.Id,
                k.KitapAdi,
                k.Yazar,
                Kategori = _kategoriAdlari.ContainsKey(k.KategoriId) ? _kategoriAdlari[k.KategoriId] : "-",
                k.Yayinevi,
                k.ISBN,
                k.StokAdedi,
                k.EklenmeTarihi
            }).ToList();

            bool eski = _yukleniyor;
            _yukleniyor = true;
            try
            {
                dgvKitaplar.DataSource = null;
                dgvKitaplar.DataSource = gorunum;
                KolonlariAyarla();
                dgvKitaplar.ClearSelection();
            }
            finally
            {
                _yukleniyor = eski;
            }

            int toplamStok = gorunum.Sum(x => x.StokAdedi);
            lblOzet.Text = string.Format("Toplam Kitap: {0}  |  Toplam Stok: {1}", gorunum.Count, toplamStok);
        }

        private void KolonlariAyarla()
        {
            if (dgvKitaplar.Columns["Id"] != null)
            {
                dgvKitaplar.Columns["Id"].HeaderText = "ID";
                dgvKitaplar.Columns["Id"].FillWeight = 45;
            }
            if (dgvKitaplar.Columns["KitapAdi"] != null)
            {
                dgvKitaplar.Columns["KitapAdi"].HeaderText = "Kitap Adı";
                dgvKitaplar.Columns["KitapAdi"].FillWeight = 160;
            }
            if (dgvKitaplar.Columns["Yazar"] != null)
            {
                dgvKitaplar.Columns["Yazar"].HeaderText = "Yazar";
                dgvKitaplar.Columns["Yazar"].FillWeight = 120;
            }
            if (dgvKitaplar.Columns["Kategori"] != null)
            {
                dgvKitaplar.Columns["Kategori"].HeaderText = "Kategori";
                dgvKitaplar.Columns["Kategori"].FillWeight = 95;
            }
            if (dgvKitaplar.Columns["Yayinevi"] != null)
            {
                dgvKitaplar.Columns["Yayinevi"].HeaderText = "Yayınevi";
                dgvKitaplar.Columns["Yayinevi"].FillWeight = 115;
            }
            if (dgvKitaplar.Columns["ISBN"] != null)
            {
                dgvKitaplar.Columns["ISBN"].HeaderText = "ISBN";
                dgvKitaplar.Columns["ISBN"].FillWeight = 100;
            }
            if (dgvKitaplar.Columns["StokAdedi"] != null)
            {
                dgvKitaplar.Columns["StokAdedi"].HeaderText = "Stok";
                dgvKitaplar.Columns["StokAdedi"].FillWeight = 55;
            }
            if (dgvKitaplar.Columns["EklenmeTarihi"] != null)
            {
                dgvKitaplar.Columns["EklenmeTarihi"].HeaderText = "Eklenme Tarihi";
                dgvKitaplar.Columns["EklenmeTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                dgvKitaplar.Columns["EklenmeTarihi"].FillWeight = 110;
            }
        }

        private Kitap FormdanKitapOlustur()
        {
            int kategoriId = 0;
            if (cmbKategori.SelectedValue is int secili)
                kategoriId = secili;

            return new Kitap
            {
                Id = _seciliKitapId,
                KitapAdi = txtKitapAdi.Text.Trim(),
                Yazar = txtYazar.Text.Trim(),
                KategoriId = kategoriId,
                Yayinevi = txtYayinevi.Text.Trim(),
                ISBN = txtISBN.Text.Trim(),
                StokAdedi = (int)numStok.Value
            };
        }

        private void FormuTemizle()
        {
            _seciliKitapId = 0;
            txtKitapAdi.Clear();
            txtYazar.Clear();
            txtYayinevi.Clear();
            txtISBN.Clear();
            numStok.Value = 1;
            if (cmbKategori.Items.Count > 0)
                cmbKategori.SelectedIndex = 0;

            lblDurum.Text = "Mod: Yeni kitap ekleme";
            dgvKitaplar.ClearSelection();
            txtKitapAdi.Focus();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            Kitap yeniKitap = FormdanKitapOlustur();
            yeniKitap.Id = 0;

            if (!_kitapValidator.KontrolEt(yeniKitap, out string hata))
            {
                MessageBox.Show(hata, "Eksik veya Hatalı Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _kitapService.KitapEkle(yeniKitap);
                VerileriYukle();
                FormuTemizle();
                lblDurum.Text = "Kitap eklendi: " + yeniKitap.KitapAdi;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitap eklenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            Kitap kitap = FormdanKitapOlustur();
            if (!_kitapValidator.GuncellemeKontrolEt(kitap, out string hata))
            {
                MessageBox.Show(hata, "Eksik veya Hatalı Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _kitapService.KitapGuncelle(kitap);
                VerileriYukle();
                FormuTemizle();
                lblDurum.Text = "Kitap güncellendi: " + kitap.KitapAdi;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitap güncellenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!_kitapValidator.SilmeKontrolEt(_seciliKitapId, out string hata))
            {
                MessageBox.Show(hata, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult onay = MessageBox.Show(
                string.Format("'{0}' kitabını silmek istediğinize emin misiniz?", txtKitapAdi.Text.Trim()),
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            try
            {
                int silinenId = _seciliKitapId;
                _kitapService.KitapSil(silinenId);
                VerileriYukle();
                FormuTemizle();
                lblDurum.Text = string.Format("Kitap silindi (ID: {0}).", silinenId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitap silinirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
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

        private void cmbKategoriFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_yukleniyor)
                return;
            ListeyiFiltrele();
        }

        private void dgvKitaplar_SelectionChanged(object sender, EventArgs e)
        {
            if (_yukleniyor || dgvKitaplar.CurrentRow == null || dgvKitaplar.SelectedRows.Count == 0)
                return;

            object idObj = dgvKitaplar.CurrentRow.Cells["Id"].Value;
            if (idObj == null)
                return;

            int id = Convert.ToInt32(idObj);
            Kitap kitap = _tumKitaplar.FirstOrDefault(k => k.Id == id);
            if (kitap == null)
                return;

            _seciliKitapId = kitap.Id;
            txtKitapAdi.Text = kitap.KitapAdi;
            txtYazar.Text = kitap.Yazar;
            txtYayinevi.Text = kitap.Yayinevi;
            txtISBN.Text = kitap.ISBN;

            if (kitap.StokAdedi < numStok.Minimum)
                numStok.Value = numStok.Minimum;
            else if (kitap.StokAdedi > numStok.Maximum)
                numStok.Value = numStok.Maximum;
            else
                numStok.Value = kitap.StokAdedi;

            if (kitap.KategoriId > 0 && _kategoriAdlari.ContainsKey(kitap.KategoriId))
                cmbKategori.SelectedValue = kitap.KategoriId;

            lblDurum.Text = string.Format("Mod: Düzenleme (ID: {0} — {1})", kitap.Id, kitap.KitapAdi);
        }
    }
}
