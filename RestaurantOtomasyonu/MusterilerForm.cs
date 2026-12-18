using System;
using System.Data;
using System.Windows.Forms;

namespace RestaurantOtomasyonu
{
    /// <summary>
    /// Müşteriler sayfası: müşteri ekleme, güncelleme, silme, listeleme ve arama.
    /// </summary>
    public partial class MusterilerForm : YonetimFormBase
    {
        private TextBox txtAdSoyad;
        private TextBox txtTelefon;
        private int? seciliMusteriId;

        public MusterilerForm()
            : base(
                "Müşteriler",
                "Müşteri kayıtlarını ekleyin, güncelleyin veya silin. Rezervasyonu olan müşteriler silinemez.")
        {
            AutoScaleMode = AutoScaleMode.Font;

            EtiketEkle(pnlSolKart, "AD SOYAD", 54);
            txtAdSoyad = TextBoxEkle(pnlSolKart, 76);

            EtiketEkle(pnlSolKart, "TELEFON", 118);
            txtTelefon = TextBoxEkle(pnlSolKart, 140);

            ButonlariYerlestir(188);

            Label not = IpucuEkle(
                pnlSolKart,
                "Telefon numarası 10-15 karakter arasında olmalıdır.\r\n" +
                "Örnek: 05321234567\r\n\r\n" +
                "Rezervasyonu bulunan müşterilerin silinmesi veritabanı tarafından engellenir.",
                290);
            not.Height = 82;
        }

        public override void VerileriYenile()
        {
            try
            {
                DataTable tablo = Veritabani.TabloGetir("sp_MusteriListele");
                TabloyuBagla(tablo);
                Durum(string.Format(Turkce, "{0} müşteri listelendi.", tablo.Rows.Count));
                IslemGunlugu.Yaz("Müşteri Listeleme", tablo.Rows.Count + " kayıt listelendi.", true);
            }
            catch (Exception ex)
            {
                HataGoster("Müşteri Listeleme", ex);
            }
        }

        private void TabloyuBagla(DataTable tablo)
        {
            grid.DataSource = tablo;
            grid.ClearSelection();

            Tema.Kolon(grid, "MusteriID", "No", true);
            Tema.Kolon(grid, "AdSoyad", "Ad Soyad");
            Tema.Kolon(grid, "Telefon", "Telefon");

            seciliMusteriId = null;
        }

        protected override void AramaYap()
        {
            try
            {
                string arama = txtArama.Text.Trim();
                DataTable tablo = Veritabani.TabloGetir("sp_MusteriAra", Veritabani.Param("@Arama", arama));
                TabloyuBagla(tablo);

                if (arama.Length > 0)
                {
                    IslemGunlugu.Yaz("Müşteri Arama", "Arama metni: \"" + arama + "\" • " + tablo.Rows.Count + " sonuç", true);
                }

                Durum(string.Format(Turkce, "Arama sonucunda {0} müşteri bulundu.", tablo.Rows.Count));
            }
            catch (Exception ex)
            {
                HataGoster("Müşteri Arama", ex);
            }
        }

        protected override void Kaydet()
        {
            string adSoyad = txtAdSoyad.Text.Trim();
            string telefon = txtTelefon.Text.Trim();

            if (adSoyad.Length == 0)
            {
                Uyari("Müşteri Ekleme", "Lütfen müşterinin adını ve soyadını girin.");
                txtAdSoyad.Focus();
                return;
            }

            if (telefon.Length < 10 || telefon.Length > 15)
            {
                Uyari("Müşteri Ekleme", "Telefon numarası 10 ile 15 karakter arasında olmalıdır.");
                txtTelefon.Focus();
                return;
            }

            try
            {
                object yeniId = Veritabani.TekDegerGetir(
                    "sp_MusteriEkle",
                    Veritabani.Param("@AdSoyad", adSoyad),
                    Veritabani.Param("@Telefon", telefon));

                Temizle();
                VerileriYenile();
                BasariGoster("Müşteri Ekleme", "Müşteri başarıyla eklendi: " + adSoyad + " (Kayıt ID: " + yeniId + ").");
            }
            catch (Exception ex)
            {
                HataGoster("Müşteri Ekleme", ex);
            }
        }

        protected override void Guncelle()
        {
            if (!seciliMusteriId.HasValue)
            {
                SecimUyarisi();
                return;
            }

            string adSoyad = txtAdSoyad.Text.Trim();
            string telefon = txtTelefon.Text.Trim();

            if (adSoyad.Length == 0)
            {
                Uyari("Müşteri Güncelleme", "Lütfen müşterinin adını ve soyadını girin.");
                txtAdSoyad.Focus();
                return;
            }

            if (telefon.Length < 10 || telefon.Length > 15)
            {
                Uyari("Müşteri Güncelleme", "Telefon numarası 10 ile 15 karakter arasında olmalıdır.");
                txtTelefon.Focus();
                return;
            }

            try
            {
                Veritabani.TekDegerGetir(
                    "sp_MusteriGuncelle",
                    Veritabani.Param("@MusteriID", seciliMusteriId.Value),
                    Veritabani.Param("@AdSoyad", adSoyad),
                    Veritabani.Param("@Telefon", telefon));

                Temizle();
                VerileriYenile();
                BasariGoster("Müşteri Güncelleme", "Müşteri bilgileri başarıyla güncellendi.");
            }
            catch (Exception ex)
            {
                HataGoster("Müşteri Güncelleme", ex);
            }
        }

        protected override void Sil()
        {
            if (!seciliMusteriId.HasValue)
            {
                SecimUyarisi();
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "\"" + txtAdSoyad.Text.Trim() + "\" adlı müşteri silinsin mi?\r\n\r\nRezervasyonu olan müşteriler silinemez.",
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
                Veritabani.TekDegerGetir("sp_MusteriSil", Veritabani.Param("@MusteriID", seciliMusteriId.Value));
                Temizle();
                VerileriYenile();
                BasariGoster("Müşteri Silme", "Müşteri başarıyla silindi.");
            }
            catch (Exception ex)
            {
                HataGoster("Müşteri Silme", ex);
            }
        }

        protected override void Temizle()
        {
            seciliMusteriId = null;
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            grid.ClearSelection();
            Durum("Form temizlendi.");
        }

        protected override void SeciliSatirDegisti(DataGridViewRow satir)
        {
            try
            {
                seciliMusteriId = Convert.ToInt32(Hucre(satir, "MusteriID"));
                txtAdSoyad.Text = Hucre(satir, "AdSoyad");
                txtTelefon.Text = Hucre(satir, "Telefon");
                Durum("\"" + txtAdSoyad.Text + "\" seçildi. Bilgileri düzenleyip Güncelle'ye basabilirsiniz.");
            }
            catch (Exception ex)
            {
                HataGoster("Satır Seçimi", ex);
            }
        }
    }
}
