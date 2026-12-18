using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace RestaurantOtomasyonu
{
    /// <summary>
    /// Raporlar sayfası: özel sorgular (en pahalı ürün, en çok ürün satın alan müşteri,
    /// müşteri harcama raporu, en popüler masa, en çok satan ürünler, kategori gelir raporu)
    /// saklı prosedürler çağrılarak görüntülenir.
    /// </summary>
    public partial class RaporlarForm : Form, IYenilenebilir
    {
        private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

        private readonly Dictionary<string, Button> raporButonlari = new Dictionary<string, Button>();
        private Label lblDurum;
        private Label lblRaporBaslik;
        private Label lblRaporAciklama;
        private Label lblSpAdi;
        private Panel raporBaslikPanel;
        private DataGridView grid;
        private string aktifRapor = "enpahali";

        public RaporlarForm()
        {
            Kurulum();
        }

        private void Kurulum()
        {
            SuspendLayout();

            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Tema.ArkaPlan;
            ClientSize = new Size(1124, 820);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.None;
            Name = "RaporlarForm";
            Text = "Raporlar";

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

            baslikPanel.Controls.Add(new Label
            {
                AutoSize = true,
                Text = "Raporlar",
                Font = Tema.BaslikFont,
                ForeColor = Tema.Metin,
                BackColor = Tema.ArkaPlan,
                Location = new Point(0, 0)
            });

            baslikPanel.Controls.Add(new Label
            {
                AutoSize = true,
                Text = "Özel sorgular ve özet raporlar — tümü saklı prosedürlerle hazırlanır.",
                Font = Tema.AltBaslikFont,
                ForeColor = Tema.MetinSoluk,
                BackColor = Tema.ArkaPlan,
                Location = new Point(2, 42)
            });

            /* ---------- İçerik ---------- */
            TableLayoutPanel icerik = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Tema.ArkaPlan,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            icerik.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300F));
            icerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            icerik.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            /* Sol: rapor listesi kartı */
            Panel solKart = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 16, 0)
            };

            solKart.Controls.Add(new Label
            {
                AutoSize = true,
                Text = "Rapor Listesi",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = Tema.Metin,
                BackColor = Color.White,
                Location = new Point(18, 16)
            });

            solKart.Controls.Add(new Label
            {
                AutoSize = true,
                Text = "Görüntülemek istediğiniz raporu seçin.",
                Font = Tema.KucukFont,
                ForeColor = Tema.MetinSoluk,
                BackColor = Color.White,
                Location = new Point(19, 42)
            });

            RaporButonuEkle(solKart, "enpahali", "En Pahalı Ürün", 76);
            RaporButonuEkle(solKart, "encokmusteri", "En Çok Ürün Alan Müşteri", 124);
            RaporButonuEkle(solKart, "musteriharcama", "Müşteri Harcama Raporu", 172);
            RaporButonuEkle(solKart, "populermasa", "En Popüler Masa", 220);
            RaporButonuEkle(solKart, "encoksatan", "En Çok Satan Ürünler (5)", 268);
            RaporButonuEkle(solKart, "kategorigelir", "Kategori Gelir Raporu", 316);

            Label not = new Label
            {
                Text = "Raporların tamamı veritabanındaki saklı prosedürlerden (CommandType.StoredProcedure) çağrılır; uygulama içinde rapor SQL'i yazılmaz.",
                Font = Tema.KucukFont,
                ForeColor = Tema.MetinSoluk,
                BackColor = Color.White,
                Location = new Point(19, 384),
                Size = new Size(246, 84)
            };
            solKart.Controls.Add(not);

            /* Sağ: sonuç kartı */
            Panel sagKart = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0)
            };

            TableLayoutPanel sagYerlesim = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(18, 14, 18, 14),
                Margin = new Padding(0)
            };
            sagYerlesim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            sagYerlesim.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            sagYerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            raporBaslikPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0)
            };

            lblRaporBaslik = new Label
            {
                AutoSize = true,
                Text = "Rapor",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = Tema.Metin,
                BackColor = Color.White,
                Location = new Point(0, 0)
            };

            lblRaporAciklama = new Label
            {
                AutoSize = true,
                Text = string.Empty,
                Font = Tema.KucukFont,
                ForeColor = Tema.MetinSoluk,
                BackColor = Color.White,
                Location = new Point(1, 27)
            };

            lblSpAdi = new Label
            {
                AutoSize = true,
                Text = string.Empty,
                Font = new Font("Consolas", 9.5F, FontStyle.Bold),
                ForeColor = Tema.VurguKoyu,
                BackColor = Tema.VurguAcik,
                Padding = new Padding(8, 4, 8, 4),
                Location = new Point(520, 4)
            };

            raporBaslikPanel.Resize += (s, e) => SpEtiketiniYerlestir();

            raporBaslikPanel.Controls.Add(lblRaporBaslik);
            raporBaslikPanel.Controls.Add(lblRaporAciklama);
            raporBaslikPanel.Controls.Add(lblSpAdi);

            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 6, 0, 0),
                BackgroundColor = Color.White
            };
            Tema.GridStili(grid);

            sagYerlesim.Controls.Add(raporBaslikPanel, 0, 0);
            sagYerlesim.Controls.Add(grid, 0, 1);
            sagKart.Controls.Add(sagYerlesim);

            icerik.Controls.Add(solKart, 0, 0);
            icerik.Controls.Add(sagKart, 1, 0);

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

            ResumeLayout();
        }

        private void RaporButonuEkle(Panel kart, string anahtar, string metin, int y)
        {
            Button btn = new Button
            {
                Text = metin,
                Location = new Point(18, y),
                Size = new Size(248, 40),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s, e) => RaporGoster(anahtar);

            raporButonlari[anahtar] = btn;
            kart.Controls.Add(btn);
        }

        private void RaporButonlariniGuncelle()
        {
            foreach (KeyValuePair<string, Button> cift in raporButonlari)
            {
                Button btn = cift.Value;
                bool aktif = cift.Key == aktifRapor;

                if (aktif)
                {
                    btn.BackColor = Tema.Vurgu;
                    btn.ForeColor = Color.White;
                    btn.Font = Tema.NavFontBold;
                    btn.FlatAppearance.MouseOverBackColor = Tema.VurguKoyu;
                    btn.FlatAppearance.MouseDownBackColor = Tema.VurguKoyu;
                }
                else
                {
                    btn.BackColor = Color.FromArgb(241, 245, 249);
                    btn.ForeColor = Tema.Metin;
                    btn.Font = Tema.NavFont;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(226, 232, 240);
                    btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(203, 213, 225);
                }
            }
        }

        public void VerileriYenile()
        {
            RaporGoster(aktifRapor);
        }

        /// <summary>
        /// Belirtilen raporu görüntüler (enpahali, encokmusteri, musteriharcama,
        /// populermasa, encoksatan, kategorigelir).
        /// </summary>
        public void RaporSec(string anahtar)
        {
            RaporGoster(anahtar);
        }

        private void RaporGoster(string anahtar)
        {
            aktifRapor = anahtar;

            string baslik;
            string aciklama;
            string prosedur;

            switch (anahtar)
            {
                case "encokmusteri":
                    baslik = "En Çok Ürün Satın Alan Müşteri";
                    aciklama = "Siparişlerde en fazla ürün adedine sahip müşteri ve toplam harcaması.";
                    prosedur = "sp_EnCokUrunSatinAlanMusteri";
                    break;
                case "musteriharcama":
                    baslik = "Müşteri Harcama Raporu";
                    aciklama = "Tüm müşterilerin rezervasyon sayısı, aldığı ürün adedi ve toplam harcaması.";
                    prosedur = "sp_MusteriHarcamaRaporu";
                    break;
                case "populermasa":
                    baslik = "En Popüler Masa";
                    aciklama = "En çok rezervasyon alan masa, bölümü ve toplam kişi sayısı.";
                    prosedur = "sp_EnPopulerMasa";
                    break;
                case "encoksatan":
                    baslik = "En Çok Satan Ürünler (İlk 5)";
                    aciklama = "Satılan adede göre en çok tercih edilen ilk 5 ürün ve toplam gelirleri.";
                    prosedur = "sp_EnCokSatanUrunler";
                    break;
                case "kategorigelir":
                    baslik = "Kategori Gelir Raporu";
                    aciklama = "Ürün kategorilerine göre sipariş sayısı, satılan adet ve toplam gelir.";
                    prosedur = "sp_KategoriGelirRaporu";
                    break;
                default:
                    anahtar = "enpahali";
                    aktifRapor = "enpahali";
                    baslik = "En Pahalı Ürün";
                    aciklama = "Menüdeki en yüksek fiyatlı ürünün adı, kategorisi ve fiyatı.";
                    prosedur = "sp_EnPahaliUrun";
                    break;
            }

            RaporButonlariniGuncelle();

            try
            {
                DataTable tablo = Veritabani.TabloGetir(prosedur);
                grid.DataSource = tablo;
                grid.ClearSelection();

                KolonlariBicimle(anahtar);

                lblRaporBaslik.Text = baslik;
                lblRaporAciklama.Text = aciklama;
                lblSpAdi.Text = prosedur;
                SpEtiketiniYerlestir();

                IslemGunlugu.Yaz("Rapor", baslik + " (" + prosedur + ") • " + tablo.Rows.Count + " satır", true);
                lblDurum.Text = string.Format(Turkce, "{0} raporu getirildi • {1} satır görüntüleniyor.", baslik, tablo.Rows.Count);
                lblDurum.ForeColor = Tema.MetinSoluk;
            }
            catch (Exception ex)
            {
                IslemGunlugu.Yaz("Rapor", baslik + ": " + ex.Message, false);
                lblDurum.Text = "Rapor getirilemedi: " + ex.Message;
                lblDurum.ForeColor = Tema.Tehlike;
                MessageBox.Show(ex.Message, "Rapor Getirilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SpEtiketiniYerlestir()
        {
            if (raporBaslikPanel != null && lblSpAdi != null)
            {
                lblSpAdi.Location = new Point(
                    Math.Max(0, raporBaslikPanel.Width - lblSpAdi.Width),
                    2);
            }
        }

        private void KolonlariBicimle(string anahtar)
        {
            Tema.TabloOtomatikBicimle(grid);

            switch (anahtar)
            {
                case "enpahali":
                    KolonGizle("UrunID");
                    KolonAgirlik("Ürün Adı", 40);
                    KolonAgirlik("Kategori", 35);
                    KolonAgirlik("Fiyat", 25);
                    break;

                case "encokmusteri":
                    KolonGizle("MusteriID");
                    KolonAgirlik("Müşteri", 34);
                    KolonAgirlik("Telefon", 22);
                    KolonAgirlik("Toplam Ürün Adedi", 22);
                    KolonAgirlik("Toplam Harcama", 22);
                    break;

                case "musteriharcama":
                    KolonGizle("MusteriID");
                    KolonAgirlik("Müşteri", 30);
                    KolonAgirlik("Telefon", 20);
                    KolonAgirlik("Rezervasyon Sayısı", 16);
                    KolonAgirlik("Toplam Ürün Adedi", 17);
                    KolonAgirlik("Toplam Harcama", 17);
                    break;

                case "populermasa":
                    KolonGizle("MasaID");
                    KolonAgirlik("Masa No", 17);
                    KolonAgirlik("Kategori", 33);
                    KolonAgirlik("Rezervasyon Sayısı", 25);
                    KolonAgirlik("Toplam Kişi Sayısı", 25);
                    break;

                case "encoksatan":
                    KolonGizle("UrunID");
                    KolonAgirlik("Ürün Adı", 38);
                    KolonAgirlik("Kategori", 26);
                    KolonAgirlik("Satılan Adet", 18);
                    KolonAgirlik("Toplam Gelir", 18);
                    break;

                case "kategorigelir":
                    KolonAgirlik("Kategori", 40);
                    KolonAgirlik("Sipariş Sayısı", 20);
                    KolonAgirlik("Satılan Adet", 20);
                    KolonAgirlik("Toplam Gelir", 20);
                    break;
            }
        }

        private void KolonGizle(string ad)
        {
            if (grid.Columns.Contains(ad))
            {
                grid.Columns[ad].Visible = false;
            }
        }

        private void KolonAgirlik(string ad, float agirlik)
        {
            if (grid.Columns.Contains(ad))
            {
                grid.Columns[ad].FillWeight = agirlik;
            }
        }
    }
}
