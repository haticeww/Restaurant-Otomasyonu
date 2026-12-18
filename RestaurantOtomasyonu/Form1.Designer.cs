namespace RestaurantOtomasyonu
{
    partial class Form1
    {
        /// <summary>
        /// Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        /// <param name="disposing">yönetilen kaynaklar dispose edilmeliyse true; aksi halde false.</param>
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
        /// Tasarımcı desteği için gerekli metot - bu metodun içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.tableRoot = new System.Windows.Forms.TableLayoutPanel();
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblUygulamaAdi = new System.Windows.Forms.Label();
            this.lblUygulamaAlt = new System.Windows.Forms.Label();
            this.lblMenuBaslik = new System.Windows.Forms.Label();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.btnNavMasalar = new System.Windows.Forms.Button();
            this.btnNavMusteriler = new System.Windows.Forms.Button();
            this.btnNavRezervasyonlar = new System.Windows.Forms.Button();
            this.btnNavUrunler = new System.Windows.Forms.Button();
            this.btnNavSiparisler = new System.Windows.Forms.Button();
            this.btnNavRaporlar = new System.Windows.Forms.Button();
            this.panelSidebarAlt = new System.Windows.Forms.Panel();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.lblAltSurum = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.tableRoot.SuspendLayout();
            this.panelSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.panelSidebarAlt.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableRoot
            // 
            this.tableRoot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.tableRoot.ColumnCount = 2;
            this.tableRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 236F));
            this.tableRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableRoot.Controls.Add(this.panelSidebar, 0, 0);
            this.tableRoot.Controls.Add(this.panelContent, 1, 0);
            this.tableRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableRoot.Location = new System.Drawing.Point(0, 0);
            this.tableRoot.Margin = new System.Windows.Forms.Padding(0);
            this.tableRoot.Name = "tableRoot";
            this.tableRoot.RowCount = 1;
            this.tableRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableRoot.Size = new System.Drawing.Size(1360, 820);
            this.tableRoot.TabIndex = 0;
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.panelSidebar.Controls.Add(this.picLogo);
            this.panelSidebar.Controls.Add(this.lblUygulamaAdi);
            this.panelSidebar.Controls.Add(this.lblUygulamaAlt);
            this.panelSidebar.Controls.Add(this.lblMenuBaslik);
            this.panelSidebar.Controls.Add(this.btnNavDashboard);
            this.panelSidebar.Controls.Add(this.btnNavMasalar);
            this.panelSidebar.Controls.Add(this.btnNavMusteriler);
            this.panelSidebar.Controls.Add(this.btnNavRezervasyonlar);
            this.panelSidebar.Controls.Add(this.btnNavUrunler);
            this.panelSidebar.Controls.Add(this.btnNavSiparisler);
            this.panelSidebar.Controls.Add(this.btnNavRaporlar);
            this.panelSidebar.Controls.Add(this.panelSidebarAlt);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Margin = new System.Windows.Forms.Padding(0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(236, 820);
            this.panelSidebar.TabIndex = 0;
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Location = new System.Drawing.Point(18, 24);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(48, 48);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            // 
            // lblUygulamaAdi
            // 
            this.lblUygulamaAdi.AutoSize = true;
            this.lblUygulamaAdi.Font = new System.Drawing.Font("Segoe UI", 15.5F, System.Drawing.FontStyle.Bold);
            this.lblUygulamaAdi.ForeColor = System.Drawing.Color.White;
            this.lblUygulamaAdi.Location = new System.Drawing.Point(78, 22);
            this.lblUygulamaAdi.Name = "lblUygulamaAdi";
            this.lblUygulamaAdi.Size = new System.Drawing.Size(104, 30);
            this.lblUygulamaAdi.TabIndex = 1;
            this.lblUygulamaAdi.Text = "Restoran";
            // 
            // lblUygulamaAlt
            // 
            this.lblUygulamaAlt.AutoSize = true;
            this.lblUygulamaAlt.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblUygulamaAlt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblUygulamaAlt.Location = new System.Drawing.Point(80, 53);
            this.lblUygulamaAlt.Name = "lblUygulamaAlt";
            this.lblUygulamaAlt.Size = new System.Drawing.Size(85, 17);
            this.lblUygulamaAlt.TabIndex = 2;
            this.lblUygulamaAlt.Text = "Otomasyonu";
            // 
            // lblMenuBaslik
            // 
            this.lblMenuBaslik.AutoSize = true;
            this.lblMenuBaslik.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblMenuBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblMenuBaslik.Location = new System.Drawing.Point(22, 116);
            this.lblMenuBaslik.Name = "lblMenuBaslik";
            this.lblMenuBaslik.Size = new System.Drawing.Size(55, 13);
            this.lblMenuBaslik.TabIndex = 3;
            this.lblMenuBaslik.Text = "MENÜ";
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnNavDashboard.Location = new System.Drawing.Point(0, 144);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnNavDashboard.Size = new System.Drawing.Size(236, 44);
            this.btnNavDashboard.TabIndex = 4;
            this.btnNavDashboard.Text = "Genel Bakış";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.UseVisualStyleBackColor = false;
            // 
            // btnNavMasalar
            // 
            this.btnNavMasalar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnNavMasalar.FlatAppearance.BorderSize = 0;
            this.btnNavMasalar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavMasalar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnNavMasalar.Location = new System.Drawing.Point(0, 192);
            this.btnNavMasalar.Name = "btnNavMasalar";
            this.btnNavMasalar.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnNavMasalar.Size = new System.Drawing.Size(236, 44);
            this.btnNavMasalar.TabIndex = 5;
            this.btnNavMasalar.Text = "Masalar";
            this.btnNavMasalar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavMasalar.UseVisualStyleBackColor = false;
            // 
            // btnNavMusteriler
            // 
            this.btnNavMusteriler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnNavMusteriler.FlatAppearance.BorderSize = 0;
            this.btnNavMusteriler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavMusteriler.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnNavMusteriler.Location = new System.Drawing.Point(0, 240);
            this.btnNavMusteriler.Name = "btnNavMusteriler";
            this.btnNavMusteriler.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnNavMusteriler.Size = new System.Drawing.Size(236, 44);
            this.btnNavMusteriler.TabIndex = 6;
            this.btnNavMusteriler.Text = "Müşteriler";
            this.btnNavMusteriler.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavMusteriler.UseVisualStyleBackColor = false;
            // 
            // btnNavRezervasyonlar
            // 
            this.btnNavRezervasyonlar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnNavRezervasyonlar.FlatAppearance.BorderSize = 0;
            this.btnNavRezervasyonlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavRezervasyonlar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnNavRezervasyonlar.Location = new System.Drawing.Point(0, 288);
            this.btnNavRezervasyonlar.Name = "btnNavRezervasyonlar";
            this.btnNavRezervasyonlar.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnNavRezervasyonlar.Size = new System.Drawing.Size(236, 44);
            this.btnNavRezervasyonlar.TabIndex = 7;
            this.btnNavRezervasyonlar.Text = "Rezervasyonlar";
            this.btnNavRezervasyonlar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavRezervasyonlar.UseVisualStyleBackColor = false;
            // 
            // btnNavUrunler
            // 
            this.btnNavUrunler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnNavUrunler.FlatAppearance.BorderSize = 0;
            this.btnNavUrunler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavUrunler.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnNavUrunler.Location = new System.Drawing.Point(0, 336);
            this.btnNavUrunler.Name = "btnNavUrunler";
            this.btnNavUrunler.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnNavUrunler.Size = new System.Drawing.Size(236, 44);
            this.btnNavUrunler.TabIndex = 8;
            this.btnNavUrunler.Text = "Ürünler";
            this.btnNavUrunler.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavUrunler.UseVisualStyleBackColor = false;
            // 
            // btnNavSiparisler
            // 
            this.btnNavSiparisler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnNavSiparisler.FlatAppearance.BorderSize = 0;
            this.btnNavSiparisler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavSiparisler.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnNavSiparisler.Location = new System.Drawing.Point(0, 384);
            this.btnNavSiparisler.Name = "btnNavSiparisler";
            this.btnNavSiparisler.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnNavSiparisler.Size = new System.Drawing.Size(236, 44);
            this.btnNavSiparisler.TabIndex = 9;
            this.btnNavSiparisler.Text = "Siparişler";
            this.btnNavSiparisler.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavSiparisler.UseVisualStyleBackColor = false;
            // 
            // btnNavRaporlar
            // 
            this.btnNavRaporlar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnNavRaporlar.FlatAppearance.BorderSize = 0;
            this.btnNavRaporlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavRaporlar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnNavRaporlar.Location = new System.Drawing.Point(0, 432);
            this.btnNavRaporlar.Name = "btnNavRaporlar";
            this.btnNavRaporlar.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnNavRaporlar.Size = new System.Drawing.Size(236, 44);
            this.btnNavRaporlar.TabIndex = 10;
            this.btnNavRaporlar.Text = "Raporlar";
            this.btnNavRaporlar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavRaporlar.UseVisualStyleBackColor = false;
            // 
            // panelSidebarAlt
            // 
            this.panelSidebarAlt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(16)))), ((int)(((byte)(31)))));
            this.panelSidebarAlt.Controls.Add(this.lblAltBaslik);
            this.panelSidebarAlt.Controls.Add(this.lblAltSurum);
            this.panelSidebarAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelSidebarAlt.Location = new System.Drawing.Point(0, 736);
            this.panelSidebarAlt.Name = "panelSidebarAlt";
            this.panelSidebarAlt.Size = new System.Drawing.Size(236, 84);
            this.panelSidebarAlt.TabIndex = 11;
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblAltBaslik.Location = new System.Drawing.Point(20, 20);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(112, 15);
            this.lblAltBaslik.TabIndex = 0;
            this.lblAltBaslik.Text = "VTYS Final Projesi";
            // 
            // lblAltSurum
            // 
            this.lblAltSurum.AutoSize = true;
            this.lblAltSurum.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblAltSurum.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblAltSurum.Location = new System.Drawing.Point(20, 42);
            this.lblAltSurum.Name = "lblAltSurum";
            this.lblAltSurum.Size = new System.Drawing.Size(178, 13);
            this.lblAltSurum.TabIndex = 1;
            this.lblAltSurum.Text = "Restoran Otomasyonu • 2026";
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(236, 0);
            this.panelContent.Margin = new System.Windows.Forms.Padding(0);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(1124, 820);
            this.panelContent.TabIndex = 1;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1360, 820);
            this.Controls.Add(this.tableRoot);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.MinimumSize = new System.Drawing.Size(1220, 740);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Restoran Rezervasyon ve Sipariş Otomasyonu";
            this.tableRoot.ResumeLayout(false);
            this.panelSidebar.ResumeLayout(false);
            this.panelSidebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.panelSidebarAlt.ResumeLayout(false);
            this.panelSidebarAlt.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableRoot;
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblUygulamaAdi;
        private System.Windows.Forms.Label lblUygulamaAlt;
        private System.Windows.Forms.Label lblMenuBaslik;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnNavMasalar;
        private System.Windows.Forms.Button btnNavMusteriler;
        private System.Windows.Forms.Button btnNavRezervasyonlar;
        private System.Windows.Forms.Button btnNavUrunler;
        private System.Windows.Forms.Button btnNavSiparisler;
        private System.Windows.Forms.Button btnNavRaporlar;
        private System.Windows.Forms.Panel panelSidebarAlt;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Label lblAltSurum;
        private System.Windows.Forms.Panel panelContent;
    }
}
