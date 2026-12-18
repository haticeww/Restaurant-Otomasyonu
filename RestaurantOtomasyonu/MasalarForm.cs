using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace RestaurantOtomasyonu
{
    /// <summary>
    /// Masalar sayfası: masa ekleme, güncelleme, silme, listeleme ve arama.
    /// Masa durumu (Boş / Rezerve) rezervasyon trigger'ı ile otomatik yönetilir.
    /// </summary>
    public partial class MasalarForm : YonetimFormBase
    {
        private TextBox txtMasaNo;
        private TextBox txtKategori;
        private TextBox txtKapasite;
        private int? seciliMasaId;

        public MasalarForm()
            : base(
                "Masalar",
                "Masa ekleyin, güncelleyin veya silin. Masa durumu rezervasyonlara göre otomatik güncellenir.")
        {
            AutoScaleMode = AutoScaleMode.Font;

            EtiketEkle(pnlSolKart, "MASA NO", 54);
            txtMasaNo = TextBoxEkle(pnlSolKart, 76);

            EtiketEkle(pnlSolKart, "KATEGORİ / BÖLÜM", 118);
            txtKategori = TextBoxEkle(pnlSolKart, 140);

            EtiketEkle(pnlSolKart, "KAPASİTE (KİŞİ)", 182);
            txtKapasite = TextBoxEkle(pnlSolKart, 204);

            ButonlariYerlestir(252);

            Label not = IpucuEkle(
                pnlSolKart,
                "Kategori örnekleri: İç Salon, Pencere Kenarı, Teras, Bahçe, VIP Salon.\r\n" +
                "Masa durumu (Boş / Rezerve) rezervasyonlara göre trigger tarafından otomatik güncellenir.",
                354);
            not.Height = 64;

            grid.CellFormatting += Grid_CellFormatting;
        }

        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !grid.Columns.Contains("Durum") || grid.Columns[e.ColumnIndex].Name != "Durum")
            {
                return;
            }

            string durum = Convert.ToString(e.Value);
            e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            if (durum == "Rezerve")
            {
                e.CellStyle.ForeColor = Tema.VurguKoyu;
            }
            else
            {
                e.CellStyle.ForeColor = Tema.Basari;
            }
        }

        public override void VerileriYenile()
        {
            try
            {
                DataTable tablo = Veritabani.TabloGetir("sp_MasaListele");
                grid.DataSource = tablo;
                grid.ClearSelection();

                Tema.Kolon(grid, "MasaID", "No", true);
                Tema.Kolon(grid, "MasaNo", "Masa No", false, null, DataGridViewContentAlignment.MiddleCenter);
                Tema.Kolon(grid, "Kategori", "Kategori / Bölüm");
                Tema.Kolon(grid, "Kapasite", "Kapasite", false, null, DataGridViewContentAlignment.MiddleCenter);
                Tema.Kolon(grid, "Durum", "Durum", false, null, DataGridViewContentAlignment.MiddleCenter);

                seciliMasaId = null;
                Durum(string.Format(Turkce, "{0} masa listelendi.", tablo.Rows.Count));
                IslemGunlugu.Yaz("Masa Listeleme", tablo.Rows.Count + " kayıt listelendi.", true);
            }
            catch (Exception ex)
            {
                HataGoster("Masa Listeleme", ex);
            }
        }

        protected override void AramaYap()
        {
            try
            {
                string arama = txtArama.Text.Trim();
                DataTable tablo = Veritabani.TabloGetir("sp_MasaAra", Veritabani.Param("@Arama", arama));
                grid.DataSource = tablo;
                grid.ClearSelection();

                Tema.Kolon(grid, "MasaID", "No", true);
                Tema.Kolon(grid, "MasaNo", "Masa No", false, null, DataGridViewContentAlignment.MiddleCenter);
                Tema.Kolon(grid, "Kategori", "Kategori / Bölüm");
                Tema.Kolon(grid, "Kapasite", "Kapasite", false, null, DataGridViewContentAlignment.MiddleCenter);
                Tema.Kolon(grid, "Durum", "Durum", false, null, DataGridViewContentAlignment.MiddleCenter);

                seciliMasaId = null;

                if (arama.Length > 0)
                {
                    IslemGunlugu.Yaz("Masa Arama", "Arama metni: \"" + arama + "\" • " + tablo.Rows.Count + " sonuç", true);
                }

                Durum(string.Format(Turkce, "Arama sonucunda {0} masa bulundu.", tablo.Rows.Count));
            }
            catch (Exception ex)
            {
                HataGoster("Masa Arama", ex);
            }
        }

        protected override void Kaydet()
        {
            int masaNo;
            int kapasite;

            if (!int.TryParse(txtMasaNo.Text.Trim(), out masaNo) || masaNo <= 0)
            {
                Uyari("Masa Ekleme", "Masa numarası sıfırdan büyük bir tam sayı olmalıdır.");
                txtMasaNo.Focus();
                return;
            }

            if (BosMu(txtKategori.Text))
            {
                Uyari("Masa Ekleme", "Lütfen masa kategorisini / bölümünü yazın.");
                txtKategori.Focus();
                return;
            }

            if (!int.TryParse(txtKapasite.Text.Trim(), out kapasite) || kapasite <= 0)
            {
                Uyari("Masa Ekleme", "Kapasite sıfırdan büyük bir tam sayı olmalıdır.");
                txtKapasite.Focus();
                return;
            }

            try
            {
                object yeniId = Veritabani.TekDegerGetir(
                    "sp_MasaEkle",
                    Veritabani.Param("@MasaNo", masaNo),
                    Veritabani.Param("@Kategori", txtKategori.Text.Trim()),
                    Veritabani.Param("@Kapasite", kapasite));

                Temizle();
                VerileriYenile();
                BasariGoster("Masa Ekleme", "Masa başarıyla eklendi (Masa No: " + masaNo + ", Kayıt ID: " + yeniId + ").");
            }
            catch (Exception ex)
            {
                HataGoster("Masa Ekleme", ex);
            }
        }

        protected override void Guncelle()
        {
            if (!seciliMasaId.HasValue)
            {
                SecimUyarisi();
                return;
            }

            int masaNo;
            int kapasite;

            if (!int.TryParse(txtMasaNo.Text.Trim(), out masaNo) || masaNo <= 0)
            {
                Uyari("Masa Güncelleme", "Masa numarası sıfırdan büyük bir tam sayı olmalıdır.");
                txtMasaNo.Focus();
                return;
            }

            if (BosMu(txtKategori.Text))
            {
                Uyari("Masa Güncelleme", "Lütfen masa kategorisini / bölümünü yazın.");
                txtKategori.Focus();
                return;
            }

            if (!int.TryParse(txtKapasite.Text.Trim(), out kapasite) || kapasite <= 0)
            {
                Uyari("Masa Güncelleme", "Kapasite sıfırdan büyük bir tam sayı olmalıdır.");
                txtKapasite.Focus();
                return;
            }

            try
            {
                Veritabani.TekDegerGetir(
                    "sp_MasaGuncelle",
                    Veritabani.Param("@MasaID", seciliMasaId.Value),
                    Veritabani.Param("@MasaNo", masaNo),
                    Veritabani.Param("@Kategori", txtKategori.Text.Trim()),
                    Veritabani.Param("@Kapasite", kapasite));

                Temizle();
                VerileriYenile();
                BasariGoster("Masa Güncelleme", "Masa bilgileri başarıyla güncellendi.");
            }
            catch (Exception ex)
            {
                HataGoster("Masa Güncelleme", ex);
            }
        }

        protected override void Sil()
        {
            if (!seciliMasaId.HasValue)
            {
                SecimUyarisi();
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Masa No " + txtMasaNo.Text.Trim() + " silinsin mi?\r\n\r\nRezervasyonu olan masalar silinemez.",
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
                Veritabani.TekDegerGetir("sp_MasaSil", Veritabani.Param("@MasaID", seciliMasaId.Value));
                Temizle();
                VerileriYenile();
                BasariGoster("Masa Silme", "Masa başarıyla silindi.");
            }
            catch (Exception ex)
            {
                HataGoster("Masa Silme", ex);
            }
        }

        protected override void Temizle()
        {
            seciliMasaId = null;
            txtMasaNo.Clear();
            txtKategori.Clear();
            txtKapasite.Clear();
            grid.ClearSelection();
            Durum("Form temizlendi.");
        }

        protected override void SeciliSatirDegisti(DataGridViewRow satir)
        {
            try
            {
                seciliMasaId = Convert.ToInt32(Hucre(satir, "MasaID"));
                txtMasaNo.Text = Hucre(satir, "MasaNo");
                txtKategori.Text = Hucre(satir, "Kategori");
                txtKapasite.Text = Hucre(satir, "Kapasite");
                Durum("Masa No " + txtMasaNo.Text + " seçildi. Bilgileri düzenleyip Güncelle'ye basabilirsiniz.");
            }
            catch (Exception ex)
            {
                HataGoster("Satır Seçimi", ex);
            }
        }
    }
}
