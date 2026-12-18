/* ============================================================
   Restoran Rezervasyon ve Sipariş Otomasyonu
   03 - VIEW'LAR (GÖRÜNÜMLER)
   ============================================================
   Tüm SELECT (listeleme, arama, rapor, dashboard) sorguları
   bu view'lar üzerinden çalışır. Saklı prosedürler (04) yalnızca
   view'lardan SELECT yapar; INSERT/UPDATE/DELETE işlemleri tablolara gider.

   1) Temel listeleme / birleştirme view'ları (5)
   2) Rapor ve dashboard view'ları (7)
   Toplam 12 view.
   ============================================================ */

USE [RESTAURANTOTOMASYONU];
GO

/* ============================================================
   1) TEMEL LİSTELEME / BİRLEŞTİRME VIEW'LARI
   ============================================================ */

/* Masalar: tüm masa kayıtları */
CREATE OR ALTER VIEW dbo.vw_Masalar
AS
SELECT
    MasaID,
    MasaNo,
    Kategori,
    Kapasite,
    Durum
FROM dbo.Masalar;
GO

/* Müşteriler: tüm müşteri kayıtları */
CREATE OR ALTER VIEW dbo.vw_Musteriler
AS
SELECT
    MusteriID,
    AdSoyad,
    Telefon
FROM dbo.Musteriler;
GO

/* Ürünler: menüdeki tüm ürünler */
CREATE OR ALTER VIEW dbo.vw_Urunler
AS
SELECT
    UrunID,
    UrunAdi,
    Kategori,
    Fiyat
FROM dbo.Urunler;
GO

/* Rezervasyonlar: müşteri adı ve masa bilgisiyle birleşik liste */
CREATE OR ALTER VIEW dbo.vw_Rezervasyonlar
AS
SELECT
    r.RezervasyonID,
    r.MusteriID,
    m.AdSoyad AS Musteri,
    r.MasaID,
    ma.MasaNo,
    ma.Kategori AS MasaKategori,
    r.KisiSayisi,
    r.RezervasyonTarihi
FROM dbo.Rezervasyonlar r
INNER JOIN dbo.Musteriler m ON m.MusteriID = r.MusteriID
INNER JOIN dbo.Masalar ma ON ma.MasaID = r.MasaID;
GO

/* Siparişler: müşteri, masa, ürün, birim fiyat ve satır tutarıyla birleşik liste */
CREATE OR ALTER VIEW dbo.vw_Siparisler
AS
SELECT
    s.SiparisID,
    s.RezervasyonID,
    r.MusteriID,
    m.AdSoyad AS Musteri,
    r.MasaID,
    ma.MasaNo,
    s.UrunID,
    u.UrunAdi AS Urun,
    u.Kategori AS UrunKategori,
    u.Fiyat AS BirimFiyat,
    s.Adet,
    CAST(s.Adet * u.Fiyat AS DECIMAL(12,2)) AS Tutar,
    s.SiparisTarihi
FROM dbo.Siparisler s
INNER JOIN dbo.Rezervasyonlar r ON r.RezervasyonID = s.RezervasyonID
INNER JOIN dbo.Musteriler m ON m.MusteriID = r.MusteriID
INNER JOIN dbo.Masalar ma ON ma.MasaID = r.MasaID
INNER JOIN dbo.Urunler u ON u.UrunID = s.UrunID;
GO

/* ============================================================
   2) RAPOR VE DASHBOARD VIEW'LARI
   ============================================================ */

/* Müşteri harcama raporu: tüm müşteriler (siparişi olmayanlar 0 ile) */
CREATE OR ALTER VIEW dbo.vw_MusteriHarcamaRaporu
AS
SELECT
    m.MusteriID,
    m.AdSoyad AS Musteri,
    m.Telefon,
    COUNT(DISTINCT r.RezervasyonID) AS RezervasyonSayisi,
    ISNULL(SUM(s.Adet), 0) AS ToplamUrunAdedi,
    CAST(ISNULL(SUM(s.Adet * u.Fiyat), 0) AS DECIMAL(12,2)) AS ToplamHarcama
FROM dbo.Musteriler m
LEFT JOIN dbo.Rezervasyonlar r ON r.MusteriID = m.MusteriID
LEFT JOIN dbo.Siparisler s ON s.RezervasyonID = r.RezervasyonID
LEFT JOIN dbo.Urunler u ON u.UrunID = s.UrunID
GROUP BY m.MusteriID, m.AdSoyad, m.Telefon;
GO

