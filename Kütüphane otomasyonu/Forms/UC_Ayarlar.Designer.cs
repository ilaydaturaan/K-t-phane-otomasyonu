namespace Kütüphane_otomasyonu.Forms
{
    partial class UC_Ayarlar
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.grpKategori = new System.Windows.Forms.GroupBox();
            this.dgvKategoriler = new System.Windows.Forms.DataGridView();
            this.pnlKatBosluk = new System.Windows.Forms.Panel();
            this.pnlKatForm = new System.Windows.Forms.Panel();
            this.btnKatTemizle = new System.Windows.Forms.Button();
            this.btnKatSil = new System.Windows.Forms.Button();
            this.btnKatGuncelle = new System.Windows.Forms.Button();
            this.btnKatEkle = new System.Windows.Forms.Button();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.txtKategoriAdi = new System.Windows.Forms.TextBox();
            this.lblKategoriAdi = new System.Windows.Forms.Label();
            this.pnlSag = new System.Windows.Forms.Panel();
            this.grpBilgi = new System.Windows.Forms.GroupBox();
            this.lblUygulamaBilgi = new System.Windows.Forms.Label();
            this.grpDb = new System.Windows.Forms.GroupBox();
            this.lblDbDurum = new System.Windows.Forms.Label();
            this.btnDbKaydet = new System.Windows.Forms.Button();
            this.btnDbTest = new System.Windows.Forms.Button();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.txtKullanici = new System.Windows.Forms.TextBox();
            this.lblKullanici = new System.Windows.Forms.Label();
            this.txtVeritabani = new System.Windows.Forms.TextBox();
            this.lblVeritabani = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.txtSunucu = new System.Windows.Forms.TextBox();
            this.lblSunucu = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.tlpMain.SuspendLayout();
            this.grpKategori.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKategoriler)).BeginInit();
            this.pnlKatForm.SuspendLayout();
            this.pnlSag.SuspendLayout();
            this.grpBilgi.SuspendLayout();
            this.grpDb.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(38)))), ((int)(((byte)(59)))));
            this.pnlHeader.Controls.Add(this.lblAltBaslik);
            this.pnlHeader.Controls.Add(this.lblBaslik);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1120, 82);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblAltBaslik.Location = new System.Drawing.Point(24, 49);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(277, 17);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Kategori yönetimi ve MySQL bağlantı ayarları";
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(21, 14);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(81, 30);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Ayarlar";
            // 
            // pnlBody
            // 
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(242)))), ((int)(((byte)(232)))));
            this.pnlBody.Controls.Add(this.tlpMain);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 82);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(18, 16, 18, 18);
            this.pnlBody.Size = new System.Drawing.Size(1120, 618);
            this.pnlBody.TabIndex = 1;
            // 
            // tlpMain
            // 
            this.tlpMain.ColumnCount = 2;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpMain.Controls.Add(this.grpKategori, 0, 0);
            this.tlpMain.Controls.Add(this.pnlSag, 1, 0);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(18, 16);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.RowCount = 1;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Size = new System.Drawing.Size(1084, 584);
            this.tlpMain.TabIndex = 0;
            // 
            // grpKategori
            // 
            this.grpKategori.BackColor = System.Drawing.Color.White;
            this.grpKategori.Controls.Add(this.dgvKategoriler);
            this.grpKategori.Controls.Add(this.pnlKatBosluk);
            this.grpKategori.Controls.Add(this.pnlKatForm);
            this.grpKategori.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpKategori.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpKategori.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(38)))), ((int)(((byte)(59)))));
            this.grpKategori.Location = new System.Drawing.Point(0, 0);
            this.grpKategori.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.grpKategori.Name = "grpKategori";
            this.grpKategori.Padding = new System.Windows.Forms.Padding(12);
            this.grpKategori.Size = new System.Drawing.Size(586, 584);
            this.grpKategori.TabIndex = 0;
            this.grpKategori.TabStop = false;
            this.grpKategori.Text = "Kategori Yönetimi";
            // 
            // dgvKategoriler
            // 
            this.dgvKategoriler.AllowUserToAddRows = false;
            this.dgvKategoriler.AllowUserToDeleteRows = false;
            this.dgvKategoriler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKategoriler.BackgroundColor = System.Drawing.Color.White;
            this.dgvKategoriler.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvKategoriler.ColumnHeadersHeight = 34;
            this.dgvKategoriler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvKategoriler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvKategoriler.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvKategoriler.Location = new System.Drawing.Point(12, 206);
            this.dgvKategoriler.MultiSelect = false;
            this.dgvKategoriler.Name = "dgvKategoriler";
            this.dgvKategoriler.ReadOnly = true;
            this.dgvKategoriler.RowHeadersVisible = false;
            this.dgvKategoriler.RowTemplate.Height = 28;
            this.dgvKategoriler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKategoriler.Size = new System.Drawing.Size(562, 366);
            this.dgvKategoriler.TabIndex = 2;
            this.dgvKategoriler.SelectionChanged += new System.EventHandler(this.dgvKategoriler_SelectionChanged);
            // 
            // pnlKatBosluk
            // 
            this.pnlKatBosluk.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKatBosluk.Location = new System.Drawing.Point(12, 196);
            this.pnlKatBosluk.Name = "pnlKatBosluk";
            this.pnlKatBosluk.Size = new System.Drawing.Size(562, 10);
            this.pnlKatBosluk.TabIndex = 1;
            // 
            // pnlKatForm
            // 
            this.pnlKatForm.Controls.Add(this.btnKatTemizle);
            this.pnlKatForm.Controls.Add(this.btnKatSil);
            this.pnlKatForm.Controls.Add(this.btnKatGuncelle);
            this.pnlKatForm.Controls.Add(this.btnKatEkle);
            this.pnlKatForm.Controls.Add(this.txtAciklama);
            this.pnlKatForm.Controls.Add(this.lblAciklama);
            this.pnlKatForm.Controls.Add(this.txtKategoriAdi);
            this.pnlKatForm.Controls.Add(this.lblKategoriAdi);
            this.pnlKatForm.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKatForm.Location = new System.Drawing.Point(12, 26);
            this.pnlKatForm.Name = "pnlKatForm";
            this.pnlKatForm.Size = new System.Drawing.Size(562, 170);
            this.pnlKatForm.TabIndex = 0;
            // 
            // btnKatTemizle
            // 
            this.btnKatTemizle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnKatTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKatTemizle.FlatAppearance.BorderSize = 0;
            this.btnKatTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKatTemizle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnKatTemizle.ForeColor = System.Drawing.Color.White;
            this.btnKatTemizle.Location = new System.Drawing.Point(348, 124);
            this.btnKatTemizle.Name = "btnKatTemizle";
            this.btnKatTemizle.Size = new System.Drawing.Size(104, 34);
            this.btnKatTemizle.TabIndex = 7;
            this.btnKatTemizle.Text = "Temizle";
            this.btnKatTemizle.UseVisualStyleBackColor = false;
            this.btnKatTemizle.Click += new System.EventHandler(this.btnKatTemizle_Click);
            // 
            // btnKatSil
            // 
            this.btnKatSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnKatSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKatSil.FlatAppearance.BorderSize = 0;
            this.btnKatSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKatSil.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnKatSil.ForeColor = System.Drawing.Color.White;
            this.btnKatSil.Location = new System.Drawing.Point(234, 124);
            this.btnKatSil.Name = "btnKatSil";
            this.btnKatSil.Size = new System.Drawing.Size(104, 34);
            this.btnKatSil.TabIndex = 6;
            this.btnKatSil.Text = "Sil";
            this.btnKatSil.UseVisualStyleBackColor = false;
            this.btnKatSil.Click += new System.EventHandler(this.btnKatSil_Click);
            // 
            // btnKatGuncelle
            // 
            this.btnKatGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnKatGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKatGuncelle.FlatAppearance.BorderSize = 0;
            this.btnKatGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKatGuncelle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnKatGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnKatGuncelle.Location = new System.Drawing.Point(120, 124);
            this.btnKatGuncelle.Name = "btnKatGuncelle";
            this.btnKatGuncelle.Size = new System.Drawing.Size(104, 34);
            this.btnKatGuncelle.TabIndex = 5;
            this.btnKatGuncelle.Text = "Güncelle";
            this.btnKatGuncelle.UseVisualStyleBackColor = false;
            this.btnKatGuncelle.Click += new System.EventHandler(this.btnKatGuncelle_Click);
            // 
            // btnKatEkle
            // 
            this.btnKatEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnKatEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKatEkle.FlatAppearance.BorderSize = 0;
            this.btnKatEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKatEkle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnKatEkle.ForeColor = System.Drawing.Color.White;
            this.btnKatEkle.Location = new System.Drawing.Point(6, 124);
            this.btnKatEkle.Name = "btnKatEkle";
            this.btnKatEkle.Size = new System.Drawing.Size(104, 34);
            this.btnKatEkle.TabIndex = 4;
            this.btnKatEkle.Text = "Ekle";
            this.btnKatEkle.UseVisualStyleBackColor = false;
            this.btnKatEkle.Click += new System.EventHandler(this.btnKatEkle_Click);
            // 
            // txtAciklama
            // 
            this.txtAciklama.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAciklama.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtAciklama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtAciklama.Location = new System.Drawing.Point(6, 86);
            this.txtAciklama.MaxLength = 255;
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(550, 24);
            this.txtAciklama.TabIndex = 3;
            // 
            // lblAciklama
            // 
            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAciklama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblAciklama.Location = new System.Drawing.Point(4, 65);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(56, 15);
            this.lblAciklama.TabIndex = 2;
            this.lblAciklama.Text = "Açıklama";
            // 
            // txtKategoriAdi
            // 
            this.txtKategoriAdi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtKategoriAdi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtKategoriAdi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtKategoriAdi.Location = new System.Drawing.Point(6, 28);
            this.txtKategoriAdi.MaxLength = 100;
            this.txtKategoriAdi.Name = "txtKategoriAdi";
            this.txtKategoriAdi.Size = new System.Drawing.Size(550, 24);
            this.txtKategoriAdi.TabIndex = 1;
            // 
            // lblKategoriAdi
            // 
            this.lblKategoriAdi.AutoSize = true;
            this.lblKategoriAdi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKategoriAdi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblKategoriAdi.Location = new System.Drawing.Point(4, 8);
            this.lblKategoriAdi.Name = "lblKategoriAdi";
            this.lblKategoriAdi.Size = new System.Drawing.Size(78, 15);
            this.lblKategoriAdi.TabIndex = 0;
            this.lblKategoriAdi.Text = "Kategori Adı *";
            // 
            // pnlSag
            // 
            this.pnlSag.Controls.Add(this.grpBilgi);
            this.pnlSag.Controls.Add(this.grpDb);
            this.pnlSag.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSag.Location = new System.Drawing.Point(606, 0);
            this.pnlSag.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlSag.Name = "pnlSag";
            this.pnlSag.Size = new System.Drawing.Size(478, 584);
            this.pnlSag.TabIndex = 1;
            // 
            // grpBilgi
            // 
            this.grpBilgi.BackColor = System.Drawing.Color.White;
            this.grpBilgi.Controls.Add(this.lblUygulamaBilgi);
            this.grpBilgi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpBilgi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpBilgi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(38)))), ((int)(((byte)(59)))));
            this.grpBilgi.Location = new System.Drawing.Point(0, 412);
            this.grpBilgi.Name = "grpBilgi";
            this.grpBilgi.Padding = new System.Windows.Forms.Padding(16);
            this.grpBilgi.Size = new System.Drawing.Size(478, 172);
            this.grpBilgi.TabIndex = 1;
            this.grpBilgi.TabStop = false;
            this.grpBilgi.Text = "Uygulama Bilgisi";
            // 
            // lblUygulamaBilgi
            // 
            this.lblUygulamaBilgi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUygulamaBilgi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblUygulamaBilgi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblUygulamaBilgi.Location = new System.Drawing.Point(16, 30);
            this.lblUygulamaBilgi.Name = "lblUygulamaBilgi";
            this.lblUygulamaBilgi.Size = new System.Drawing.Size(446, 126);
            this.lblUygulamaBilgi.TabIndex = 0;
            this.lblUygulamaBilgi.Text = "LIBRARY PRO — Kütüphane Yönetim Sistemi\r\nVeritabanı: MySQL (kutuphane_db)\r\n\r\nKurulum için proje klasöründeki kutuphane_db.sql dosyasını MySQL sunucunuzda çalıştırabilirsiniz.";
            // 
            // grpDb
            // 
            this.grpDb.BackColor = System.Drawing.Color.White;
            this.grpDb.Controls.Add(this.lblDbDurum);
            this.grpDb.Controls.Add(this.btnDbKaydet);
            this.grpDb.Controls.Add(this.btnDbTest);
            this.grpDb.Controls.Add(this.txtSifre);
            this.grpDb.Controls.Add(this.lblSifre);
            this.grpDb.Controls.Add(this.txtKullanici);
            this.grpDb.Controls.Add(this.lblKullanici);
            this.grpDb.Controls.Add(this.txtVeritabani);
            this.grpDb.Controls.Add(this.lblVeritabani);
            this.grpDb.Controls.Add(this.txtPort);
            this.grpDb.Controls.Add(this.lblPort);
            this.grpDb.Controls.Add(this.txtSunucu);
            this.grpDb.Controls.Add(this.lblSunucu);
            this.grpDb.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpDb.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpDb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(38)))), ((int)(((byte)(59)))));
            this.grpDb.Location = new System.Drawing.Point(0, 0);
            this.grpDb.Name = "grpDb";
            this.grpDb.Size = new System.Drawing.Size(478, 412);
            this.grpDb.TabIndex = 0;
            this.grpDb.TabStop = false;
            this.grpDb.Text = "MySQL Veritabanı Ayarları";
            // 
            // lblDbDurum
            // 
            this.lblDbDurum.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblDbDurum.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDbDurum.Location = new System.Drawing.Point(18, 354);
            this.lblDbDurum.Name = "lblDbDurum";
            this.lblDbDurum.Size = new System.Drawing.Size(440, 42);
            this.lblDbDurum.TabIndex = 12;
            this.lblDbDurum.Text = "Bağlantı durumu henüz test edilmedi.";
            // 
            // btnDbKaydet
            // 
            this.btnDbKaydet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnDbKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDbKaydet.FlatAppearance.BorderSize = 0;
            this.btnDbKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDbKaydet.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDbKaydet.ForeColor = System.Drawing.Color.White;
            this.btnDbKaydet.Location = new System.Drawing.Point(244, 298);
            this.btnDbKaydet.Name = "btnDbKaydet";
            this.btnDbKaydet.Size = new System.Drawing.Size(214, 40);
            this.btnDbKaydet.TabIndex = 11;
            this.btnDbKaydet.Text = "Uygula ve Kaydet";
            this.btnDbKaydet.UseVisualStyleBackColor = false;
            this.btnDbKaydet.Click += new System.EventHandler(this.btnDbKaydet_Click);
            // 
            // btnDbTest
            // 
            this.btnDbTest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(38)))), ((int)(((byte)(59)))));
            this.btnDbTest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDbTest.FlatAppearance.BorderSize = 0;
            this.btnDbTest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDbTest.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDbTest.ForeColor = System.Drawing.Color.White;
            this.btnDbTest.Location = new System.Drawing.Point(18, 298);
            this.btnDbTest.Name = "btnDbTest";
            this.btnDbTest.Size = new System.Drawing.Size(214, 40);
            this.btnDbTest.TabIndex = 10;
            this.btnDbTest.Text = "Bağlantıyı Test Et";
            this.btnDbTest.UseVisualStyleBackColor = false;
            this.btnDbTest.Click += new System.EventHandler(this.btnDbTest_Click);
            // 
            // txtSifre
            // 
            this.txtSifre.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSifre.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSifre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtSifre.Location = new System.Drawing.Point(18, 252);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Size = new System.Drawing.Size(440, 24);
            this.txtSifre.TabIndex = 9;
            this.txtSifre.UseSystemPasswordChar = true;
            // 
            // lblSifre
            // 
            this.lblSifre.AutoSize = true;
            this.lblSifre.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSifre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblSifre.Location = new System.Drawing.Point(15, 230);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(30, 15);
            this.lblSifre.TabIndex = 8;
            this.lblSifre.Text = "Şifre";
            // 
            // txtKullanici
            // 
            this.txtKullanici.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtKullanici.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtKullanici.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtKullanici.Location = new System.Drawing.Point(18, 190);
            this.txtKullanici.Name = "txtKullanici";
            this.txtKullanici.Size = new System.Drawing.Size(440, 24);
            this.txtKullanici.TabIndex = 7;
            // 
            // lblKullanici
            // 
            this.lblKullanici.AutoSize = true;
            this.lblKullanici.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKullanici.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblKullanici.Location = new System.Drawing.Point(15, 168);
            this.lblKullanici.Name = "lblKullanici";
            this.lblKullanici.Size = new System.Drawing.Size(74, 15);
            this.lblKullanici.TabIndex = 6;
            this.lblKullanici.Text = "Kullanıcı Adı";
            // 
            // txtVeritabani
            // 
            this.txtVeritabani.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtVeritabani.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtVeritabani.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtVeritabani.Location = new System.Drawing.Point(18, 128);
            this.txtVeritabani.Name = "txtVeritabani";
            this.txtVeritabani.Size = new System.Drawing.Size(440, 24);
            this.txtVeritabani.TabIndex = 5;
            // 
            // lblVeritabani
            // 
            this.lblVeritabani.AutoSize = true;
            this.lblVeritabani.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblVeritabani.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblVeritabani.Location = new System.Drawing.Point(15, 106);
            this.lblVeritabani.Name = "lblVeritabani";
            this.lblVeritabani.Size = new System.Drawing.Size(81, 15);
            this.lblVeritabani.TabIndex = 4;
            this.lblVeritabani.Text = "Veritabanı Adı";
            // 
            // txtPort
            // 
            this.txtPort.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPort.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPort.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtPort.Location = new System.Drawing.Point(348, 66);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(110, 24);
            this.txtPort.TabIndex = 3;
            // 
            // lblPort
            // 
            this.lblPort.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPort.AutoSize = true;
            this.lblPort.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPort.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblPort.Location = new System.Drawing.Point(345, 44);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(29, 15);
            this.lblPort.TabIndex = 2;
            this.lblPort.Text = "Port";
            // 
            // txtSunucu
            // 
            this.txtSunucu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSunucu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSunucu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtSunucu.Location = new System.Drawing.Point(18, 66);
            this.txtSunucu.Name = "txtSunucu";
            this.txtSunucu.Size = new System.Drawing.Size(316, 24);
            this.txtSunucu.TabIndex = 1;
            // 
            // lblSunucu
            // 
            this.lblSunucu.AutoSize = true;
            this.lblSunucu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSunucu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblSunucu.Location = new System.Drawing.Point(15, 44);
            this.lblSunucu.Name = "lblSunucu";
            this.lblSunucu.Size = new System.Drawing.Size(46, 15);
            this.lblSunucu.TabIndex = 0;
            this.lblSunucu.Text = "Sunucu";
            // 
            // UC_Ayarlar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(242)))), ((int)(((byte)(232)))));
            this.ClientSize = new System.Drawing.Size(1120, 700);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlHeader);
            this.Name = "UC_Ayarlar";
            this.Text = "Ayarlar";
            this.Load += new System.EventHandler(this.UC_Ayarlar_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.tlpMain.ResumeLayout(false);
            this.grpKategori.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKategoriler)).EndInit();
            this.pnlKatForm.ResumeLayout(false);
            this.pnlKatForm.PerformLayout();
            this.pnlSag.ResumeLayout(false);
            this.grpBilgi.ResumeLayout(false);
            this.grpDb.ResumeLayout(false);
            this.grpDb.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.GroupBox grpKategori;
        private System.Windows.Forms.Panel pnlKatForm;
        private System.Windows.Forms.Label lblKategoriAdi;
        private System.Windows.Forms.TextBox txtKategoriAdi;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.Button btnKatEkle;
        private System.Windows.Forms.Button btnKatGuncelle;
        private System.Windows.Forms.Button btnKatSil;
        private System.Windows.Forms.Button btnKatTemizle;
        private System.Windows.Forms.Panel pnlKatBosluk;
        private System.Windows.Forms.DataGridView dgvKategoriler;
        private System.Windows.Forms.Panel pnlSag;
        private System.Windows.Forms.GroupBox grpDb;
        private System.Windows.Forms.Label lblSunucu;
        private System.Windows.Forms.TextBox txtSunucu;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Label lblVeritabani;
        private System.Windows.Forms.TextBox txtVeritabani;
        private System.Windows.Forms.Label lblKullanici;
        private System.Windows.Forms.TextBox txtKullanici;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Button btnDbTest;
        private System.Windows.Forms.Button btnDbKaydet;
        private System.Windows.Forms.Label lblDbDurum;
        private System.Windows.Forms.GroupBox grpBilgi;
        private System.Windows.Forms.Label lblUygulamaBilgi;
    }
}
