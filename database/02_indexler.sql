/* ============================================================
   Restoran Rezervasyon ve Sipariş Otomasyonu
   02 - INDEX'LER (arama ve birleştirme performansı için)
   ============================================================
   Primary Key'lerin dışında her tabloda en az bir nonclustered index vardır.
   ============================================================ */

USE [RESTAURANTOTOMASYONU];
GO

/* MASALAR: kategori araması hızlı (MasaNo için UQ_Masalar_MasaNo unique index'i zaten vardır) */
CREATE NONCLUSTERED INDEX IX_Masalar_Kategori
    ON dbo.Masalar (Kategori ASC);
GO

/* MÜŞTERİLER: telefon ve isim aramaları hızlı */
CREATE NONCLUSTERED INDEX IX_Musteriler_Telefon
    ON dbo.Musteriler (Telefon ASC);
CREATE NONCLUSTERED INDEX IX_Musteriler_AdSoyad
    ON dbo.Musteriler (AdSoyad ASC);
GO

/* ÜRÜNLER: ürün adı ve kategori aramaları hızlı */
CREATE NONCLUSTERED INDEX IX_Urunler_UrunAdi
    ON dbo.Urunler (UrunAdi ASC);
CREATE NONCLUSTERED INDEX IX_Urunler_Kategori
    ON dbo.Urunler (Kategori ASC);
GO

/* REZERVASYONLAR: yabancı anahtar birleştirmeleri ve tarih sıralaması hızlı */
CREATE NONCLUSTERED INDEX IX_Rezervasyonlar_MusteriID
    ON dbo.Rezervasyonlar (MusteriID ASC);
CREATE NONCLUSTERED INDEX IX_Rezervasyonlar_MasaID
    ON dbo.Rezervasyonlar (MasaID ASC);
CREATE NONCLUSTERED INDEX IX_Rezervasyonlar_Tarih
    ON dbo.Rezervasyonlar (RezervasyonTarihi DESC);
GO

/* SİPARİŞLER: yabancı anahtar birleştirmeleri ve tarih sıralaması hızlı */
CREATE NONCLUSTERED INDEX IX_Siparisler_RezervasyonID
    ON dbo.Siparisler (RezervasyonID ASC);
CREATE NONCLUSTERED INDEX IX_Siparisler_UrunID
    ON dbo.Siparisler (UrunID ASC);
CREATE NONCLUSTERED INDEX IX_Siparisler_Tarih
    ON dbo.Siparisler (SiparisTarihi DESC);
GO
