using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace RestaurantOtomasyonu
{
    /// <summary>
    /// Rezervasyonlar sayfası: müşteri ve masa seçilerek rezervasyon oluşturulur.
    /// Rezervasyon eklenince ilgili masa trigger ile otomatik "Rezerve" durumuna geçer.
    /// </summary>
    public partial class RezervasyonlarForm : YonetimFormBase
    {
        private ComboBox cbMusteri;
        private ComboBox cbMasa;
        private TextBox txtKisiSayisi;
        private DateTimePicker dtpTarih;
        private DateTimePicker dtpSaat;
        private int? seciliRezervasyonId;

        public RezervasyonlarForm()
            : base(
                "Rezervasyonlar",
                "Müşteri ve masa seçerek rezervasyon oluşturun. Masa durumu otomatik olarak güncellenir.")
        {
            AutoScaleMode = AutoScaleMode.Font;

            EtiketEkle(pnlSolKart, "MÜŞTERİ", 54);
            cbMusteri = ComboEkle(pnlSolKart, 76);

            EtiketEkle(pnlSolKart, "MASA", 118);
            cbMasa = ComboEkle(pnlSolKart, 140);

            EtiketEkle(pnlSolKart, "KİŞİ SAYISI", 182);
            txtKisiSayisi = TextBoxEkle(pnlSolKart, 204);

            EtiketEkle(pnlSolKart, "REZERVASYON TARİHİ VE SAATİ", 246);
            TarihSaatKutusuEkle(pnlSolKart, 268, out dtpTarih, out dtpSaat);

            ButonlariYerlestir(316);

            Label not = IpucuEkle(
                pnlSolKart,
                "Kişi sayısı seçilen masanın kapasitesini aşamaz.\r\n" +
                "Rezervasyon eklenince masa otomatik olarak \"Rezerve\", silinince (başka rezervasyon yoksa) \"Boş\" olur.\r\n" +
                "Siparişi bulunan rezervasyonlar silinemez.",
                418);
            not.Height = 86;
        }

        public override void VerileriYenile()
        {
            try
            {
                ComboDoldur(cbMusteri, Veritabani.TabloGetir("sp_MusteriSecimListesi"), "MusteriID", "MusteriBilgi");
                ComboDoldur(cbMasa, Veritabani.TabloGetir("sp_MasaSecimListesi"), "MasaID", "MasaBilgi");
                DataTable tablo = Veritabani.TabloGetir("sp_RezervasyonListele");
                TabloyuBagla(tablo);
                IslemGunlugu.Yaz("Rezervasyon Listeleme", tablo.Rows.Count + " kayıt listelendi.", true);
            }
            catch (Exception ex)
            {
                HataGoster("Rezervasyon Listeleme", ex);
            }
        }

        private void TabloyuBagla(DataTable tablo)
        {
            grid.DataSource = tablo;
            grid.ClearSelection();

            Tema.Kolon(grid, "RezervasyonID", "No", true);
            Tema.Kolon(grid, "MusteriID", "Müşteri ID", true);
            Tema.Kolon(grid, "Musteri", "Müşteri");
            Tema.Kolon(grid, "MasaID", "Masa ID", true);
            Tema.Kolon(grid, "MasaNo", "Masa", false, null, DataGridViewContentAlignment.MiddleCenter);
            Tema.Kolon(grid, "MasaKategori", "Bölüm");
            Tema.Kolon(grid, "KisiSayisi", "Kişi", false, null, DataGridViewContentAlignment.MiddleCenter);
            Tema.Kolon(grid, "RezervasyonTarihi", "Tarih / Saat", false, "dd.MM.yyyy HH:mm");

            seciliRezervasyonId = null;
            Durum(string.Format(Turkce, "{0} rezervasyon listelendi.", tablo.Rows.Count));
        }

        protected override void AramaYap()
        {
            try
            {
                string arama = txtArama.Text.Trim();
                DataTable tablo = Veritabani.TabloGetir("sp_RezervasyonAra", Veritabani.Param("@Arama", arama));
                TabloyuBagla(tablo);

                if (arama.Length > 0)
                {
                    IslemGunlugu.Yaz("Rezervasyon Arama", "Arama metni: \"" + arama + "\" • " + tablo.Rows.Count + " sonuç", true);
                }

                Durum(string.Format(Turkce, "Arama sonucunda {0} rezervasyon bulundu.", tablo.Rows.Count));
            }
            catch (Exception ex)
            {
                HataGoster("Rezervasyon Arama", ex);
            }
        }

        private bool GirdileriDogrula(string islem, out int musteriId, out int masaId, out int kisiSayisi)
        {
            musteriId = 0;
            masaId = 0;
            kisiSayisi = 0;

            int? secilenMusteri = SeciliId(cbMusteri);
            if (!secilenMusteri.HasValue)
            {
                Uyari(islem, "Lütfen listeden bir müşteri seçin.");
                cbMusteri.Focus();
                return false;
            }

            int? secilenMasa = SeciliId(cbMasa);
            if (!secilenMasa.HasValue)
            {
                Uyari(islem, "Lütfen listeden bir masa seçin.");
                cbMasa.Focus();
                return false;
            }

            if (!int.TryParse(txtKisiSayisi.Text.Trim(), out kisiSayisi) || kisiSayisi <= 0)
            {
                Uyari(islem, "Kişi sayısı sıfırdan büyük bir tam sayı olmalıdır.");
                txtKisiSayisi.Focus();
                return false;
            }

            musteriId = secilenMusteri.Value;
            masaId = secilenMasa.Value;
            return true;
        }

        protected override void Kaydet()
        {
            int musteriId;
            int masaId;
            int kisiSayisi;

            if (!GirdileriDogrula("Rezervasyon Ekleme", out musteriId, out masaId, out kisiSayisi))
            {
                return;
            }

            try
            {
                DateTime tarih = TarihSaatBirlestir(dtpTarih, dtpSaat);
                object yeniId = Veritabani.TekDegerGetir(
                    "sp_RezervasyonEkle",
                    Veritabani.Param("@MusteriID", musteriId),
                    Veritabani.Param("@MasaID", masaId),
                    Veritabani.Param("@KisiSayisi", kisiSayisi),
                    Veritabani.Param("@RezervasyonTarihi", SqlDbType.DateTime, tarih));

                Temizle();
                VerileriYenile();
                BasariGoster(
                    "Rezervasyon Ekleme",
                    "Rezervasyon başarıyla oluşturuldu (Rezervasyon No: " + yeniId + "). Masa durumu \"Rezerve\" olarak güncellendi.");
            }
            catch (Exception ex)
            {
                HataGoster("Rezervasyon Ekleme", ex);
            }
        }

        protected override void Guncelle()
        {
            if (!seciliRezervasyonId.HasValue)
            {
                SecimUyarisi();
                return;
            }

            int musteriId;
            int masaId;
            int kisiSayisi;

            if (!GirdileriDogrula("Rezervasyon Güncelleme", out musteriId, out masaId, out kisiSayisi))
            {
                return;
            }

            try
            {
                DateTime tarih = TarihSaatBirlestir(dtpTarih, dtpSaat);
                Veritabani.TekDegerGetir(
                    "sp_RezervasyonGuncelle",
                    Veritabani.Param("@RezervasyonID", seciliRezervasyonId.Value),
                    Veritabani.Param("@MusteriID", musteriId),
                    Veritabani.Param("@MasaID", masaId),
                    Veritabani.Param("@KisiSayisi", kisiSayisi),
                    Veritabani.Param("@RezervasyonTarihi", SqlDbType.DateTime, tarih));

                Temizle();
                VerileriYenile();
                BasariGoster("Rezervasyon Güncelleme", "Rezervasyon bilgileri güncellendi. Masa durumları otomatik yenilendi.");
            }
            catch (Exception ex)
            {
                HataGoster("Rezervasyon Güncelleme", ex);
            }
        }

        protected override void Sil()
        {
            if (!seciliRezervasyonId.HasValue)
            {
                SecimUyarisi();
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Rezervasyon No " + seciliRezervasyonId.Value + " silinsin mi?\r\n\r\n" +
                "Siparişi olan rezervasyonlar silinemez. Silme sonrası masa, başka rezervasyonu yoksa \"Boş\" durumuna döner.",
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
                Veritabani.TekDegerGetir("sp_RezervasyonSil", Veritabani.Param("@RezervasyonID", seciliRezervasyonId.Value));
                Temizle();
                VerileriYenile();
                BasariGoster("Rezervasyon Silme", "Rezervasyon başarıyla silindi.");
            }
            catch (Exception ex)
            {
                HataGoster("Rezervasyon Silme", ex);
            }
        }

        protected override void Temizle()
        {
            seciliRezervasyonId = null;
            ComboSifirla(cbMusteri);
            ComboSifirla(cbMasa);
            txtKisiSayisi.Clear();
            dtpTarih.Value = DateTime.Now;
            dtpSaat.Value = DateTime.Now;
            grid.ClearSelection();
            Durum("Form temizlendi.");
        }

        protected override void SeciliSatirDegisti(DataGridViewRow satir)
        {
            try
            {
                seciliRezervasyonId = Convert.ToInt32(Hucre(satir, "RezervasyonID"));

                object musteriDegeri = satir.Cells["MusteriID"].Value;
                if (musteriDegeri != null && musteriDegeri != DBNull.Value)
                {
                    cbMusteri.SelectedValue = Convert.ToInt32(musteriDegeri);
                }

                object masaDegeri = satir.Cells["MasaID"].Value;
                if (masaDegeri != null && masaDegeri != DBNull.Value)
                {
                    cbMasa.SelectedValue = Convert.ToInt32(masaDegeri);
                }

                txtKisiSayisi.Text = Hucre(satir, "KisiSayisi");

                object tarihDegeri = satir.Cells["RezervasyonTarihi"].Value;
                if (tarihDegeri != null && tarihDegeri != DBNull.Value)
                {
                    DateTime tarih = Convert.ToDateTime(tarihDegeri);
                    dtpTarih.Value = tarih;
                    dtpSaat.Value = tarih;
                }

                Durum("Rezervasyon No " + seciliRezervasyonId.Value + " seçildi. Bilgileri düzenleyip Güncelle'ye basabilirsiniz.");
            }
            catch (Exception ex)
            {
                HataGoster("Satır Seçimi", ex);
            }
        }
    }
}
