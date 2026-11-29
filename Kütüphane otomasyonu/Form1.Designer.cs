namespace Kütüphane_otomasyonu
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnayarlar = new System.Windows.Forms.Button();
            this.btnraporlar = new System.Windows.Forms.Button();
            this.btnödünçişlemleri = new System.Windows.Forms.Button();
            this.btnüyeişlemleri = new System.Windows.Forms.Button();
            this.lblaltyazı = new System.Windows.Forms.Label();
            this.btnkitapişlemleri = new System.Windows.Forms.Button();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.btnAnasayfa = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panelheader = new System.Windows.Forms.Panel();
            this.lblheaderaçıklama = new System.Windows.Forms.Label();
            this.lblHoşgeldiniz = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.panelheader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(38)))), ((int)(((byte)(59)))));
            this.pnlSidebar.Controls.Add(this.btnayarlar);
            this.pnlSidebar.Controls.Add(this.btnraporlar);
            this.pnlSidebar.Controls.Add(this.btnödünçişlemleri);
            this.pnlSidebar.Controls.Add(this.btnüyeişlemleri);
            this.pnlSidebar.Controls.Add(this.lblaltyazı);
            this.pnlSidebar.Controls.Add(this.btnkitapişlemleri);
            this.pnlSidebar.Controls.Add(this.picLogo);
            this.pnlSidebar.Controls.Add(this.btnAnasayfa);
            this.pnlSidebar.Controls.Add(this.label1);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(254, 1035);
            this.pnlSidebar.TabIndex = 0;
            // 
            // btnayarlar
            // 
            this.btnayarlar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(36)))), ((int)(((byte)(50)))));
            this.btnayarlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnayarlar.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnayarlar.Location = new System.Drawing.Point(16, 598);
            this.btnayarlar.Name = "btnayarlar";
            this.btnayarlar.Size = new System.Drawing.Size(220, 55);
            this.btnayarlar.TabIndex = 1;
            this.btnayarlar.Text = "Ayarlar";
            this.btnayarlar.UseVisualStyleBackColor = false;
            // 
            // btnraporlar
            // 
            this.btnraporlar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(36)))), ((int)(((byte)(50)))));
            this.btnraporlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnraporlar.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnraporlar.Location = new System.Drawing.Point(16, 519);
            this.btnraporlar.Name = "btnraporlar";
            this.btnraporlar.Size = new System.Drawing.Size(220, 55);
            this.btnraporlar.TabIndex = 1;
            this.btnraporlar.Text = "Raporlar";
            this.btnraporlar.UseVisualStyleBackColor = false;
            // 
            // btnödünçişlemleri
            // 
            this.btnödünçişlemleri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(36)))), ((int)(((byte)(50)))));
            this.btnödünçişlemleri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnödünçişlemleri.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnödünçişlemleri.Location = new System.Drawing.Point(16, 433);
            this.btnödünçişlemleri.Name = "btnödünçişlemleri";
            this.btnödünçişlemleri.Size = new System.Drawing.Size(220, 55);
            this.btnödünçişlemleri.TabIndex = 1;
            this.btnödünçişlemleri.Text = "Ödünç İşlemleri";
            this.btnödünçişlemleri.UseVisualStyleBackColor = false;
            // 
            // btnüyeişlemleri
            // 
            this.btnüyeişlemleri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(36)))), ((int)(((byte)(50)))));
            this.btnüyeişlemleri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnüyeişlemleri.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnüyeişlemleri.Location = new System.Drawing.Point(16, 350);
            this.btnüyeişlemleri.Name = "btnüyeişlemleri";
            this.btnüyeişlemleri.Size = new System.Drawing.Size(220, 55);
            this.btnüyeişlemleri.TabIndex = 3;
            this.btnüyeişlemleri.Text = "Üye İşlemleri";
            this.btnüyeişlemleri.UseVisualStyleBackColor = false;
            // 
            // lblaltyazı
            // 
            this.lblaltyazı.AutoSize = true;
            this.lblaltyazı.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblaltyazı.Location = new System.Drawing.Point(12, 146);
            this.lblaltyazı.Name = "lblaltyazı";
            this.lblaltyazı.Size = new System.Drawing.Size(220, 23);
            this.lblaltyazı.TabIndex = 1;
            this.lblaltyazı.Text = "Kütüphane Yönetim Sistemi";
            // 
            // btnkitapişlemleri
            // 
            this.btnkitapişlemleri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(36)))), ((int)(((byte)(50)))));
            this.btnkitapişlemleri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnkitapişlemleri.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnkitapişlemleri.Location = new System.Drawing.Point(16, 269);
            this.btnkitapişlemleri.Name = "btnkitapişlemleri";
            this.btnkitapişlemleri.Size = new System.Drawing.Size(220, 55);
            this.btnkitapişlemleri.TabIndex = 2;
            this.btnkitapişlemleri.Text = "Kitap İşlemleri";
            this.btnkitapişlemleri.UseVisualStyleBackColor = false;
            // 
            // picLogo
            // 
            this.picLogo.Image = global::Kütüphane_otomasyonu.Properties.Resources.images1;
            this.picLogo.Location = new System.Drawing.Point(46, 12);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(154, 97);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picLogo.TabIndex = 1;
            this.picLogo.TabStop = false;
            // 
            // btnAnasayfa
            // 
            this.btnAnasayfa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(36)))), ((int)(((byte)(50)))));
            this.btnAnasayfa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnasayfa.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAnasayfa.Location = new System.Drawing.Point(16, 189);
            this.btnAnasayfa.Name = "btnAnasayfa";
            this.btnAnasayfa.Size = new System.Drawing.Size(220, 55);
            this.btnAnasayfa.TabIndex = 1;
            this.btnAnasayfa.Text = "Ana Sayfa";
            this.btnAnasayfa.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Maroon;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(70, 112);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(111, 23);
            this.label1.TabIndex = 2;
            this.label1.Text = "LİBRARY PRO";
            // 
            // panelheader
            // 
            this.panelheader.Controls.Add(this.lblheaderaçıklama);
            this.panelheader.Controls.Add(this.lblHoşgeldiniz);
            this.panelheader.Location = new System.Drawing.Point(254, 0);
            this.panelheader.Name = "panelheader";
            this.panelheader.Size = new System.Drawing.Size(1314, 80);
            this.panelheader.TabIndex = 1;
            // 
            // lblheaderaçıklama
            // 
            this.lblheaderaçıklama.AutoSize = true;
            this.lblheaderaçıklama.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblheaderaçıklama.ForeColor = System.Drawing.Color.Maroon;
            this.lblheaderaçıklama.Location = new System.Drawing.Point(31, 40);
            this.lblheaderaçıklama.Name = "lblheaderaçıklama";
            this.lblheaderaçıklama.Size = new System.Drawing.Size(409, 23);
            this.lblheaderaçıklama.TabIndex = 1;
            this.lblheaderaçıklama.Text = "Kütüphanenizin yönetimini kolaylaştıran akıllı sistem.";
            // 
            // lblHoşgeldiniz
            // 
            this.lblHoşgeldiniz.AutoSize = true;
            this.lblHoşgeldiniz.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblHoşgeldiniz.ForeColor = System.Drawing.Color.Maroon;
            this.lblHoşgeldiniz.Location = new System.Drawing.Point(35, 12);
            this.lblHoşgeldiniz.Name = "lblHoşgeldiniz";
            this.lblHoşgeldiniz.Size = new System.Drawing.Size(129, 28);
            this.lblHoşgeldiniz.TabIndex = 0;
            this.lblHoşgeldiniz.Text = "HOŞ GELDİNİZ !";
            this.lblHoşgeldiniz.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHoşgeldiniz.UseCompatibleTextRendering = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(242)))), ((int)(((byte)(232)))));
            this.ClientSize = new System.Drawing.Size(1560, 1035);
            this.Controls.Add(this.panelheader);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ForeColor = System.Drawing.Color.White;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LIBRARY PRO";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.panelheader.ResumeLayout(false);
            this.panelheader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblaltyazı;
        private System.Windows.Forms.Button btnayarlar;
        private System.Windows.Forms.Button btnraporlar;
        private System.Windows.Forms.Button btnödünçişlemleri;
        private System.Windows.Forms.Button btnüyeişlemleri;
        private System.Windows.Forms.Button btnkitapişlemleri;
        private System.Windows.Forms.Button btnAnasayfa;
        private System.Windows.Forms.Panel panelheader;
        private System.Windows.Forms.Label lblHoşgeldiniz;
        private System.Windows.Forms.Label lblheaderaçıklama;
    }
}

