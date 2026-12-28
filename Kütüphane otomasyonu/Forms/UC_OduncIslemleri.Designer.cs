namespace Kütüphane_otomasyonu
{
    partial class UC_OduncIslemleri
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
            this.lblOzet = new System.Windows.Forms.Label();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.pnlSag = new System.Windows.Forms.Panel();
            this.dgvOduncler = new System.Windows.Forms.DataGridView();
            this.pnlBosluk = new System.Windows.Forms.Panel();
            this.pnlArama = new System.Windows.Forms.Panel();
            this.btnYenile = new System.Windows.Forms.Button();
            this.cmbFiltre = new System.Windows.Forms.ComboBox();
            this.lblFiltre = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.lblAra = new System.Windows.Forms.Label();
            this.pnlSol = new System.Windows.Forms.Panel();
            this.grpOdunc = new System.Windows.Forms.GroupBox();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnIadeAl = new System.Windows.Forms.Button();
            this.lblSecili = new System.Windows.Forms.Label();
            this.lblAyirici = new System.Windows.Forms.Label();
            this.btnOduncVer = new System.Windows.Forms.Button();
            this.dtpSonTeslimTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblSonTeslim = new System.Windows.Forms.Label();
            this.dtpOduncTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblOduncTarihi = new System.Windows.Forms.Label();
            this.cmbUye = new System.Windows.Forms.ComboBox();
            this.lblUye = new System.Windows.Forms.Label();
            this.cmbKitap = new System.Windows.Forms.ComboBox();
            this.lblKitap = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.pnlSag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOduncler)).BeginInit();
            this.pnlArama.SuspendLayout();
            this.pnlSol.SuspendLayout();
            this.grpOdunc.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(38)))), ((int)(((byte)(59)))));
            this.pnlHeader.Controls.Add(this.lblOzet);
            this.pnlHeader.Controls.Add(this.lblAltBaslik);
            this.pnlHeader.Controls.Add(this.lblBaslik);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1120, 82);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblOzet
            // 
            this.lblOzet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblOzet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblOzet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(242)))), ((int)(((byte)(232)))));
            this.lblOzet.Location = new System.Drawing.Point(790, 28);
            this.lblOzet.Name = "lblOzet";
            this.lblOzet.Size = new System.Drawing.Size(306, 26);
            this.lblOzet.TabIndex = 2;
            this.lblOzet.Text = "Aktif Ödünç: 0  |  Geciken: 0";
            this.lblOzet.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblAltBaslik.Location = new System.Drawing.Point(24, 49);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(309, 17);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Kitap ödünç verme, iade alma ve gecikme takibi";
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(21, 14);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(230, 30);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Ödünç / İade İşlemleri";
            // 
            // pnlBody
            // 
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(242)))), ((int)(((byte)(232)))));
            this.pnlBody.Controls.Add(this.pnlSag);
            this.pnlBody.Controls.Add(this.pnlSol);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 82);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(18, 16, 18, 18);
            this.pnlBody.Size = new System.Drawing.Size(1120, 618);
            this.pnlBody.TabIndex = 1;
            // 
            // pnlSag
            // 
            this.pnlSag.Controls.Add(this.dgvOduncler);
            this.pnlSag.Controls.Add(this.pnlBosluk);
            this.pnlSag.Controls.Add(this.pnlArama);
            this.pnlSag.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSag.Location = new System.Drawing.Point(368, 16);
            this.pnlSag.Name = "pnlSag";
            this.pnlSag.Size = new System.Drawing.Size(734, 584);
            this.pnlSag.TabIndex = 1;
            // 
            // dgvOduncler
            // 
            this.dgvOduncler.AllowUserToAddRows = false;
            this.dgvOduncler.AllowUserToDeleteRows = false;
            this.dgvOduncler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOduncler.BackgroundColor = System.Drawing.Color.White;
            this.dgvOduncler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvOduncler.ColumnHeadersHeight = 36;
            this.dgvOduncler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvOduncler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOduncler.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvOduncler.Location = new System.Drawing.Point(0, 82);
            this.dgvOduncler.MultiSelect = false;
            this.dgvOduncler.Name = "dgvOduncler";
            this.dgvOduncler.ReadOnly = true;
            this.dgvOduncler.RowHeadersVisible = false;
            this.dgvOduncler.RowTemplate.Height = 30;
            this.dgvOduncler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOduncler.Size = new System.Drawing.Size(734, 502);
            this.dgvOduncler.TabIndex = 2;
            this.dgvOduncler.SelectionChanged += new System.EventHandler(this.dgvOduncler_SelectionChanged);
            this.dgvOduncler.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.dgvOduncler_RowPrePaint);
            // 
            // pnlBosluk
            // 
            this.pnlBosluk.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBosluk.Location = new System.Drawing.Point(0, 70);
            this.pnlBosluk.Name = "pnlBosluk";
            this.pnlBosluk.Size = new System.Drawing.Size(734, 12);
            this.pnlBosluk.TabIndex = 1;
            // 
            // pnlArama
            // 
            this.pnlArama.BackColor = System.Drawing.Color.White;
            this.pnlArama.Controls.Add(this.btnYenile);
            this.pnlArama.Controls.Add(this.cmbFiltre);
            this.pnlArama.Controls.Add(this.lblFiltre);
            this.pnlArama.Controls.Add(this.txtAra);
            this.pnlArama.Controls.Add(this.lblAra);
            this.pnlArama.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlArama.Location = new System.Drawing.Point(0, 0);
            this.pnlArama.Name = "pnlArama";
            this.pnlArama.Size = new System.Drawing.Size(734, 70);
            this.pnlArama.TabIndex = 0;
            // 
            // btnYenile
            // 
            this.btnYenile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnYenile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(38)))), ((int)(((byte)(59)))));
            this.btnYenile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYenile.FlatAppearance.BorderSize = 0;
            this.btnYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYenile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnYenile.ForeColor = System.Drawing.Color.White;
            this.btnYenile.Location = new System.Drawing.Point(616, 30);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(102, 29);
            this.btnYenile.TabIndex = 4;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.UseVisualStyleBackColor = false;
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            // 
            // cmbFiltre
            // 
            this.cmbFiltre.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltre.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbFiltre.FormattingEnabled = true;
            this.cmbFiltre.Items.AddRange(new object[] {
            "Aktif Ödünçler",
            "Gecikmişler",
            "İade Edilenler",
            "Tümü"});
            this.cmbFiltre.Location = new System.Drawing.Point(404, 32);
            this.cmbFiltre.Name = "cmbFiltre";
            this.cmbFiltre.Size = new System.Drawing.Size(198, 25);
            this.cmbFiltre.TabIndex = 3;
            this.cmbFiltre.SelectedIndexChanged += new System.EventHandler(this.cmbFiltre_SelectedIndexChanged);
            // 
            // lblFiltre
            // 
            this.lblFiltre.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFiltre.AutoSize = true;
            this.lblFiltre.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblFiltre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblFiltre.Location = new System.Drawing.Point(401, 12);
            this.lblFiltre.Name = "lblFiltre";
            this.lblFiltre.Size = new System.Drawing.Size(76, 15);
            this.lblFiltre.TabIndex = 2;
            this.lblFiltre.Text = "Durum Filtresi";
            // 
            // txtAra
            // 
            this.txtAra.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAra.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtAra.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtAra.Location = new System.Drawing.Point(14, 32);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(374, 24);
            this.txtAra.TabIndex = 1;
            this.txtAra.TextChanged += new System.EventHandler(this.txtAra_TextChanged);
            // 
            // lblAra
            // 
            this.lblAra.AutoSize = true;
            this.lblAra.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblAra.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblAra.Location = new System.Drawing.Point(12, 12);
            this.lblAra.Name = "lblAra";
            this.lblAra.Size = new System.Drawing.Size(134, 15);
            this.lblAra.TabIndex = 0;
            this.lblAra.Text = "Ara (Kitap veya Üye Adı)";
            // 
            // pnlSol
            // 
            this.pnlSol.Controls.Add(this.grpOdunc);
            this.pnlSol.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSol.Location = new System.Drawing.Point(18, 16);
            this.pnlSol.Name = "pnlSol";
            this.pnlSol.Padding = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnlSol.Size = new System.Drawing.Size(350, 584);
            this.pnlSol.TabIndex = 0;
            // 
            // grpOdunc
            // 
            this.grpOdunc.BackColor = System.Drawing.Color.White;
            this.grpOdunc.Controls.Add(this.btnSil);
            this.grpOdunc.Controls.Add(this.btnIadeAl);
            this.grpOdunc.Controls.Add(this.lblSecili);
            this.grpOdunc.Controls.Add(this.lblAyirici);
            this.grpOdunc.Controls.Add(this.btnOduncVer);
            this.grpOdunc.Controls.Add(this.dtpSonTeslimTarihi);
            this.grpOdunc.Controls.Add(this.lblSonTeslim);
            this.grpOdunc.Controls.Add(this.dtpOduncTarihi);
            this.grpOdunc.Controls.Add(this.lblOduncTarihi);
            this.grpOdunc.Controls.Add(this.cmbUye);
            this.grpOdunc.Controls.Add(this.lblUye);
            this.grpOdunc.Controls.Add(this.cmbKitap);
            this.grpOdunc.Controls.Add(this.lblKitap);
            this.grpOdunc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpOdunc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpOdunc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(38)))), ((int)(((byte)(59)))));
            this.grpOdunc.Location = new System.Drawing.Point(0, 0);
            this.grpOdunc.Name = "grpOdunc";
            this.grpOdunc.Size = new System.Drawing.Size(334, 584);
            this.grpOdunc.TabIndex = 0;
            this.grpOdunc.TabStop = false;
            this.grpOdunc.Text = "Ödünç / İade İşlemi";
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(172, 422);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(142, 40);
            this.btnSil.TabIndex = 12;
            this.btnSil.Text = "Kaydı Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnIadeAl
            // 
            this.btnIadeAl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnIadeAl.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIadeAl.FlatAppearance.BorderSize = 0;
            this.btnIadeAl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIadeAl.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnIadeAl.ForeColor = System.Drawing.Color.White;
            this.btnIadeAl.Location = new System.Drawing.Point(18, 422);
            this.btnIadeAl.Name = "btnIadeAl";
            this.btnIadeAl.Size = new System.Drawing.Size(142, 40);
            this.btnIadeAl.TabIndex = 11;
            this.btnIadeAl.Text = "İade Al";
            this.btnIadeAl.UseVisualStyleBackColor = false;
            this.btnIadeAl.Click += new System.EventHandler(this.btnIadeAl_Click);
            // 
            // lblSecili
            // 
            this.lblSecili.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblSecili.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblSecili.Location = new System.Drawing.Point(18, 368);
            this.lblSecili.Name = "lblSecili";
            this.lblSecili.Size = new System.Drawing.Size(296, 44);
            this.lblSecili.TabIndex = 10;
            this.lblSecili.Text = "İade almak veya silmek için sağdaki tablodan bir ödünç kaydı seçin.";
            // 
            // lblAyirici
            // 
            this.lblAyirici.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.lblAyirici.Location = new System.Drawing.Point(18, 350);
            this.lblAyirici.Name = "lblAyirici";
            this.lblAyirici.Size = new System.Drawing.Size(296, 1);
            this.lblAyirici.TabIndex = 9;
            // 
            // btnOduncVer
            // 
            this.btnOduncVer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnOduncVer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOduncVer.FlatAppearance.BorderSize = 0;
            this.btnOduncVer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOduncVer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnOduncVer.ForeColor = System.Drawing.Color.White;
            this.btnOduncVer.Location = new System.Drawing.Point(18, 286);
            this.btnOduncVer.Name = "btnOduncVer";
            this.btnOduncVer.Size = new System.Drawing.Size(296, 44);
            this.btnOduncVer.TabIndex = 8;
            this.btnOduncVer.Text = "Ödünç Ver";
            this.btnOduncVer.UseVisualStyleBackColor = false;
            this.btnOduncVer.Click += new System.EventHandler(this.btnOduncVer_Click);
            // 
            // dtpSonTeslimTarihi
            // 
            this.dtpSonTeslimTarihi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpSonTeslimTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpSonTeslimTarihi.Location = new System.Drawing.Point(18, 236);
            this.dtpSonTeslimTarihi.Name = "dtpSonTeslimTarihi";
            this.dtpSonTeslimTarihi.Size = new System.Drawing.Size(296, 24);
            this.dtpSonTeslimTarihi.TabIndex = 7;
            // 
            // lblSonTeslim
            // 
            this.lblSonTeslim.AutoSize = true;
            this.lblSonTeslim.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSonTeslim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblSonTeslim.Location = new System.Drawing.Point(15, 214);
            this.lblSonTeslim.Name = "lblSonTeslim";
            this.lblSonTeslim.Size = new System.Drawing.Size(96, 15);
            this.lblSonTeslim.TabIndex = 6;
            this.lblSonTeslim.Text = "Son Teslim Tarihi";
            // 
            // dtpOduncTarihi
            // 
            this.dtpOduncTarihi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpOduncTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpOduncTarihi.Location = new System.Drawing.Point(18, 176);
            this.dtpOduncTarihi.Name = "dtpOduncTarihi";
            this.dtpOduncTarihi.Size = new System.Drawing.Size(296, 24);
            this.dtpOduncTarihi.TabIndex = 5;
            // 
            // lblOduncTarihi
            // 
            this.lblOduncTarihi.AutoSize = true;
            this.lblOduncTarihi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblOduncTarihi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblOduncTarihi.Location = new System.Drawing.Point(15, 154);
            this.lblOduncTarihi.Name = "lblOduncTarihi";
            this.lblOduncTarihi.Size = new System.Drawing.Size(74, 15);
            this.lblOduncTarihi.TabIndex = 4;
            this.lblOduncTarihi.Text = "Ödünç Tarihi";
            // 
            // cmbUye
            // 
            this.cmbUye.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUye.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbUye.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbUye.FormattingEnabled = true;
            this.cmbUye.Location = new System.Drawing.Point(18, 114);
            this.cmbUye.Name = "cmbUye";
            this.cmbUye.Size = new System.Drawing.Size(296, 25);
            this.cmbUye.TabIndex = 3;
            // 
            // lblUye
            // 
            this.lblUye.AutoSize = true;
            this.lblUye.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUye.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblUye.Location = new System.Drawing.Point(15, 92);
            this.lblUye.Name = "lblUye";
            this.lblUye.Size = new System.Drawing.Size(37, 15);
            this.lblUye.TabIndex = 2;
            this.lblUye.Text = "Üye *";
            // 
            // cmbKitap
            // 
            this.cmbKitap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKitap.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbKitap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbKitap.FormattingEnabled = true;
            this.cmbKitap.Location = new System.Drawing.Point(18, 54);
            this.cmbKitap.Name = "cmbKitap";
            this.cmbKitap.Size = new System.Drawing.Size(296, 25);
            this.cmbKitap.TabIndex = 1;
            // 
            // lblKitap
            // 
            this.lblKitap.AutoSize = true;
            this.lblKitap.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKitap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblKitap.Location = new System.Drawing.Point(15, 32);
            this.lblKitap.Name = "lblKitap";
            this.lblKitap.Size = new System.Drawing.Size(45, 15);
            this.lblKitap.TabIndex = 0;
            this.lblKitap.Text = "Kitap *";
            // 
            // UC_OduncIslemleri
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(242)))), ((int)(((byte)(232)))));
            this.ClientSize = new System.Drawing.Size(1120, 700);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlHeader);
            this.Name = "UC_OduncIslemleri";
            this.Text = "Ödünç / İade İşlemleri";
            this.Load += new System.EventHandler(this.UC_OduncIslemleri_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.pnlSag.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOduncler)).EndInit();
            this.pnlArama.ResumeLayout(false);
            this.pnlArama.PerformLayout();
            this.pnlSol.ResumeLayout(false);
            this.grpOdunc.ResumeLayout(false);
            this.grpOdunc.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Label lblOzet;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Panel pnlSol;
        private System.Windows.Forms.GroupBox grpOdunc;
        private System.Windows.Forms.Label lblKitap;
        private System.Windows.Forms.ComboBox cmbKitap;
        private System.Windows.Forms.Label lblUye;
        private System.Windows.Forms.ComboBox cmbUye;
        private System.Windows.Forms.Label lblOduncTarihi;
        private System.Windows.Forms.DateTimePicker dtpOduncTarihi;
        private System.Windows.Forms.Label lblSonTeslim;
        private System.Windows.Forms.DateTimePicker dtpSonTeslimTarihi;
        private System.Windows.Forms.Button btnOduncVer;
        private System.Windows.Forms.Label lblAyirici;
        private System.Windows.Forms.Label lblSecili;
        private System.Windows.Forms.Button btnIadeAl;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Panel pnlSag;
        private System.Windows.Forms.Panel pnlArama;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Label lblFiltre;
        private System.Windows.Forms.ComboBox cmbFiltre;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.Panel pnlBosluk;
        private System.Windows.Forms.DataGridView dgvOduncler;
    }
}
