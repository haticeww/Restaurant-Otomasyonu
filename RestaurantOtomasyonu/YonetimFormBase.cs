using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace RestaurantOtomasyonu
{
    /// <summary>
    /// Kayıt yönetimi (listeleme, ekleme, güncelleme, silme, arama) yapan formların
    /// ortak iskeletini oluşturan temel sınıf. Sol tarafta kayıt formu, sağ tarafta
    /// arama alanı ve DataGridView bulunur.
    /// </summary>
    public abstract class YonetimFormBase : Form, IYenilenebilir
    {
        protected static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

        protected Label lblBaslik;
        protected Label lblAltBaslik;
        protected Label lblDurum;
        protected Panel pnlSolKart;
        protected Panel pnlSagKart;
        protected TextBox txtArama;
        protected Button btnAra;
        protected Button btnYenile;
        protected Button btnKaydet;
        protected Button btnGuncelle;
        protected Button btnSil;
        protected Button btnTemizle;
        protected DataGridView grid;

        protected YonetimFormBase(string baslik, string altBaslik)
        {
            ShellKur(baslik, altBaslik);
        }

        /* ---------- Türetilen formların uygulaması gereken metotlar ---------- */

        public abstract void VerileriYenile();

        protected abstract void AramaYap();

        protected abstract void Kaydet();

        protected abstract void Guncelle();

        protected abstract void Sil();

        protected abstract void Temizle();

        /// <summary>
        /// Listedeki bir satıra tıklandığında çağrılır; türetilen form satır bilgilerini
        /// sol taraftaki giriş alanlarına doldurur.
        /// </summary>
        protected virtual void SeciliSatirDegisti(DataGridViewRow satir)
        {
        }

        /* ============================================================
           ORTAK İSKELET
           ============================================================ */

        private void ShellKur(string baslik, string altBaslik)
        {
            SuspendLayout();

            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Tema.ArkaPlan;
            ClientSize = new Size(1124, 820);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.None;
            Name = GetType().Name;
            Text = baslik;

            TableLayoutPanel kok = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Tema.ArkaPlan,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(26, 18, 26, 14),
                Margin = new Padding(0)
            };
            kok.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            kok.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            kok.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            kok.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));

            /* ---------- Sayfa başlığı ---------- */
            Panel baslikPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Tema.ArkaPlan,
                Margin = new Padding(0)
            };

            lblBaslik = new Label
            {
                AutoSize = true,
                Text = baslik,
                Font = Tema.BaslikFont,
                ForeColor = Tema.Metin,
                BackColor = Tema.ArkaPlan,
                Location = new Point(0, 0)
            };

            lblAltBaslik = new Label
            {
                AutoSize = true,
                Text = altBaslik,
                Font = Tema.AltBaslikFont,
                ForeColor = Tema.MetinSoluk,
                BackColor = Tema.ArkaPlan,
                Location = new Point(2, 42)
            };

            baslikPanel.Controls.Add(lblBaslik);
            baslikPanel.Controls.Add(lblAltBaslik);

            /* ---------- İçerik: sol form kartı + sağ liste kartı ---------- */
            TableLayoutPanel icerik = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Tema.ArkaPlan,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            icerik.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 348F));
            icerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            icerik.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pnlSolKart = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 16, 0),
                Padding = new Padding(0)
            };

            Label lblKartBaslik = new Label
            {
                AutoSize = true,
                Text = "Kayıt Bilgileri",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = Tema.Metin,
                BackColor = Color.White,
                Location = new Point(20, 16)
            };
            pnlSolKart.Controls.Add(lblKartBaslik);

            pnlSagKart = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            TableLayoutPanel sagYerlesim = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(18, 14, 18, 14),
                Margin = new Padding(0)
            };
            sagYerlesim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            sagYerlesim.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            sagYerlesim.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            sagYerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Panel listeBaslikPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0)
            };
            Label lblListeBaslik = new Label
            {
                AutoSize = true,
                Text = "Kayıt Listesi",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = Tema.Metin,
                BackColor = Color.White,
                Location = new Point(0, 0)
            };
            Label lblListeAlt = new Label
            {
                AutoSize = true,
                Text = "Bir satıra tıklayarak kaydı sol taraftaki forma aktarabilirsiniz.",
                Font = Tema.KucukFont,
                ForeColor = Tema.MetinSoluk,
                BackColor = Color.White,
                Location = new Point(1, 25)
            };
            listeBaslikPanel.Controls.Add(lblListeBaslik);
            listeBaslikPanel.Controls.Add(lblListeAlt);

            Panel aramaPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0)
            };

            txtArama = new TextBox { Location = new Point(0, 8), Width = 320 };
            Tema.InputStili(txtArama);

            btnAra = new Button { Text = "Ara", Size = new Size(84, 32), Location = new Point(330, 6) };
            Tema.ButonStili(btnAra, Tema.Vurgu);

            btnYenile = new Button { Text = "Yenile", Size = new Size(92, 32), Location = new Point(422, 6) };
            Tema.IkincilButonStili(btnYenile);

            aramaPanel.Controls.Add(txtArama);
            aramaPanel.Controls.Add(btnAra);
            aramaPanel.Controls.Add(btnYenile);

            aramaPanel.Resize += (s, e) =>
            {
                btnYenile.Left = Math.Max(0, aramaPanel.Width - btnYenile.Width);
                btnAra.Left = Math.Max(0, btnYenile.Left - 8 - btnAra.Width);
                txtArama.Width = Math.Max(80, btnAra.Left - 8);
            };

            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 6, 0, 0),
                BackgroundColor = Color.White
            };
            Tema.GridStili(grid);

            sagYerlesim.Controls.Add(listeBaslikPanel, 0, 0);
            sagYerlesim.Controls.Add(aramaPanel, 0, 1);
            sagYerlesim.Controls.Add(grid, 0, 2);
            pnlSagKart.Controls.Add(sagYerlesim);

            icerik.Controls.Add(pnlSolKart, 0, 0);
            icerik.Controls.Add(pnlSagKart, 1, 0);

            lblDurum = new Label
            {
                Dock = DockStyle.Fill,
                AutoSize = false,
                Text = "Hazır.",
                Font = Tema.KucukFont,
                ForeColor = Tema.MetinSoluk,
                BackColor = Tema.ArkaPlan,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0, 4, 0, 0)
            };

            kok.Controls.Add(baslikPanel, 0, 0);
            kok.Controls.Add(icerik, 0, 1);
            kok.Controls.Add(lblDurum, 0, 2);
            Controls.Add(kok);

            btnAra.Click += (s, e) => AramaYap();
            txtArama.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    AramaYap();
                }
            };
            btnYenile.Click += (s, e) =>
            {
                txtArama.Text = string.Empty;
                VerileriYenile();
            };
            grid.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < grid.Rows.Count)
                {
                    SeciliSatirDegisti(grid.Rows[e.RowIndex]);
                }
            };

            ResumeLayout();
        }

        /* ============================================================
           SOL KARTTAKİ ALANLAR VE BUTONLAR
           ============================================================ */

        protected Label EtiketEkle(Panel kart, string metin, int y, int x = 20)
        {
            Label lbl = new Label
            {
                Text = metin,
                AutoSize = true,
                Font = Tema.EtiketFont,
                ForeColor = Tema.EtiketRenk,
                BackColor = Color.White,
                Location = new Point(x, y)
            };
            kart.Controls.Add(lbl);
            return lbl;
        }

        protected Label IpucuEkle(Panel kart, string metin, int y, int x = 20)
        {
            Label lbl = new Label
            {
                Text = metin,
                AutoSize = false,
                Width = 292,
                Height = 20,
                Font = Tema.KucukFont,
                ForeColor = Tema.MetinSoluk,
                BackColor = Color.White,
                Location = new Point(x, y)
            };
            kart.Controls.Add(lbl);
            return lbl;
        }

        protected TextBox TextBoxEkle(Panel kart, int y, int x = 20, int genislik = 292)
        {
            TextBox tb = new TextBox { Location = new Point(x, y), Width = genislik };
            Tema.InputStili(tb);
            kart.Controls.Add(tb);
            return tb;
        }

        protected ComboBox ComboEkle(Panel kart, int y, int x = 20, int genislik = 292)
        {
            ComboBox cb = new ComboBox { Location = new Point(x, y), Width = genislik };
            Tema.ComboStili(cb);
            kart.Controls.Add(cb);
            return cb;
        }

        protected void TarihSaatKutusuEkle(Panel kart, int y, out DateTimePicker tarih, out DateTimePicker saat)
        {
            Font yaziTipi = new Font("Segoe UI", 10F);

            tarih = new DateTimePicker
            {
                Location = new Point(20, y),
                Width = 168,
                Format = DateTimePickerFormat.Short,
                Font = yaziTipi,
                Value = DateTime.Now
            };

            saat = new DateTimePicker
            {
                Location = new Point(194, y),
                Width = 118,
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true,
                Font = yaziTipi,
                Value = DateTime.Now
            };

            kart.Controls.Add(tarih);
            kart.Controls.Add(saat);
        }

        protected static DateTime TarihSaatBirlestir(DateTimePicker tarih, DateTimePicker saat)
        {
            return new DateTime(
                tarih.Value.Year,
                tarih.Value.Month,
                tarih.Value.Day,
                saat.Value.Hour,
                saat.Value.Minute,
                0);
        }

        protected void ButonlariYerlestir(int y)
        {
            int sutun1 = 20;
            int sutun2 = 171;
            int genislik = 141;
            int yukseklik = 38;

            btnKaydet = new Button
            {
                Text = "Kaydet",
                Location = new Point(sutun1, y),
                Size = new Size(genislik, yukseklik)
            };
            Tema.ButonStili(btnKaydet, Tema.Basari);

            btnGuncelle = new Button
            {
                Text = "Güncelle",
                Location = new Point(sutun2, y),
                Size = new Size(genislik, yukseklik)
            };
            Tema.ButonStili(btnGuncelle, Tema.Bilgi);

            btnSil = new Button
            {
                Text = "Sil",
                Location = new Point(sutun1, y + yukseklik + 10),
                Size = new Size(genislik, yukseklik)
            };
            Tema.ButonStili(btnSil, Tema.Tehlike);

            btnTemizle = new Button
            {
                Text = "Temizle",
                Location = new Point(sutun2, y + yukseklik + 10),
                Size = new Size(genislik, yukseklik)
            };
            Tema.IkincilButonStili(btnTemizle);

            pnlSolKart.Controls.Add(btnKaydet);
            pnlSolKart.Controls.Add(btnGuncelle);
            pnlSolKart.Controls.Add(btnSil);
            pnlSolKart.Controls.Add(btnTemizle);

            btnKaydet.Click += (s, e) => Kaydet();
            btnGuncelle.Click += (s, e) => Guncelle();
            btnSil.Click += (s, e) => Sil();
            btnTemizle.Click += (s, e) => Temizle();
        }

        /* ============================================================
           ORTAK YARDIMCILAR
           ============================================================ */

        /// <summary>
        /// ComboBox'ı saklı prosedürden gelen tablo ile doldurur ve başa
        /// "— Seçiniz —" satırı ekler. Ek sütunlar (ör. Fiyat) korunur.
        /// </summary>
        protected void ComboDoldur(
            ComboBox cb,
            DataTable kaynak,
            string degerUye,
            string gorunenUye,
            string bosMetin = "— Seçiniz —")
        {
            DataTable hedef = kaynak.Clone();
            hedef.Columns[degerUye].AllowDBNull = true;
            hedef.Columns[degerUye].Unique = false;

            if (!string.IsNullOrWhiteSpace(bosMetin))
            {
                DataRow bos = hedef.NewRow();
                bos[gorunenUye] = bosMetin;
                hedef.Rows.Add(bos);
            }

            foreach (DataRow satir in kaynak.Rows)
            {
                hedef.ImportRow(satir);
            }

            cb.DisplayMember = gorunenUye;
            cb.ValueMember = degerUye;
            cb.DataSource = hedef;
            cb.SelectedIndex = 0;
        }

        protected static int? SeciliId(ComboBox cb)
        {
            if (cb.SelectedValue == null || cb.SelectedValue == DBNull.Value)
            {
                return null;
            }

            return Convert.ToInt32(cb.SelectedValue);
        }

        protected static void ComboSifirla(ComboBox cb)
        {
            if (cb.Items.Count > 0)
            {
                cb.SelectedIndex = 0;
            }
        }

        protected void Durum(string mesaj, bool hata = false, bool basarili = false)
        {
            lblDurum.Text = mesaj;
            lblDurum.ForeColor = hata ? Tema.Tehlike : (basarili ? Tema.Basari : Tema.MetinSoluk);
        }

        /// <summary>
        /// Hata mesajını işlem günlüğüne yazar, durum çubuğunda gösterir ve kullanıcıya bildirir.
        /// </summary>
        protected void HataGoster(string islem, Exception ex)
        {
            string mesaj = ex.Message;
            IslemGunlugu.Yaz(islem, mesaj, false);
            Durum(islem + " başarısız: " + mesaj, true);
            MessageBox.Show(mesaj, "İşlem Gerçekleştirilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        protected void BasariGoster(string islem, string mesaj)
        {
            IslemGunlugu.Yaz(islem, mesaj, true);
            Durum(mesaj, false, true);
            MessageBox.Show(mesaj, "İşlem Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Form doğrulamasında yakalanan eksik/hatalı girişi işlem günlüğüne yazar,
        /// durum çubuğunda gösterir ve kullanıcıyı uyarır.
        /// </summary>
        protected void Uyari(string islem, string mesaj)
        {
            IslemGunlugu.Yaz(islem, mesaj, false);
            Durum(mesaj, true);
            MessageBox.Show(mesaj, "Eksik / Hatalı Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        protected void SecimUyarisi()
        {
            IslemGunlugu.Yaz("Kayıt Seçimi", "İşlem için listeden bir kayıt seçilmedi.", false);
            Durum("Önce listeden bir kayıt seçmelisiniz.", true);
            MessageBox.Show(
                "Lütfen önce sağdaki listeden işlem yapmak istediğiniz kaydı seçin.",
                "Kayıt Seçilmedi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        protected static bool BosMu(string metin)
        {
            return string.IsNullOrWhiteSpace(metin);
        }

        protected static void GridSecimiTemizle(DataGridView gridView)
        {
            gridView.ClearSelection();
        }

        protected static string Hucre(DataGridViewRow satir, string kolonAdi)
        {
            if (satir == null || !satir.DataGridView.Columns.Contains(kolonAdi))
            {
                return string.Empty;
            }

            object deger = satir.Cells[kolonAdi].Value;
            return deger == null || deger == DBNull.Value ? string.Empty : deger.ToString();
        }
    }
}
