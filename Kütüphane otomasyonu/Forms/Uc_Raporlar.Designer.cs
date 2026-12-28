namespace Kütüphane_otomasyonu.Forms
{
    partial class Uc_Raporlar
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
            this.tlpRaporlar = new System.Windows.Forms.TableLayoutPanel();
            this.grpGecikmis = new System.Windows.Forms.GroupBox();
            this.dgvGecikmisler = new System.Windows.Forms.DataGridView();
            this.grpPopuler = new System.Windows.Forms.GroupBox();
            this.dgvPopulerKitaplar = new System.Windows.Forms.DataGridView();
            this.grpKategori = new System.Windows.Forms.GroupBox();
            this.dgvKategoriDagilim = new System.Windows.Forms.DataGridView();
            this.pnlBosluk = new System.Windows.Forms.Panel();
            this.pnlAraclar = new System.Windows.Forms.Panel();
            this.lblBilgi = new System.Windows.Forms.Label();
            this.btnOduncCsv = new System.Windows.Forms.Button();
            this.btnKitapCsv = new System.Windows.Forms.Button();
            this.btnYenile = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.tlpRaporlar.SuspendLayout();
            this.grpGecikmis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGecikmisler)).BeginInit();
            this.grpPopuler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPopulerKitaplar)).BeginInit();
            this.grpKategori.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKategoriDagilim)).BeginInit();
            this.pnlAraclar.SuspendLayout();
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
            this.lblOzet.Location = new System.Drawing.Point(710, 28);
            this.lblOzet.Name = "lblOzet";
            this.lblOzet.Size = new System.Drawing.Size(386, 26);
            this.lblOzet.TabIndex = 2;
            this.lblOzet.Text = "Toplam İşlem: 0  |  Gecikmiş: 0";
            this.lblOzet.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblAltBaslik.Location = new System.Drawing.Point(24, 49);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(305, 17);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Gecikmeler, popüler kitaplar, dağılım ve CSV aktarımı";
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(21, 14);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(235, 30);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Raporlar ve İstatistikler";
            // 
            // pnlBody
            // 
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(242)))), ((int)(((byte)(232)))));
            this.pnlBody.Controls.Add(this.tlpRaporlar);
            this.pnlBody.Controls.Add(this.pnlBosluk);
            this.pnlBody.Controls.Add(this.pnlAraclar);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 82);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(18, 16, 18, 18);
            this.pnlBody.Size = new System.Drawing.Size(1120, 618);
            this.pnlBody.TabIndex = 1;
            // 
            // tlpRaporlar
            // 
            this.tlpRaporlar.ColumnCount = 2;
            this.tlpRaporlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRaporlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRaporlar.Controls.Add(this.grpGecikmis, 0, 0);
            this.tlpRaporlar.Controls.Add(this.grpPopuler, 1, 0);
            this.tlpRaporlar.Controls.Add(this.grpKategori, 0, 1);
            this.tlpRaporlar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRaporlar.Location = new System.Drawing.Point(18, 86);
            this.tlpRaporlar.Name = "tlpRaporlar";
            this.tlpRaporlar.RowCount = 2;
            this.tlpRaporlar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 52F));
            this.tlpRaporlar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 48F));
            this.tlpRaporlar.Size = new System.Drawing.Size(1084, 514);
            this.tlpRaporlar.TabIndex = 2;
            // 
            // grpGecikmis
            // 
            this.grpGecikmis.BackColor = System.Drawing.Color.White;
            this.grpGecikmis.Controls.Add(this.dgvGecikmisler);
            this.grpGecikmis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpGecikmis.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpGecikmis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.grpGecikmis.Location = new System.Drawing.Point(0, 0);
            this.grpGecikmis.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            this.grpGecikmis.Name = "grpGecikmis";
            this.grpGecikmis.Padding = new System.Windows.Forms.Padding(8);
            this.grpGecikmis.Size = new System.Drawing.Size(534, 259);
            this.grpGecikmis.TabIndex = 0;
            this.grpGecikmis.TabStop = false;
            this.grpGecikmis.Text = "Gecikmiş İadeler";
            // 
            // dgvGecikmisler
            // 
            this.dgvGecikmisler.AllowUserToAddRows = false;
            this.dgvGecikmisler.AllowUserToDeleteRows = false;
            this.dgvGecikmisler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGecikmisler.BackgroundColor = System.Drawing.Color.White;
            this.dgvGecikmisler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvGecikmisler.ColumnHeadersHeight = 32;
            this.dgvGecikmisler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvGecikmisler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvGecikmisler.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvGecikmisler.Location = new System.Drawing.Point(8, 25);
            this.dgvGecikmisler.MultiSelect = false;
            this.dgvGecikmisler.Name = "dgvGecikmisler";
            this.dgvGecikmisler.ReadOnly = true;
            this.dgvGecikmisler.RowHeadersVisible = false;
            this.dgvGecikmisler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGecikmisler.Size = new System.Drawing.Size(518, 226);
            this.dgvGecikmisler.TabIndex = 0;
            // 
            // grpPopuler
            // 
            this.grpPopuler.BackColor = System.Drawing.Color.White;
            this.grpPopuler.Controls.Add(this.dgvPopulerKitaplar);
            this.grpPopuler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpPopuler.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpPopuler.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(38)))), ((int)(((byte)(59)))));
            this.grpPopuler.Location = new System.Drawing.Point(550, 0);
            this.grpPopuler.Margin = new System.Windows.Forms.Padding(8, 0, 0, 8);
            this.grpPopuler.Name = "grpPopuler";
            this.grpPopuler.Padding = new System.Windows.Forms.Padding(8);
            this.grpPopuler.Size = new System.Drawing.Size(534, 259);
            this.grpPopuler.TabIndex = 1;
            this.grpPopuler.TabStop = false;
            this.grpPopuler.Text = "En Çok Ödünç Alınan Kitaplar";
            // 
            // dgvPopulerKitaplar
            // 
            this.dgvPopulerKitaplar.AllowUserToAddRows = false;
            this.dgvPopulerKitaplar.AllowUserToDeleteRows = false;
            this.dgvPopulerKitaplar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPopulerKitaplar.BackgroundColor = System.Drawing.Color.White;
            this.dgvPopulerKitaplar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPopulerKitaplar.ColumnHeadersHeight = 32;
            this.dgvPopulerKitaplar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPopulerKitaplar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPopulerKitaplar.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvPopulerKitaplar.Location = new System.Drawing.Point(8, 25);
            this.dgvPopulerKitaplar.MultiSelect = false;
            this.dgvPopulerKitaplar.Name = "dgvPopulerKitaplar";
            this.dgvPopulerKitaplar.ReadOnly = true;
            this.dgvPopulerKitaplar.RowHeadersVisible = false;
            this.dgvPopulerKitaplar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPopulerKitaplar.Size = new System.Drawing.Size(518, 226);
            this.dgvPopulerKitaplar.TabIndex = 0;
            // 
            // grpKategori
            // 
            this.grpKategori.BackColor = System.Drawing.Color.White;
            this.tlpRaporlar.SetColumnSpan(this.grpKategori, 2);
            this.grpKategori.Controls.Add(this.dgvKategoriDagilim);
            this.grpKategori.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpKategori.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpKategori.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(38)))), ((int)(((byte)(59)))));
            this.grpKategori.Location = new System.Drawing.Point(0, 275);
            this.grpKategori.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.grpKategori.Name = "grpKategori";
            this.grpKategori.Padding = new System.Windows.Forms.Padding(8);
            this.grpKategori.Size = new System.Drawing.Size(1084, 239);
            this.grpKategori.TabIndex = 2;
            this.grpKategori.TabStop = false;
            this.grpKategori.Text = "Kategori Bazında Kitap ve Stok Dağılımı";
            // 
            // dgvKategoriDagilim
            // 
            this.dgvKategoriDagilim.AllowUserToAddRows = false;
            this.dgvKategoriDagilim.AllowUserToDeleteRows = false;
            this.dgvKategoriDagilim.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKategoriDagilim.BackgroundColor = System.Drawing.Color.White;
            this.dgvKategoriDagilim.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvKategoriDagilim.ColumnHeadersHeight = 32;
            this.dgvKategoriDagilim.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvKategoriDagilim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvKategoriDagilim.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvKategoriDagilim.Location = new System.Drawing.Point(8, 25);
            this.dgvKategoriDagilim.MultiSelect = false;
            this.dgvKategoriDagilim.Name = "dgvKategoriDagilim";
            this.dgvKategoriDagilim.ReadOnly = true;
            this.dgvKategoriDagilim.RowHeadersVisible = false;
            this.dgvKategoriDagilim.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKategoriDagilim.Size = new System.Drawing.Size(1068, 206);
            this.dgvKategoriDagilim.TabIndex = 0;
            // 
            // pnlBosluk
            // 
            this.pnlBosluk.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBosluk.Location = new System.Drawing.Point(18, 72);
            this.pnlBosluk.Name = "pnlBosluk";
            this.pnlBosluk.Size = new System.Drawing.Size(1084, 14);
            this.pnlBosluk.TabIndex = 1;
            // 
            // pnlAraclar
            // 
            this.pnlAraclar.BackColor = System.Drawing.Color.White;
            this.pnlAraclar.Controls.Add(this.lblBilgi);
            this.pnlAraclar.Controls.Add(this.btnOduncCsv);
            this.pnlAraclar.Controls.Add(this.btnKitapCsv);
            this.pnlAraclar.Controls.Add(this.btnYenile);
            this.pnlAraclar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAraclar.Location = new System.Drawing.Point(18, 16);
            this.pnlAraclar.Name = "pnlAraclar";
            this.pnlAraclar.Size = new System.Drawing.Size(1084, 56);
            this.pnlAraclar.TabIndex = 0;
            // 
            // lblBilgi
            // 
            this.lblBilgi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBilgi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblBilgi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblBilgi.Location = new System.Drawing.Point(560, 18);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(506, 22);
            this.lblBilgi.TabIndex = 3;
            this.lblBilgi.Text = "Hazır";
            this.lblBilgi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnOduncCsv
            // 
            this.btnOduncCsv.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnOduncCsv.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOduncCsv.FlatAppearance.BorderSize = 0;
            this.btnOduncCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOduncCsv.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnOduncCsv.ForeColor = System.Drawing.Color.White;
            this.btnOduncCsv.Location = new System.Drawing.Point(344, 11);
            this.btnOduncCsv.Name = "btnOduncCsv";
            this.btnOduncCsv.Size = new System.Drawing.Size(172, 34);
            this.btnOduncCsv.TabIndex = 2;
            this.btnOduncCsv.Text = "Ödünçleri CSV Aktar";
            this.btnOduncCsv.UseVisualStyleBackColor = false;
            this.btnOduncCsv.Click += new System.EventHandler(this.btnOduncCsv_Click);
            // 
            // btnKitapCsv
            // 
            this.btnKitapCsv.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnKitapCsv.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKitapCsv.FlatAppearance.BorderSize = 0;
            this.btnKitapCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKitapCsv.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnKitapCsv.ForeColor = System.Drawing.Color.White;
            this.btnKitapCsv.Location = new System.Drawing.Point(168, 11);
            this.btnKitapCsv.Name = "btnKitapCsv";
            this.btnKitapCsv.Size = new System.Drawing.Size(164, 34);
            this.btnKitapCsv.TabIndex = 1;
            this.btnKitapCsv.Text = "Kitapları CSV Aktar";
            this.btnKitapCsv.UseVisualStyleBackColor = false;
            this.btnKitapCsv.Click += new System.EventHandler(this.btnKitapCsv_Click);
            // 
            // btnYenile
            // 
            this.btnYenile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(38)))), ((int)(((byte)(59)))));
            this.btnYenile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYenile.FlatAppearance.BorderSize = 0;
            this.btnYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYenile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnYenile.ForeColor = System.Drawing.Color.White;
            this.btnYenile.Location = new System.Drawing.Point(14, 11);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(142, 34);
            this.btnYenile.TabIndex = 0;
            this.btnYenile.Text = "Raporları Yenile";
            this.btnYenile.UseVisualStyleBackColor = false;
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            // 
            // Uc_Raporlar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(242)))), ((int)(((byte)(232)))));
            this.ClientSize = new System.Drawing.Size(1120, 700);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlHeader);
            this.Name = "Uc_Raporlar";
            this.Text = "Raporlar ve İstatistikler";
            this.Load += new System.EventHandler(this.Uc_Raporlar_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.tlpRaporlar.ResumeLayout(false);
            this.grpGecikmis.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGecikmisler)).EndInit();
            this.grpPopuler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPopulerKitaplar)).EndInit();
            this.grpKategori.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKategoriDagilim)).EndInit();
            this.pnlAraclar.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Label lblOzet;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Panel pnlAraclar;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.Button btnKitapCsv;
        private System.Windows.Forms.Button btnOduncCsv;
        private System.Windows.Forms.Label lblBilgi;
        private System.Windows.Forms.Panel pnlBosluk;
        private System.Windows.Forms.TableLayoutPanel tlpRaporlar;
        private System.Windows.Forms.GroupBox grpGecikmis;
        private System.Windows.Forms.DataGridView dgvGecikmisler;
        private System.Windows.Forms.GroupBox grpPopuler;
        private System.Windows.Forms.DataGridView dgvPopulerKitaplar;
        private System.Windows.Forms.GroupBox grpKategori;
        private System.Windows.Forms.DataGridView dgvKategoriDagilim;
    }
}
