using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace RestaurantOtomasyonu
{
    /// <summary>
    /// Siparişler sayfası: bir rezervasyona ürün eklenerek sipariş oluşturulur.
    /// Tahmini tutar (adet x ürün fiyatı) anlık olarak hesaplanıp gösterilir.
    /// </summary>
    public partial class SiparislerForm : YonetimFormBase
    {
        private ComboBox cbRezervasyon;
        private ComboBox cbUrun;
        private TextBox txtAdet;
        private DateTimePicker dtpTarih;
        private DateTimePicker dtpSaat;
        private Label lblTutar;
        private int? seciliSiparisId;
        private bool yukleniyor;

        public SiparislerForm()
            : base(
                "Siparişler",
                "Rezervasyonlara ürün ekleyerek sipariş oluşturun. Tutarlar ürün fiyatına göre otomatik hesaplanır.")
        {
            AutoScaleMode = AutoScaleMode.Font;

            EtiketEkle(pnlSolKart, "REZERVASYON", 54);
            cbRezervasyon = ComboEkle(pnlSolKart, 76);

            EtiketEkle(pnlSolKart, "ÜRÜN", 118);
            cbUrun = ComboEkle(pnlSolKart, 140);

            EtiketEkle(pnlSolKart, "ADET", 182);
            txtAdet = TextBoxEkle(pnlSolKart, 204);

            EtiketEkle(pnlSolKart, "SİPARİŞ TARİHİ VE SAATİ", 246);
            TarihSaatKutusuEkle(pnlSolKart, 268, out dtpTarih, out dtpSaat);

            EtiketEkle(pnlSolKart, "TAHMİNİ TUTAR", 310);
            lblTutar = new Label
            {
                Location = new Point(20, 334),
                Size = new Size(292, 40),
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Tema.VurguKoyu,
                BackColor = Tema.VurguAcik,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 12, 0),
                Text = "0,00 ₺"
            };
            pnlSolKart.Controls.Add(lblTutar);

            ButonlariYerlestir(394);

            Label not = IpucuEkle(
                pnlSolKart,
                "Tahmini tutar = Adet × ürün fiyatı (bilgilendirme amaçlıdır).\r\n" +
                "Listede bir sipariş satırına tıklayarak bilgilerini buraya aktarabilirsiniz.",
                498);
            not.Height = 66;

            cbUrun.SelectedIndexChanged += (s, e) => TutarGuncelle();
            txtAdet.TextChanged += (s, e) => TutarGuncelle();
        }

        public override void VerileriYenile()
        {
            try
            {
                yukleniyor = true;
                ComboDoldur(cbRezervasyon, Veritabani.TabloGetir("sp_RezervasyonSecimListesi"), "RezervasyonID", "RezervasyonBilgi");
                ComboDoldur(cbUrun, Veritabani.TabloGetir("sp_UrunSecimListesi"), "UrunID", "UrunBilgi");
                yukleniyor = false;

                DataTable tablo = Veritabani.TabloGetir("sp_SiparisListele");
                TabloyuBagla(tablo);
                IslemGunlugu.Yaz("Sipariş Listeleme", tablo.Rows.Count + " kayıt listelendi.", true);
                TutarGuncelle();
            }
            catch (Exception ex)
            {
                yukleniyor = false;
                HataGoster("Sipariş Listeleme", ex);
            }
        }

        private void TabloyuBagla(DataTable tablo)
        {
            grid.DataSource = tablo;
            grid.ClearSelection();

            Tema.Kolon(grid, "SiparisID", "No", true);
            Tema.Kolon(grid, "RezervasyonID", "Rezervasyon ID", true);
            Tema.Kolon(grid, "Musteri", "Müşteri");
            Tema.Kolon(grid, "MasaNo", "Masa", false, null, DataGridViewContentAlignment.MiddleCenter);
            Tema.Kolon(grid, "UrunID", "Ürün ID", true);
            Tema.Kolon(grid, "Urun", "Ürün");
            Tema.Kolon(grid, "BirimFiyat", "Birim Fiyat", false, "N2", DataGridViewContentAlignment.MiddleRight);
            Tema.Kolon(grid, "Adet", "Adet", false, null, DataGridViewContentAlignment.MiddleCenter);
            Tema.Kolon(grid, "Tutar", "Tutar (₺)", false, "N2", DataGridViewContentAlignment.MiddleRight);
            Tema.Kolon(grid, "SiparisTarihi", "Tarih / Saat", false, "dd.MM.yyyy HH:mm");

            if (grid.Columns.Contains("Tutar"))
            {
                grid.Columns["Tutar"].DefaultCellStyle.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            }

            KolonAgirlik("Musteri", 21);
            KolonAgirlik("MasaNo", 9);
            KolonAgirlik("Urun", 29);
            KolonAgirlik("BirimFiyat", 14);
            KolonAgirlik("Adet", 10);
            KolonAgirlik("Tutar", 15);
            KolonAgirlik("SiparisTarihi", 26);

            seciliSiparisId = null;
            Durum(string.Format(Turkce, "{0} sipariş satırı listelendi.", tablo.Rows.Count));
        }

        private void KolonAgirlik(string ad, float agirlik)
        {
            if (grid.Columns.Contains(ad))
            {
                grid.Columns[ad].FillWeight = agirlik;
            }
        }

        protected override void AramaYap()
        {
            try
            {
                string arama = txtArama.Text.Trim();
                DataTable tablo = Veritabani.TabloGetir("sp_SiparisAra", Veritabani.Param("@Arama", arama));
                TabloyuBagla(tablo);

                if (arama.Length > 0)
                {
                    IslemGunlugu.Yaz("Sipariş Arama", "Arama metni: \"" + arama + "\" • " + tablo.Rows.Count + " sonuç", true);
                }

                Durum(string.Format(Turkce, "Arama sonucunda {0} sipariş bulundu.", tablo.Rows.Count));
            }
            catch (Exception ex)
            {
                HataGoster("Sipariş Arama", ex);
            }
        }

        private void TutarGuncelle()
        {
            if (lblTutar == null)
            {
                return;
            }

            decimal tutar = 0m;
            int adet;

            if (!yukleniyor && SeciliId(cbUrun).HasValue && int.TryParse(txtAdet.Text.Trim(), out adet) && adet > 0)
            {
                DataRowView secili = cbUrun.SelectedItem as DataRowView;
                if (secili != null && !secili.Row.IsNull("Fiyat"))
                {
                    decimal fiyat = Convert.ToDecimal(secili["Fiyat"]);
                    tutar = adet * fiyat;
                }
            }

            lblTutar.Text = tutar.ToString("N2", Turkce) + " ₺";
        }

        private bool GirdileriDogrula(string islem, out int rezervasyonId, out int urunId, out int adet)
        {
            rezervasyonId = 0;
            urunId = 0;
            adet = 0;

            int? secilenRezervasyon = SeciliId(cbRezervasyon);
            if (!secilenRezervasyon.HasValue)
            {
                Uyari(islem, "Lütfen listeden bir rezervasyon seçin.");
                cbRezervasyon.Focus();
                return false;
            }

            int? secilenUrun = SeciliId(cbUrun);
            if (!secilenUrun.HasValue)
            {
                Uyari(islem, "Lütfen listeden bir ürün seçin.");
                cbUrun.Focus();
                return false;
            }

            if (!int.TryParse(txtAdet.Text.Trim(), out adet) || adet <= 0)
            {
                Uyari(islem, "Adet sıfırdan büyük bir tam sayı olmalıdır.");
                txtAdet.Focus();
                return false;
            }

            rezervasyonId = secilenRezervasyon.Value;
            urunId = secilenUrun.Value;
            return true;
        }

        protected override void Kaydet()
        {
            int rezervasyonId;
            int urunId;
            int adet;

            if (!GirdileriDogrula("Sipariş Ekleme", out rezervasyonId, out urunId, out adet))
            {
                return;
            }

            try
            {
                DateTime tarih = TarihSaatBirlestir(dtpTarih, dtpSaat);
                object yeniId = Veritabani.TekDegerGetir(
                    "sp_SiparisEkle",
                    Veritabani.Param("@RezervasyonID", rezervasyonId),
                    Veritabani.Param("@UrunID", urunId),
                    Veritabani.Param("@Adet", adet),
                    Veritabani.Param("@SiparisTarihi", SqlDbType.DateTime, tarih));

                Temizle();
                VerileriYenile();
                BasariGoster("Sipariş Ekleme", "Sipariş başarıyla eklendi (Sipariş No: " + yeniId + ").");
            }
            catch (Exception ex)
            {
                HataGoster("Sipariş Ekleme", ex);
            }
        }

        protected override void Guncelle()
        {
            if (!seciliSiparisId.HasValue)
            {
                SecimUyarisi();
                return;
            }

            int rezervasyonId;
            int urunId;
            int adet;

            if (!GirdileriDogrula("Sipariş Güncelleme", out rezervasyonId, out urunId, out adet))
            {
                return;
            }

            try
            {
                DateTime tarih = TarihSaatBirlestir(dtpTarih, dtpSaat);
                Veritabani.TekDegerGetir(
                    "sp_SiparisGuncelle",
                    Veritabani.Param("@SiparisID", seciliSiparisId.Value),
                    Veritabani.Param("@RezervasyonID", rezervasyonId),
                    Veritabani.Param("@UrunID", urunId),
                    Veritabani.Param("@Adet", adet),
                    Veritabani.Param("@SiparisTarihi", SqlDbType.DateTime, tarih));

                Temizle();
                VerileriYenile();
                BasariGoster("Sipariş Güncelleme", "Sipariş bilgileri başarıyla güncellendi.");
            }
            catch (Exception ex)
            {
                HataGoster("Sipariş Güncelleme", ex);
            }
        }

        protected override void Sil()
        {
            if (!seciliSiparisId.HasValue)
            {
                SecimUyarisi();
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Sipariş No " + seciliSiparisId.Value + " silinsin mi?",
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
                Veritabani.TekDegerGetir("sp_SiparisSil", Veritabani.Param("@SiparisID", seciliSiparisId.Value));
                Temizle();
                VerileriYenile();
                BasariGoster("Sipariş Silme", "Sipariş başarıyla silindi.");
            }
            catch (Exception ex)
            {
                HataGoster("Sipariş Silme", ex);
            }
        }

        protected override void Temizle()
        {
            seciliSiparisId = null;
            yukleniyor = true;
            ComboSifirla(cbRezervasyon);
            ComboSifirla(cbUrun);
            yukleniyor = false;
            txtAdet.Clear();
            dtpTarih.Value = DateTime.Now;
            dtpSaat.Value = DateTime.Now;
            grid.ClearSelection();
            TutarGuncelle();
            Durum("Form temizlendi.");
        }

        protected override void SeciliSatirDegisti(DataGridViewRow satir)
        {
            try
            {
                seciliSiparisId = Convert.ToInt32(Hucre(satir, "SiparisID"));

                object rezervasyonDegeri = satir.Cells["RezervasyonID"].Value;
                if (rezervasyonDegeri != null && rezervasyonDegeri != DBNull.Value)
                {
                    cbRezervasyon.SelectedValue = Convert.ToInt32(rezervasyonDegeri);
                }

                object urunDegeri = satir.Cells["UrunID"].Value;
                if (urunDegeri != null && urunDegeri != DBNull.Value)
                {
                    cbUrun.SelectedValue = Convert.ToInt32(urunDegeri);
                }

                txtAdet.Text = Hucre(satir, "Adet");

                object tarihDegeri = satir.Cells["SiparisTarihi"].Value;
                if (tarihDegeri != null && tarihDegeri != DBNull.Value)
                {
                    DateTime tarih = Convert.ToDateTime(tarihDegeri);
                    dtpTarih.Value = tarih;
                    dtpSaat.Value = tarih;
                }

                TutarGuncelle();
                Durum("Sipariş No " + seciliSiparisId.Value + " seçildi. Bilgileri düzenleyip Güncelle'ye basabilirsiniz.");
            }
            catch (Exception ex)
            {
                HataGoster("Satır Seçimi", ex);
            }
        }
    }
}
