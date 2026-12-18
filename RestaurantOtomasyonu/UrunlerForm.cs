using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace RestaurantOtomasyonu
{
    /// <summary>
    /// Ürünler (menü) sayfası: ürün ekleme, güncelleme, silme, listeleme ve arama.
    /// </summary>
    public partial class UrunlerForm : YonetimFormBase
    {
        private TextBox txtUrunAdi;
        private TextBox txtKategori;
        private TextBox txtFiyat;
        private int? seciliUrunId;

        public UrunlerForm()
            : base(
                "Ürünler",
                "Menüdeki ürünleri ekleyin, güncelleyin veya silin. Siparişi olan ürünler silinemez.")
        {
            AutoScaleMode = AutoScaleMode.Font;

            EtiketEkle(pnlSolKart, "ÜRÜN ADI", 54);
            txtUrunAdi = TextBoxEkle(pnlSolKart, 76);

            EtiketEkle(pnlSolKart, "KATEGORİ", 118);
            txtKategori = TextBoxEkle(pnlSolKart, 140);

            EtiketEkle(pnlSolKart, "FİYAT (TL)", 182);
            txtFiyat = TextBoxEkle(pnlSolKart, 204);

            ButonlariYerlestir(252);

            Label not = IpucuEkle(
                pnlSolKart,
                "Kategori örnekleri: Çorba, Salata, Ana Yemek, Kebap & Izgara, Pizza, Tatlı, İçecek.\r\n" +
                "Fiyat 0 veya daha büyük olmalıdır (örn. 280 veya 280,50).\r\n" +
                "Siparişi bulunan ürünlerin silinmesi veritabanı tarafından engellenir.",
                354);
            not.Height = 104;
        }

        public override void VerileriYenile()
        {
            try
            {
                DataTable tablo = Veritabani.TabloGetir("sp_UrunListele");
                TabloyuBagla(tablo);
                Durum(string.Format(Turkce, "{0} ürün listelendi.", tablo.Rows.Count));
                IslemGunlugu.Yaz("Ürün Listeleme", tablo.Rows.Count + " kayıt listelendi.", true);
            }
            catch (Exception ex)
            {
                HataGoster("Ürün Listeleme", ex);
            }
        }

        private void TabloyuBagla(DataTable tablo)
        {
            grid.DataSource = tablo;
            grid.ClearSelection();

            Tema.Kolon(grid, "UrunID", "No", true);
            Tema.Kolon(grid, "UrunAdi", "Ürün Adı");
            Tema.Kolon(grid, "Kategori", "Kategori");
            Tema.Kolon(grid, "Fiyat", "Fiyat (₺)", false, "N2", DataGridViewContentAlignment.MiddleRight);

            seciliUrunId = null;
        }

        protected override void AramaYap()
        {
            try
            {
                string arama = txtArama.Text.Trim();
                DataTable tablo = Veritabani.TabloGetir("sp_UrunAra", Veritabani.Param("@Arama", arama));
                TabloyuBagla(tablo);

                if (arama.Length > 0)
                {
                    IslemGunlugu.Yaz("Ürün Arama", "Arama metni: \"" + arama + "\" • " + tablo.Rows.Count + " sonuç", true);
                }

                Durum(string.Format(Turkce, "Arama sonucunda {0} ürün bulundu.", tablo.Rows.Count));
            }
            catch (Exception ex)
            {
                HataGoster("Ürün Arama", ex);
            }
        }

        private static bool FiyatCoz(string metin, out decimal fiyat)
        {
            string temiz = (metin ?? string.Empty).Trim().Replace(" ", string.Empty).Replace("₺", string.Empty).Replace("TL", string.Empty);
            if (temiz.Contains(","))
            {
                temiz = temiz.Replace(".", string.Empty).Replace(",", ".");
            }

            return decimal.TryParse(
                temiz,
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture,
                out fiyat);
        }

        private bool GirdileriDogrula(string islem, out string urunAdi, out string kategori, out decimal fiyat)
        {
            urunAdi = txtUrunAdi.Text.Trim();
            kategori = txtKategori.Text.Trim();
            fiyat = 0m;

            if (urunAdi.Length == 0)
            {
                Uyari(islem, "Lütfen ürünün adını girin.");
                txtUrunAdi.Focus();
                return false;
            }

            if (kategori.Length == 0)
            {
                Uyari(islem, "Lütfen ürünün kategorisini girin (örn. Çorba, Ana Yemek, Tatlı).");
                txtKategori.Focus();
                return false;
            }

            if (!FiyatCoz(txtFiyat.Text, out fiyat) || fiyat < 0)
            {
                Uyari(islem, "Fiyat 0 veya daha büyük bir sayı olmalıdır (örn. 280 veya 280,50).");
                txtFiyat.Focus();
                return false;
            }

            return true;
        }

        protected override void Kaydet()
        {
            string urunAdi;
            string kategori;
            decimal fiyat;

            if (!GirdileriDogrula("Ürün Ekleme", out urunAdi, out kategori, out fiyat))
            {
                return;
            }

            try
            {
                object yeniId = Veritabani.TekDegerGetir(
                    "sp_UrunEkle",
                    Veritabani.Param("@UrunAdi", urunAdi),
                    Veritabani.Param("@Kategori", kategori),
                    Veritabani.ParaParam("@Fiyat", fiyat));

                Temizle();
                VerileriYenile();
                BasariGoster("Ürün Ekleme", "Ürün başarıyla eklendi: " + urunAdi + " (Kayıt ID: " + yeniId + ").");
            }
            catch (Exception ex)
            {
                HataGoster("Ürün Ekleme", ex);
            }
        }

        protected override void Guncelle()
        {
            if (!seciliUrunId.HasValue)
            {
                SecimUyarisi();
                return;
            }

            string urunAdi;
            string kategori;
            decimal fiyat;

            if (!GirdileriDogrula("Ürün Güncelleme", out urunAdi, out kategori, out fiyat))
            {
                return;
            }

            try
            {
                Veritabani.TekDegerGetir(
                    "sp_UrunGuncelle",
                    Veritabani.Param("@UrunID", seciliUrunId.Value),
                    Veritabani.Param("@UrunAdi", urunAdi),
                    Veritabani.Param("@Kategori", kategori),
                    Veritabani.ParaParam("@Fiyat", fiyat));

                Temizle();
                VerileriYenile();
                BasariGoster("Ürün Güncelleme", "Ürün bilgileri başarıyla güncellendi.");
            }
            catch (Exception ex)
            {
                HataGoster("Ürün Güncelleme", ex);
            }
        }

        protected override void Sil()
        {
            if (!seciliUrunId.HasValue)
            {
                SecimUyarisi();
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "\"" + txtUrunAdi.Text.Trim() + "\" ürünü silinsin mi?\r\n\r\nSiparişi olan ürünler silinemez.",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Veritabani.TekDegerGetir("sp_UrunSil", Veritabani.Param("@UrunID", seciliUrunId.Value));
                Temizle();
                VerileriYenile();
                BasariGoster("Ürün Silme", "Ürün başarıyla silindi.");
            }
            catch (Exception ex)
            {
                HataGoster("Ürün Silme", ex);
            }
        }

        protected override void Temizle()
        {
            seciliUrunId = null;
            txtUrunAdi.Clear();
            txtKategori.Clear();
            txtFiyat.Clear();
            grid.ClearSelection();
            Durum("Form temizlendi.");
        }

        protected override void SeciliSatirDegisti(DataGridViewRow satir)
        {
            try
            {
                seciliUrunId = Convert.ToInt32(Hucre(satir, "UrunID"));
                txtUrunAdi.Text = Hucre(satir, "UrunAdi");
                txtKategori.Text = Hucre(satir, "Kategori");

                object fiyatDegeri = satir.Cells["Fiyat"].Value;
                if (fiyatDegeri != null && fiyatDegeri != DBNull.Value)
                {
                    txtFiyat.Text = Convert.ToDecimal(fiyatDegeri).ToString("0.00", CultureInfo.InvariantCulture);
                }
                else
                {
                    txtFiyat.Clear();
                }

                Durum("\"" + txtUrunAdi.Text + "\" seçildi. Bilgileri düzenleyip Güncelle'ye basabilirsiniz.");
            }
            catch (Exception ex)
            {
                HataGoster("Satır Seçimi", ex);
            }
        }
    }
}
