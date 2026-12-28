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
    public partial class UC_UyeIslemleri : Form
    {
        private readonly UyeService _uyeService = new UyeService();
        private readonly UyeValidator _uyeValidator = new UyeValidator();
        private List<Uye> _tumUyeler = new List<Uye>();
        private int _seciliUyeId = 0;
        private bool _yukleniyor = false;

        public UC_UyeIslemleri()
        {
            InitializeComponent();
        }

        private void UC_UyeIslemleri_Load(object sender, EventArgs e)
        {
            if (DesignMode)
                return;

            GridBicimlendir();
            VerileriYukle(ilkYukleme: true);
        }

        private void GridBicimlendir()
        {
            dgvUyeler.EnableHeadersVisualStyles = false;
            dgvUyeler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 38, 59);
            dgvUyeler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUyeler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvUyeler.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvUyeler.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            dgvUyeler.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvUyeler.DefaultCellStyle.SelectionForeColor = Color.FromArgb(25, 38, 59);
            dgvUyeler.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }

        private void VerileriYukle(bool ilkYukleme = false)
        {
            try
            {
                _yukleniyor = true;
                _tumUyeler = _uyeService.UyeleriGetir();
                ListeyiFiltrele();
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Veritabanı bağlantısı kurulamadı.";
                if (ilkYukleme)
                {
                    MessageBox.Show("MySQL veritabanına bağlanılamadı:\n" + ex.Message, "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Üyeler yüklenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            IEnumerable<Uye> sorgu = _tumUyeler;

            if (!string.IsNullOrEmpty(arama))
            {
                sorgu = sorgu.Where(u =>
                    (u.Ad ?? string.Empty).ToLowerInvariant().Contains(arama) ||
                    (u.Soyad ?? string.Empty).ToLowerInvariant().Contains(arama) ||
                    (u.Telefon ?? string.Empty).ToLowerInvariant().Contains(arama) ||
                    (u.Eposta ?? string.Empty).ToLowerInvariant().Contains(arama));
            }

            List<Uye> liste = sorgu.ToList();

            bool eski = _yukleniyor;
            _yukleniyor = true;
            try
            {
                dgvUyeler.DataSource = null;
                dgvUyeler.DataSource = liste;
                KolonlariAyarla();
                dgvUyeler.ClearSelection();
            }
            finally
            {
                _yukleniyor = eski;
            }

            lblOzet.Text = string.Format("Toplam Üye: {0}", liste.Count);
        }

        private void KolonlariAyarla()
        {
            if (dgvUyeler.Columns["Id"] != null)
            {
                dgvUyeler.Columns["Id"].HeaderText = "ID";
                dgvUyeler.Columns["Id"].FillWeight = 45;
            }
            if (dgvUyeler.Columns["Ad"] != null)
            {
                dgvUyeler.Columns["Ad"].HeaderText = "Ad";
                dgvUyeler.Columns["Ad"].FillWeight = 100;
            }
            if (dgvUyeler.Columns["Soyad"] != null)
            {
                dgvUyeler.Columns["Soyad"].HeaderText = "Soyad";
                dgvUyeler.Columns["Soyad"].FillWeight = 100;
            }
            if (dgvUyeler.Columns["Telefon"] != null)
            {
                dgvUyeler.Columns["Telefon"].HeaderText = "Telefon";
                dgvUyeler.Columns["Telefon"].FillWeight = 100;
            }
            if (dgvUyeler.Columns["Eposta"] != null)
            {
                dgvUyeler.Columns["Eposta"].HeaderText = "E-posta";
                dgvUyeler.Columns["Eposta"].FillWeight = 130;
            }
            if (dgvUyeler.Columns["Adres"] != null)
            {
                dgvUyeler.Columns["Adres"].HeaderText = "Adres";
                dgvUyeler.Columns["Adres"].FillWeight = 140;
            }
            if (dgvUyeler.Columns["KayitTarihi"] != null)
            {
                dgvUyeler.Columns["KayitTarihi"].HeaderText = "Kayıt Tarihi";
                dgvUyeler.Columns["KayitTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy";
                dgvUyeler.Columns["KayitTarihi"].FillWeight = 90;
            }
        }

        private Uye FormdanUyeOlustur()
        {
            return new Uye
            {
                Id = _seciliUyeId,
                Ad = txtAd.Text.Trim(),
                Soyad = txtSoyad.Text.Trim(),
                Telefon = txtTelefon.Text.Trim(),
                Eposta = txtEposta.Text.Trim(),
                Adres = txtAdres.Text.Trim()
            };
        }

        private void FormuTemizle()
        {
            _seciliUyeId = 0;
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            txtEposta.Clear();
            txtAdres.Clear();
            lblDurum.Text = "Mod: Yeni üye ekleme";
            dgvUyeler.ClearSelection();
            txtAd.Focus();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            Uye uye = FormdanUyeOlustur();
            uye.Id = 0;

            if (!_uyeValidator.KontrolEt(uye, out string hata))
            {
                MessageBox.Show(hata, "Eksik veya Hatalı Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _uyeService.UyeEkle(uye);
                VerileriYukle();
                FormuTemizle();
                lblDurum.Text = "Üye eklendi: " + uye.Ad + " " + uye.Soyad;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Üye eklenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            Uye uye = FormdanUyeOlustur();
            if (!_uyeValidator.GuncellemeKontrolEt(uye, out string hata))
            {
                MessageBox.Show(hata, "Eksik veya Hatalı Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _uyeService.UyeGuncelle(uye);
                VerileriYukle();
                FormuTemizle();
                lblDurum.Text = "Üye güncellendi: " + uye.Ad + " " + uye.Soyad;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Üye güncellenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!_uyeValidator.SilmeKontrolEt(_seciliUyeId, out string hata))
            {
                MessageBox.Show(hata, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult onay = MessageBox.Show(
                string.Format("'{0} {1}' üyesini silmek istediğinize emin misiniz?\n(Bağlı ödünç kayıtları da silinecektir.)", txtAd.Text.Trim(), txtSoyad.Text.Trim()),
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            try
            {
                int id = _seciliUyeId;
                _uyeService.UyeSil(id);
                VerileriYukle();
                FormuTemizle();
                lblDurum.Text = string.Format("Üye silindi (ID: {0}).", id);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Üye silinirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void dgvUyeler_SelectionChanged(object sender, EventArgs e)
        {
            if (_yukleniyor || dgvUyeler.CurrentRow == null || dgvUyeler.SelectedRows.Count == 0)
                return;

            if (dgvUyeler.CurrentRow.DataBoundItem is Uye uye)
            {
                _seciliUyeId = uye.Id;
                txtAd.Text = uye.Ad;
                txtSoyad.Text = uye.Soyad;
                txtTelefon.Text = uye.Telefon;
                txtEposta.Text = uye.Eposta;
                txtAdres.Text = uye.Adres;
                lblDurum.Text = string.Format("Mod: Düzenleme (ID: {0} — {1} {2})", uye.Id, uye.Ad, uye.Soyad);
            }
        }
    }
}