/* En çok ürün satın alan müşteri (adede göre ilk 1) */
CREATE OR ALTER VIEW dbo.vw_EnCokUrunSatinAlanMusteri
AS
SELECT TOP (1)
    m.MusteriID,
    m.AdSoyad AS Musteri,
    m.Telefon,
    SUM(s.Adet) AS ToplamUrunAdedi,
    CAST(SUM(s.Adet * u.Fiyat) AS DECIMAL(12,2)) AS ToplamHarcama
FROM dbo.Siparisler s
INNER JOIN dbo.Rezervasyonlar r ON r.RezervasyonID = s.RezervasyonID
INNER JOIN dbo.Musteriler m ON m.MusteriID = r.MusteriID
INNER JOIN dbo.Urunler u ON u.UrunID = s.UrunID
GROUP BY m.MusteriID, m.AdSoyad, m.Telefon
ORDER BY SUM(s.Adet) DESC, SUM(s.Adet * u.Fiyat) DESC;
GO

/* En popüler masa: en çok rezervasyon alan masa (ilk 1) */
CREATE OR ALTER VIEW dbo.vw_EnPopulerMasa
AS
SELECT TOP (1)
    m.MasaID,
    m.MasaNo,
    m.Kategori,
    COUNT(r.RezervasyonID) AS RezervasyonSayisi,
    ISNULL(SUM(r.KisiSayisi), 0) AS ToplamKisiSayisi
FROM dbo.Masalar m
LEFT JOIN dbo.Rezervasyonlar r ON r.MasaID = m.MasaID
GROUP BY m.MasaID, m.MasaNo, m.Kategori
ORDER BY COUNT(r.RezervasyonID) DESC, ISNULL(SUM(r.KisiSayisi), 0) DESC, m.MasaNo ASC;
GO

/* En çok satan ürünler: satılan adede göre ilk 5 */
CREATE OR ALTER VIEW dbo.vw_EnCokSatanUrunler
AS
SELECT TOP (5)
    u.UrunID,
    u.UrunAdi AS Urun,
    u.Kategori,
    ISNULL(SUM(s.Adet), 0) AS SatilanAdet,
    CAST(ISNULL(SUM(s.Adet * u.Fiyat), 0) AS DECIMAL(12,2)) AS ToplamGelir
FROM dbo.Urunler u
LEFT JOIN dbo.Siparisler s ON s.UrunID = u.UrunID
GROUP BY u.UrunID, u.UrunAdi, u.Kategori
ORDER BY ISNULL(SUM(s.Adet), 0) DESC, CAST(ISNULL(SUM(s.Adet * u.Fiyat), 0) AS DECIMAL(12,2)) DESC;
GO

/* En pahalı ürün (ilk 1) */
CREATE OR ALTER VIEW dbo.vw_EnPahaliUrun
AS
SELECT TOP (1)
    UrunID,
    UrunAdi AS Urun,
    Kategori,
    Fiyat
FROM dbo.Urunler
ORDER BY Fiyat DESC, UrunAdi ASC;
GO

/* Kategori gelir raporu: ürün kategorilerine göre sipariş, adet ve gelir */
CREATE OR ALTER VIEW dbo.vw_KategoriGelirRaporu
AS
SELECT
    u.Kategori,
    COUNT(DISTINCT s.SiparisID) AS SiparisSayisi,
    ISNULL(SUM(s.Adet), 0) AS SatilanAdet,
    CAST(ISNULL(SUM(s.Adet * u.Fiyat), 0) AS DECIMAL(12,2)) AS ToplamGelir
FROM dbo.Urunler u
LEFT JOIN dbo.Siparisler s ON s.UrunID = u.UrunID
GROUP BY u.Kategori;
GO

/* Dashboard özeti: tek satırda sayaçlar ve toplam ciro */
CREATE OR ALTER VIEW dbo.vw_DashboardOzet
AS
SELECT
    (SELECT COUNT(*) FROM dbo.Musteriler) AS MusteriSayisi,
    (SELECT COUNT(*) FROM dbo.Masalar) AS MasaSayisi,
    (SELECT COUNT(*) FROM dbo.Masalar WHERE Durum = N'Rezerve') AS DoluMasaSayisi,
    (SELECT COUNT(*) FROM dbo.Urunler) AS UrunSayisi,
    (SELECT COUNT(*) FROM dbo.Rezervasyonlar) AS RezervasyonSayisi,
    (SELECT COUNT(*) FROM dbo.Siparisler) AS SiparisSayisi,
    CAST(ISNULL((
        SELECT SUM(s.Adet * u.Fiyat)
        FROM dbo.Siparisler s
        INNER JOIN dbo.Urunler u ON u.UrunID = s.UrunID
    ), 0) AS DECIMAL(12,2)) AS ToplamCiro;
GO
