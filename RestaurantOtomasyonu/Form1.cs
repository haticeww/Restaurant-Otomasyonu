using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace RestaurantOtomasyonu
{
    /// <summary>
    /// Ana form: sol taraftaki menü (kenar çubuğu) ve sağdaki içerik alanından oluşur.
    /// Sayfalar (formlar) içerik alanına gömülü olarak açılır; Genel Bakış sayfası
    /// dashboard kartlarını ve son kayıtları gösterir.
    /// </summary>
    public partial class Form1 : Form
    {
        private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

        private Panel panoPanel;
        private Label lblPanoTarih;
        private Label lblKpiCiroDeger;
        private Label lblKpiRezervasyonDeger;
        private Label lblKpiSiparisDeger;
        private Label lblKpiMasaDeger;
        private Label lblKpiMusteriDeger;
        private Label lblKpiUrunDeger;
        private DataGridView gridSonRezervasyonlar;
        private DataGridView gridSonSiparisler;

        private Form aktifForm;
        private string aktifSayfa;

        public Form1()
        {
            InitializeComponent();

            btnNavDashboard.Click += (s, e) => SayfaAc("dashboard");
            btnNavMasalar.Click += (s, e) => SayfaAc("masalar");
            btnNavMusteriler.Click += (s, e) => SayfaAc("musteriler");
            btnNavRezervasyonlar.Click += (s, e) => SayfaAc("rezervasyonlar");
            btnNavUrunler.Click += (s, e) => SayfaAc("urunler");
            btnNavSiparisler.Click += (s, e) => SayfaAc("siparisler");
            btnNavRaporlar.Click += (s, e) => SayfaAc("raporlar");

            Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            picLogo.Image = Tema.Ikon("logo");

            Tema.NavButonuStili(btnNavDashboard, "dashboard");
            Tema.NavButonuStili(btnNavMasalar, "tables");
            Tema.NavButonuStili(btnNavMusteriler, "customers");
            Tema.NavButonuStili(btnNavRezervasyonlar, "reservations");
            Tema.NavButonuStili(btnNavUrunler, "products");
            Tema.NavButonuStili(btnNavSiparisler, "orders");
            Tema.NavButonuStili(btnNavRaporlar, "reports");

            PanoyuKur();
            SayfaAc("dashboard");
        }

        /* ============================================================
           SAYFA GEÇİŞLERİ
           ============================================================ */

        /// <summary>
        /// İçerik alanında istenen sayfayı açar.
        /// Anahtarlar: dashboard, masalar, musteriler, rezervasyonlar, urunler, siparisler, raporlar
        /// </summary>
        public void SayfaAc(string anahtar)
        {
            string ana = (anahtar ?? string.Empty).Trim().ToLowerInvariant();
            if (ana == "genel bakis") ana = "dashboard";

            try
            {
                if (ana == "dashboard")
                {
                    PanoyuGoster();
                }
                else
                {
                    Form yeniForm;
                    switch (ana)
                    {
                        case "masalar":
                            yeniForm = new MasalarForm();
                            break;
                        case "musteriler":
                            yeniForm = new MusterilerForm();
                            break;
                        case "rezervasyonlar":
                            yeniForm = new RezervasyonlarForm();
                            break;
                        case "urunler":
                            yeniForm = new UrunlerForm();
                            break;
                        case "siparisler":
                            yeniForm = new SiparislerForm();
                            break;
                        case "raporlar":
                            yeniForm = new RaporlarForm();
                            break;
                        default:
                            return;
                    }

                    SayfayiYerlestir(yeniForm);
                    IYenilenebilir yenilenebilir = yeniForm as IYenilenebilir;
                    if (yenilenebilir != null)
                    {
                        yenilenebilir.VerileriYenile();
                    }
                }

                aktifSayfa = ana;
                NavDurumunuGuncelle();
                IslemGunlugu.Yaz("Sayfa Açma", ana, true);
            }
            catch (Exception ex)
            {
                IslemGunlugu.Yaz("Sayfa Açma", anahtar + ": " + ex.Message, false);
                MessageBox.Show(
                    "Sayfa açılırken bir hata oluştu:\n\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Açık olan Raporlar sayfasında istenen raporu görüntüler.
        /// </summary>
        public bool RaporSec(string anahtar)
        {
            RaporlarForm raporlar = aktifForm as RaporlarForm;
            if (raporlar == null)
            {
                return false;
            }

            raporlar.RaporSec(anahtar);
            return true;
        }

        /// <summary>
        /// Uygulamanın istemci alanının (menü + içerik) anlık görüntüsünü döndürür.
        /// Dokümantasyon / ekran görüntüsü aracı tarafından kullanılır.
        /// </summary>
        public Bitmap EkranGoruntusuAl()
        {
            Bitmap resim = new Bitmap(tableRoot.Width, tableRoot.Height);
            tableRoot.DrawToBitmap(resim, new Rectangle(0, 0, tableRoot.Width, tableRoot.Height));
            return resim;
        }

        private void SayfayiYerlestir(Form form)
        {
            panelContent.SuspendLayout();

            if (aktifForm != null)
            {
                panelContent.Controls.Remove(aktifForm);
                aktifForm.Dispose();
                aktifForm = null;
            }

            if (panoPanel != null)
            {
                panoPanel.Visible = false;
            }

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panelContent.Controls.Add(form);
            aktifForm = form;
            form.Show();
            form.BringToFront();

            panelContent.ResumeLayout();
        }

        private void PanoyuGoster()
        {
            panelContent.SuspendLayout();

            if (aktifForm != null)
            {
                panelContent.Controls.Remove(aktifForm);
                aktifForm.Dispose();
                aktifForm = null;
            }

            if (panoPanel == null)
            {
                PanoyuKur();
            }

            if (!panelContent.Controls.Contains(panoPanel))
            {
                panelContent.Controls.Add(panoPanel);
            }

            panoPanel.Visible = true;
            panoPanel.BringToFront();
            PanoyuYenile();

            panelContent.ResumeLayout();
        }

        private void NavDurumunuGuncelle()
        {
            Tema.NavButonuAktif(btnNavDashboard, aktifSayfa == "dashboard");
            Tema.NavButonuAktif(btnNavMasalar, aktifSayfa == "masalar");
            Tema.NavButonuAktif(btnNavMusteriler, aktifSayfa == "musteriler");
            Tema.NavButonuAktif(btnNavRezervasyonlar, aktifSayfa == "rezervasyonlar");
            Tema.NavButonuAktif(btnNavUrunler, aktifSayfa == "urunler");
            Tema.NavButonuAktif(btnNavSiparisler, aktifSayfa == "siparisler");
            Tema.NavButonuAktif(btnNavRaporlar, aktifSayfa == "raporlar");
        }

        /* ============================================================
           GENEL BAKIŞ (DASHBOARD)
           ============================================================ */

        private void PanoyuKur()
        {
            panoPanel = new Panel
            {
                BackColor = Tema.ArkaPlan,
                Dock = DockStyle.Fill,
                Padding = new Padding(26, 20, 26, 22),
                Visible = false
            };

            TableLayoutPanel kok = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Tema.ArkaPlan,
                ColumnCount = 1,
                RowCount = 3,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            kok.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            kok.RowStyles.Add(new RowStyle(SizeType.Absolute, 74F));
            kok.RowStyles.Add(new RowStyle(SizeType.Absolute, 252F));
            kok.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            /* ---------- Başlık ---------- */
            Panel baslikPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Tema.ArkaPlan,
                Margin = new Padding(0)
            };

            Label lblBaslik = new Label
            {
                Text = "Genel Bakış",
                AutoSize = true,
                Font = Tema.BaslikFont,
                ForeColor = Tema.Metin,
                Location = new Point(0, 0),
                BackColor = Tema.ArkaPlan
            };

            Label lblAltBaslik = new Label
            {
                Text = "Restoranınızın anlık durumu ve son hareketler",
                AutoSize = true,
                Font = Tema.AltBaslikFont,
                ForeColor = Tema.MetinSoluk,
                Location = new Point(2, 42),
                BackColor = Tema.ArkaPlan
            };

            lblPanoTarih = new Label
            {
                Text = string.Empty,
                AutoSize = true,
                Font = Tema.EtiketFont,
                ForeColor = Tema.MetinSoluk,
                BackColor = Tema.ArkaPlan,
                Location = new Point(700, 18)
            };

            baslikPanel.Resize += (s, e) =>
            {
                lblPanoTarih.Location = new Point(
                    Math.Max(0, baslikPanel.Width - lblPanoTarih.Width),
                    18);
            };

            baslikPanel.Controls.Add(lblBaslik);
            baslikPanel.Controls.Add(lblAltBaslik);
            baslikPanel.Controls.Add(lblPanoTarih);

            /* ---------- KPI kartları ---------- */
            TableLayoutPanel kartTablo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Tema.ArkaPlan,
                ColumnCount = 3,
                RowCount = 2,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            kartTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
            kartTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
            kartTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.334F));
            kartTablo.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            kartTablo.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            Panel kartCiro = KpiKartiOlustur("Toplam Ciro", "revenue", Tema.Basari, "Siparişlerden elde edilen gelir", out lblKpiCiroDeger);
            Panel kartRezervasyon = KpiKartiOlustur("Rezervasyon", "reservations", Tema.Mor, "Toplam rezervasyon kaydı", out lblKpiRezervasyonDeger);
            Panel kartSiparis = KpiKartiOlustur("Sipariş", "orders", Tema.Pembe, "Toplam sipariş satırı", out lblKpiSiparisDeger);
            Panel kartMasa = KpiKartiOlustur("Dolu Masa", "tables", Tema.Vurgu, "Dolu / toplam masa sayısı", out lblKpiMasaDeger);
            Panel kartMusteri = KpiKartiOlustur("Müşteri", "customers", Tema.Bilgi, "Kayıtlı müşteri sayısı", out lblKpiMusteriDeger);
            Panel kartUrun = KpiKartiOlustur("Ürün", "products", Tema.Turkuaz, "Menüdeki ürün çeşidi", out lblKpiUrunDeger);

            kartCiro.Margin = new Padding(0, 0, 14, 14);
            kartRezervasyon.Margin = new Padding(0, 0, 14, 14);
            kartSiparis.Margin = new Padding(14, 0, 0, 14);
            kartMasa.Margin = new Padding(0, 0, 14, 0);
            kartMusteri.Margin = new Padding(0, 0, 14, 0);
            kartUrun.Margin = new Padding(14, 0, 0, 0);

            kartTablo.Controls.Add(kartCiro, 0, 0);
            kartTablo.Controls.Add(kartRezervasyon, 1, 0);
            kartTablo.Controls.Add(kartSiparis, 2, 0);
            kartTablo.Controls.Add(kartMasa, 0, 1);
            kartTablo.Controls.Add(kartMusteri, 1, 1);
            kartTablo.Controls.Add(kartUrun, 2, 1);

            /* ---------- Son kayıtlar ---------- */
            TableLayoutPanel sonTablo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Tema.ArkaPlan,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            sonTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            sonTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            sonTablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Panel rezervasyonKarti = ListeKartiOlustur(
                "Son Rezervasyonlar",
                "En yeni 5 rezervasyon kaydı",
                "reservations",
                Tema.Mor,
                out gridSonRezervasyonlar);
            rezervasyonKarti.Margin = new Padding(0, 0, 8, 0);

            Panel siparisKarti = ListeKartiOlustur(
                "Son Siparişler",
                "En yeni 5 sipariş satırı",
                "orders",
                Tema.Pembe,
                out gridSonSiparisler);
            siparisKarti.Margin = new Padding(8, 0, 0, 0);

            sonTablo.Controls.Add(rezervasyonKarti, 0, 0);
            sonTablo.Controls.Add(siparisKarti, 1, 0);

            kok.Controls.Add(baslikPanel, 0, 0);
            kok.Controls.Add(kartTablo, 0, 1);
            kok.Controls.Add(sonTablo, 0, 2);

            panoPanel.Controls.Add(kok);
        }

        private Panel KpiKartiOlustur(
            string baslik,
            string ikonAdi,
            Color renk,
            string altYazi,
            out Label degerEtiketi)
        {
            Panel kart = new Panel
            {
                BackColor = Color.White,
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            Panel serit = new Panel
            {
                BackColor = renk,
                Dock = DockStyle.Left,
                Width = 6
            };

            Panel ikonKutu = new Panel
            {
                BackColor = renk,
                Size = new Size(44, 44),
                Location = new Point(200, 22)
            };

            PictureBox ikon = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Image = Tema.Ikon(ikonAdi),
                Padding = new Padding(9)
            };
            ikonKutu.Controls.Add(ikon);

            Label lblBaslik = new Label
            {
                Text = baslik.ToUpper(Turkce),
                AutoSize = true,
                Font = Tema.KartBaslikFont,
                ForeColor = Tema.MetinSoluk,
                BackColor = Color.White,
                Location = new Point(24, 14)
            };

            degerEtiketi = new Label
            {
                Text = "—",
                AutoSize = true,
                Font = Tema.KartDegerFont,
                ForeColor = Tema.Metin,
                BackColor = Color.White,
                Location = new Point(22, 34)
            };

            Label lblAlt = new Label
            {
                Text = altYazi,
                AutoSize = true,
                Font = Tema.KucukFont,
                ForeColor = Tema.MetinSoluk,
                BackColor = Color.White,
                Location = new Point(24, 84)
            };

            kart.Controls.Add(ikonKutu);
            kart.Controls.Add(lblBaslik);
            kart.Controls.Add(degerEtiketi);
            kart.Controls.Add(lblAlt);
            kart.Controls.Add(serit);

            kart.Resize += (s, e) =>
            {
                ikonKutu.Location = new Point(Math.Max(24, kart.Width - 64), 22);
            };

            return kart;
        }

        private Panel ListeKartiOlustur(
            string baslik,
            string altBaslik,
            string ikonAdi,
            Color renk,
            out DataGridView grid)
        {
            Panel kart = new Panel
            {
                BackColor = Color.White,
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            TableLayoutPanel yerlesim = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(18, 14, 18, 12),
                Margin = new Padding(0)
            };
            yerlesim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            yerlesim.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            yerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Panel baslikPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0)
            };

            Panel ikonKutu = new Panel
            {
                BackColor = renk,
                Size = new Size(34, 34),
                Location = new Point(0, 2)
            };
            PictureBox ikon = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Image = Tema.Ikon(ikonAdi),
                Padding = new Padding(7)
            };
            ikonKutu.Controls.Add(ikon);

            Label lblBaslik = new Label
            {
                Text = baslik,
                AutoSize = true,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = Tema.Metin,
                BackColor = Color.White,
                Location = new Point(46, 0)
            };

            Label lblAlt = new Label
            {
                Text = altBaslik,
                AutoSize = true,
                Font = Tema.KucukFont,
                ForeColor = Tema.MetinSoluk,
                BackColor = Color.White,
                Location = new Point(47, 24)
            };

            baslikPanel.Controls.Add(ikonKutu);
            baslikPanel.Controls.Add(lblBaslik);
            baslikPanel.Controls.Add(lblAlt);

            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                BackgroundColor = Color.White
            };
            Tema.GridStili(grid);

            yerlesim.Controls.Add(baslikPanel, 0, 0);
            yerlesim.Controls.Add(grid, 0, 1);
            kart.Controls.Add(yerlesim);

            return kart;
        }

        private static void KolonAgirlik(DataGridView gridView, string kolonAdi, float agirlik)
        {
            if (gridView.Columns.Contains(kolonAdi))
            {
                gridView.Columns[kolonAdi].FillWeight = agirlik;
            }
        }

        private void PanoyuYenile()
        {
            try
            {
                DataTable ozet = Veritabani.TabloGetir("sp_DashboardOzet");
                if (ozet.Rows.Count > 0)
                {
                    DataRow satir = ozet.Rows[0];
                    decimal ciro = Convert.ToDecimal(satir["ToplamCiro"]);
                    lblKpiCiroDeger.Text = ciro.ToString("N2", Turkce) + " ₺";
                    lblKpiRezervasyonDeger.Text = Convert.ToInt32(satir["RezervasyonSayisi"]).ToString("N0", Turkce);
                    lblKpiSiparisDeger.Text = Convert.ToInt32(satir["SiparisSayisi"]).ToString("N0", Turkce);
                    lblKpiMasaDeger.Text = string.Format(
                        Turkce,
                        "{0} / {1}",
                        Convert.ToInt32(satir["DoluMasaSayisi"]),
                        Convert.ToInt32(satir["MasaSayisi"]));
                    lblKpiMusteriDeger.Text = Convert.ToInt32(satir["MusteriSayisi"]).ToString("N0", Turkce);
                    lblKpiUrunDeger.Text = Convert.ToInt32(satir["UrunSayisi"]).ToString("N0", Turkce);
                }

                gridSonRezervasyonlar.DataSource = Veritabani.TabloGetir("sp_SonRezervasyonlar");
                gridSonRezervasyonlar.ClearSelection();
                Tema.GridStili(gridSonRezervasyonlar);
                Tema.Kolon(gridSonRezervasyonlar, "RezervasyonID", "No", true);
                Tema.Kolon(gridSonRezervasyonlar, "Musteri", "Müşteri");
                Tema.Kolon(gridSonRezervasyonlar, "MasaNo", "Masa", false, null, DataGridViewContentAlignment.MiddleCenter);
                Tema.Kolon(gridSonRezervasyonlar, "KisiSayisi", "Kişi", false, null, DataGridViewContentAlignment.MiddleCenter);
                Tema.Kolon(gridSonRezervasyonlar, "RezervasyonTarihi", "Tarih", false, "dd.MM.yyyy HH:mm");
                KolonAgirlik(gridSonRezervasyonlar, "Musteri", 32);
                KolonAgirlik(gridSonRezervasyonlar, "MasaNo", 13);
                KolonAgirlik(gridSonRezervasyonlar, "KisiSayisi", 13);
                KolonAgirlik(gridSonRezervasyonlar, "RezervasyonTarihi", 42);

                gridSonSiparisler.DataSource = Veritabani.TabloGetir("sp_SonSiparisler");
                gridSonSiparisler.ClearSelection();
                Tema.GridStili(gridSonSiparisler);
                Tema.Kolon(gridSonSiparisler, "SiparisID", "No", true);
                Tema.Kolon(gridSonSiparisler, "Musteri", "Müşteri");
                Tema.Kolon(gridSonSiparisler, "Urun", "Ürün");
                Tema.Kolon(gridSonSiparisler, "Adet", "Adet", false, null, DataGridViewContentAlignment.MiddleCenter);
                Tema.Kolon(gridSonSiparisler, "Tutar", "Tutar (₺)", false, "N2", DataGridViewContentAlignment.MiddleRight);
                Tema.Kolon(gridSonSiparisler, "SiparisTarihi", "Tarih", false, "dd.MM.yyyy HH:mm");
                KolonAgirlik(gridSonSiparisler, "Musteri", 20);
                KolonAgirlik(gridSonSiparisler, "Urun", 24);
                KolonAgirlik(gridSonSiparisler, "Adet", 8);
                KolonAgirlik(gridSonSiparisler, "Tutar", 14);
                KolonAgirlik(gridSonSiparisler, "SiparisTarihi", 28);

                lblPanoTarih.Text = DateTime.Now.ToString("dd MMMM yyyy dddd", Turkce);
                IslemGunlugu.Yaz("Genel Bakış", "Dashboard verileri yüklendi (özet kartları, son rezervasyonlar ve son siparişler).", true);
            }
            catch (Exception ex)
            {
                IslemGunlugu.Yaz("Genel Bakış", "Dashboard verileri yüklenemedi: " + ex.Message, false);
                MessageBox.Show(
                    "Genel Bakış verileri yüklenirken bir hata oluştu:\n\n" + ex.Message +
                    "\n\nSQL Server hizmetinin çalıştığını ve App.config bağlantı dizesini kontrol edin.",
                    "Veritabanı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
