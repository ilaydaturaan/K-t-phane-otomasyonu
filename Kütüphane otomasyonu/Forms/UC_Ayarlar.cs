using Kutuphane_otomasyonu.Database;
using Kutuphane_otomasyonu.Models;
using Kutuphane_otomasyonu.Services;
using Kutuphane_otomasyonu.Validators;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Kütüphane_otomasyonu.Forms
{
    public partial class UC_Ayarlar : Form
    {
        private readonly KategoriService _kategoriService = new KategoriService();
        private readonly KategoriValidator _kategoriValidator = new KategoriValidator();
        private int _seciliKategoriId = 0;
        private bool _yukleniyor = false;

        public UC_Ayarlar()
        {
            InitializeComponent();
        }

        private void UC_Ayarlar_Load(object sender, EventArgs e)
        {
            if (DesignMode)
                return;

            GridBicimlendir();
            BaglantiBilgileriniDoldur();
            KategorileriListele(ilkYukleme: true);
        }

        private void GridBicimlendir()
        {
            dgvKategoriler.EnableHeadersVisualStyles = false;
            dgvKategoriler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 38, 59);
            dgvKategoriler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvKategoriler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvKategoriler.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvKategoriler.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            dgvKategoriler.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvKategoriler.DefaultCellStyle.SelectionForeColor = Color.FromArgb(25, 38, 59);
            dgvKategoriler.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }

        private void BaglantiBilgileriniDoldur()
        {
            var bilgi = Baglanti.BaglantiBilgisiAl();
            txtSunucu.Text = bilgi.Server;
            txtPort.Text = bilgi.Port.ToString();
            txtVeritabani.Text = bilgi.Database;
            txtKullanici.Text = bilgi.UserID;
            txtSifre.Text = bilgi.Password;
        }

        private void KategorileriListele(bool ilkYukleme = false)
        {
            try
            {
                _yukleniyor = true;
                var kategoriler = _kategoriService.KategorileriGetir();
                if (kategoriler.Count == 0)
                {
                    _kategoriService.VarsayilanKategorileriEkle();
                    kategoriler = _kategoriService.KategorileriGetir();
                }
                dgvKategoriler.DataSource = null;
                dgvKategoriler.DataSource = kategoriler;

                if (dgvKategoriler.Columns["Id"] != null)
                {
                    dgvKategoriler.Columns["Id"].HeaderText = "ID";
                    dgvKategoriler.Columns["Id"].FillWeight = 35;
                }
                if (dgvKategoriler.Columns["KategoriAdi"] != null)
                {
                    dgvKategoriler.Columns["KategoriAdi"].HeaderText = "Kategori Adı";
                    dgvKategoriler.Columns["KategoriAdi"].FillWeight = 110;
                }
                if (dgvKategoriler.Columns["Aciklama"] != null)
                {
                    dgvKategoriler.Columns["Aciklama"].HeaderText = "Açıklama";
                    dgvKategoriler.Columns["Aciklama"].FillWeight = 140;
                }
                dgvKategoriler.ClearSelection();
            }
            catch (Exception ex)
            {
                lblDbDurum.Text = "Veritabanına bağlanılamadı: " + ex.Message;
                if (!ilkYukleme)
                    MessageBox.Show("Kategoriler yüklenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _yukleniyor = false;
            }
        }

        private void KategoriTemizle()
        {
            _seciliKategoriId = 0;
            txtKategoriAdi.Clear();
            txtAciklama.Clear();
            dgvKategoriler.ClearSelection();
            txtKategoriAdi.Focus();
        }

        private void btnKatEkle_Click(object sender, EventArgs e)
        {
            Kategori kategori = new Kategori
            {
                KategoriAdi = txtKategoriAdi.Text.Trim(),
                Aciklama = txtAciklama.Text.Trim()
            };

            if (!_kategoriValidator.KontrolEt(kategori, out string hata))
            {
                MessageBox.Show(hata, "Eksik veya Hatalı Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _kategoriService.KategoriEkle(kategori);
                KategorileriListele();
                KategoriTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnKatGuncelle_Click(object sender, EventArgs e)
        {
            Kategori kategori = new Kategori
            {
                Id = _seciliKategoriId,
                KategoriAdi = txtKategoriAdi.Text.Trim(),
                Aciklama = txtAciklama.Text.Trim()
            };

            if (!_kategoriValidator.GuncellemeKontrolEt(kategori, out string hata))
            {
                MessageBox.Show(hata, "Eksik veya Hatalı Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _kategoriService.KategoriGuncelle(kategori);
                KategorileriListele();
                KategoriTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnKatSil_Click(object sender, EventArgs e)
        {
            if (!_kategoriValidator.SilmeKontrolEt(_seciliKategoriId, out string hata))
            {
                MessageBox.Show(hata, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult onay = MessageBox.Show(
                string.Format("'{0}' kategorisini silmek istediğinize emin misiniz?", txtKategoriAdi.Text.Trim()),
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            try
            {
                _kategoriService.KategoriSil(_seciliKategoriId);
                KategorileriListele();
                KategoriTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kategori silinirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKatTemizle_Click(object sender, EventArgs e)
        {
            KategoriTemizle();
        }

        private void dgvKategoriler_SelectionChanged(object sender, EventArgs e)
        {
            if (_yukleniyor || dgvKategoriler.CurrentRow == null || dgvKategoriler.SelectedRows.Count == 0)
                return;

            if (dgvKategoriler.CurrentRow.DataBoundItem is Kategori kategori)
            {
                _seciliKategoriId = kategori.Id;
                txtKategoriAdi.Text = kategori.KategoriAdi;
                txtAciklama.Text = kategori.Aciklama;
            }
        }

        private void btnDbTest_Click(object sender, EventArgs e)
        {
            Baglanti.BaglantiAyarla(txtSunucu.Text, txtPort.Text, txtVeritabani.Text, txtKullanici.Text, txtSifre.Text);

            if (Baglanti.BaglantiTestEt(out string hata))
            {
                lblDbDurum.ForeColor = Color.FromArgb(22, 163, 74);
                lblDbDurum.Text = "MySQL bağlantısı başarılı.";
                KategorileriListele();
                MessageBox.Show("MySQL bağlantısı başarılı!", "Bağlantı Testi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                lblDbDurum.ForeColor = Color.FromArgb(185, 28, 28);
                lblDbDurum.Text = "Bağlantı başarısız: " + hata;
                MessageBox.Show("MySQL bağlantısı kurulamadı:\n" + hata, "Bağlantı Testi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDbKaydet_Click(object sender, EventArgs e)
        {
            Baglanti.BaglantiAyarla(txtSunucu.Text, txtPort.Text, txtVeritabani.Text, txtKullanici.Text, txtSifre.Text);
            try
            {
                Baglanti.ConfigeKaydet(Baglanti.BaglantiCumlesi);
                lblDbDurum.ForeColor = Color.FromArgb(22, 163, 74);
                lblDbDurum.Text = "Bağlantı ayarları uygulandı ve kaydedildi.";
                KategorileriListele();
                MessageBox.Show("Veritabanı ayarları kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ayarlar kaydedilirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
