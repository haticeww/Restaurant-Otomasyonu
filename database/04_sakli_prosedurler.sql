/* ============================================================
   Restoran Rezervasyon ve Sipariş Otomasyonu
   04 - SAKLI PROSEDÜRLER (STORED PROCEDURES)
   ============================================================
   Tüm CRUD işlemleri, aramalar, combo kutusu listeleri,
   dashboard özeti ve özel rapor sorguları saklı prosedürlerdedir.
   Tüm SELECT sorguları 03_viewlar.sql içindeki dbo.vw_* view'ları
   üzerinden çalışır; INSERT/UPDATE/DELETE tablolara yazılır.
   Uygulama tarafında hiçbir zaman ham SQL cümlesi yazılmaz;
   yalnızca CommandType.StoredProcedure ile bu prosedürler çağrılır.
   ============================================================ */

USE [RESTAURANTOTOMASYONU];
GO

/* ============================================================
   MASALAR
   ============================================================ */

CREATE OR ALTER PROCEDURE dbo.sp_MasaListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MasaID, MasaNo, Kategori, Kapasite, Durum
    FROM dbo.vw_Masalar
    ORDER BY MasaNo ASC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MasaSecimListesi
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        MasaID,
        N'Masa ' + CAST(MasaNo AS NVARCHAR(10)) + N' • ' + Kategori +
        N' (' + CAST(Kapasite AS NVARCHAR(10)) + N' kişilik)' AS MasaBilgi,
        Kapasite
    FROM dbo.vw_Masalar
    ORDER BY MasaNo ASC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MasaAra
    @Arama NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET @Arama = LTRIM(RTRIM(ISNULL(@Arama, N'')));

    SELECT MasaID, MasaNo, Kategori, Kapasite, Durum
    FROM dbo.vw_Masalar
    WHERE CAST(MasaNo AS NVARCHAR(10)) LIKE @Arama + N'%'
       OR Kategori LIKE @Arama + N'%'
       OR Durum LIKE @Arama + N'%'
    ORDER BY MasaNo ASC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MasaEkle
    @MasaNo   INT,
    @Kategori NVARCHAR(50),
    @Kapasite INT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Kategori = LTRIM(RTRIM(ISNULL(@Kategori, N'')));

    IF @MasaNo IS NULL OR @MasaNo <= 0
    BEGIN
        THROW 50001, N'Masa numarası sıfırdan büyük bir sayı olmalıdır.', 1;
    END

    IF @Kategori = N''
    BEGIN
        THROW 50002, N'Masa kategorisi boş olamaz.', 1;
    END

    IF @Kapasite IS NULL OR @Kapasite <= 0
    BEGIN
        THROW 50003, N'Masa kapasitesi sıfırdan büyük olmalıdır.', 1;
    END

    IF EXISTS (SELECT 1 FROM dbo.vw_Masalar WHERE MasaNo = @MasaNo)
    BEGIN
        THROW 50004, N'Bu masa numarası zaten kayıtlıdır.', 1;
    END

    INSERT INTO dbo.Masalar (MasaNo, Kategori, Kapasite)
    VALUES (@MasaNo, @Kategori, @Kapasite);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MasaGuncelle
    @MasaID   INT,
    @MasaNo   INT,
    @Kategori NVARCHAR(50),
    @Kapasite INT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Kategori = LTRIM(RTRIM(ISNULL(@Kategori, N'')));

    IF NOT EXISTS (SELECT 1 FROM dbo.vw_Masalar WHERE MasaID = @MasaID)
    BEGIN
        THROW 50005, N'Güncellenecek masa bulunamadı.', 1;
    END

    IF @MasaNo IS NULL OR @MasaNo <= 0
    BEGIN
        THROW 50001, N'Masa numarası sıfırdan büyük bir sayı olmalıdır.', 1;
    END

    IF @Kategori = N''
    BEGIN
        THROW 50002, N'Masa kategorisi boş olamaz.', 1;
    END

    IF @Kapasite IS NULL OR @Kapasite <= 0
    BEGIN
        THROW 50003, N'Masa kapasitesi sıfırdan büyük olmalıdır.', 1;
    END

    IF EXISTS (SELECT 1 FROM dbo.vw_Masalar WHERE MasaNo = @MasaNo AND MasaID <> @MasaID)
    BEGIN
        THROW 50004, N'Bu masa numarası zaten kayıtlıdır.', 1;
    END

    UPDATE dbo.Masalar
    SET MasaNo = @MasaNo,
        Kategori = @Kategori,
        Kapasite = @Kapasite
    WHERE MasaID = @MasaID;

    SELECT @@ROWCOUNT AS EtkilenenSatir;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MasaSil
    @MasaID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.vw_Masalar WHERE MasaID = @MasaID)
    BEGIN
        THROW 50005, N'Silinecek masa bulunamadı.', 1;
    END

    /* Rezervasyonu olan masa, trg_Masalar_InsteadOfDelete trigger'ı tarafından engellenir */
    DELETE FROM dbo.Masalar
    WHERE MasaID = @MasaID;

    SELECT 1 AS EtkilenenSatir;
END;
GO

/* ============================================================
   MÜŞTERİLER
   ============================================================ */

CREATE OR ALTER PROCEDURE dbo.sp_MusteriListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MusteriID, AdSoyad, Telefon
    FROM dbo.vw_Musteriler
    ORDER BY AdSoyad ASC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MusteriSecimListesi
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        MusteriID,
        AdSoyad + N' • ' + Telefon AS MusteriBilgi
    FROM dbo.vw_Musteriler
    ORDER BY AdSoyad ASC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MusteriAra
    @Arama NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET @Arama = LTRIM(RTRIM(ISNULL(@Arama, N'')));

    SELECT MusteriID, AdSoyad, Telefon
    FROM dbo.vw_Musteriler
    WHERE AdSoyad LIKE @Arama + N'%'
       OR Telefon LIKE @Arama + N'%'
    ORDER BY AdSoyad ASC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MusteriEkle
    @AdSoyad NVARCHAR(100),
    @Telefon NVARCHAR(15)
AS
BEGIN
    SET NOCOUNT ON;
    SET @AdSoyad = LTRIM(RTRIM(ISNULL(@AdSoyad, N'')));
    SET @Telefon = LTRIM(RTRIM(ISNULL(@Telefon, N'')));

    IF @AdSoyad = N''
    BEGIN
        THROW 50010, N'Müşteri adı ve soyadı boş olamaz.', 1;
    END

    IF LEN(@Telefon) < 10 OR LEN(@Telefon) > 15
    BEGIN
        THROW 50011, N'Telefon numarası 10 ile 15 karakter arasında olmalıdır.', 1;
    END

    INSERT INTO dbo.Musteriler (AdSoyad, Telefon)
    VALUES (@AdSoyad, @Telefon);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MusteriGuncelle
    @MusteriID INT,
    @AdSoyad   NVARCHAR(100),
    @Telefon   NVARCHAR(15)
AS
BEGIN
    SET NOCOUNT ON;
    SET @AdSoyad = LTRIM(RTRIM(ISNULL(@AdSoyad, N'')));
    SET @Telefon = LTRIM(RTRIM(ISNULL(@Telefon, N'')));

    IF NOT EXISTS (SELECT 1 FROM dbo.vw_Musteriler WHERE MusteriID = @MusteriID)
    BEGIN
        THROW 50012, N'Güncellenecek müşteri bulunamadı.', 1;
    END

    IF @AdSoyad = N''
    BEGIN
        THROW 50010, N'Müşteri adı ve soyadı boş olamaz.', 1;
    END

    IF LEN(@Telefon) < 10 OR LEN(@Telefon) > 15
    BEGIN
        THROW 50011, N'Telefon numarası 10 ile 15 karakter arasında olmalıdır.', 1;
    END

    UPDATE dbo.Musteriler
    SET AdSoyad = @AdSoyad,
        Telefon = @Telefon
    WHERE MusteriID = @MusteriID;

    SELECT @@ROWCOUNT AS EtkilenenSatir;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MusteriSil
    @MusteriID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.vw_Musteriler WHERE MusteriID = @MusteriID)
    BEGIN
        THROW 50012, N'Silinecek müşteri bulunamadı.', 1;
    END

    IF EXISTS (SELECT 1 FROM dbo.vw_Rezervasyonlar WHERE MusteriID = @MusteriID)
    BEGIN
        THROW 50013, N'Bu müşteriye ait rezervasyon kayıtları bulunduğu için müşteri silinemez. Önce ilgili rezervasyonları silin.', 1;
    END

    DELETE FROM dbo.Musteriler
    WHERE MusteriID = @MusteriID;

    SELECT 1 AS EtkilenenSatir;
END;
GO

/* ============================================================
   ÜRÜNLER
   ============================================================ */

CREATE OR ALTER PROCEDURE dbo.sp_UrunListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT UrunID, UrunAdi, Kategori, Fiyat
    FROM dbo.vw_Urunler
    ORDER BY UrunAdi ASC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_UrunSecimListesi
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        UrunID,
        UrunAdi + N' • ' + REPLACE(CONVERT(NVARCHAR(30), Fiyat), N'.', N',') + N' TL' AS UrunBilgi,
        Fiyat
    FROM dbo.vw_Urunler
    ORDER BY UrunAdi ASC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_UrunAra
    @Arama NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET @Arama = LTRIM(RTRIM(ISNULL(@Arama, N'')));

    SELECT UrunID, UrunAdi, Kategori, Fiyat
    FROM dbo.vw_Urunler
    WHERE UrunAdi LIKE @Arama + N'%'
       OR Kategori LIKE @Arama + N'%'
    ORDER BY UrunAdi ASC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_UrunEkle
    @UrunAdi  NVARCHAR(100),
    @Kategori NVARCHAR(50),
    @Fiyat    DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    SET @UrunAdi = LTRIM(RTRIM(ISNULL(@UrunAdi, N'')));
    SET @Kategori = LTRIM(RTRIM(ISNULL(@Kategori, N'')));

    IF @UrunAdi = N''
    BEGIN
        THROW 50020, N'Ürün adı boş olamaz.', 1;
    END

    IF @Kategori = N''
    BEGIN
        THROW 50021, N'Ürün kategorisi boş olamaz.', 1;
    END

    IF @Fiyat IS NULL OR @Fiyat < 0
    BEGIN
        THROW 50022, N'Ürün fiyatı sıfırdan küçük olamaz.', 1;
    END

    INSERT INTO dbo.Urunler (UrunAdi, Kategori, Fiyat)
    VALUES (@UrunAdi, @Kategori, @Fiyat);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_UrunGuncelle
    @UrunID   INT,
    @UrunAdi  NVARCHAR(100),
    @Kategori NVARCHAR(50),
    @Fiyat    DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    SET @UrunAdi = LTRIM(RTRIM(ISNULL(@UrunAdi, N'')));
    SET @Kategori = LTRIM(RTRIM(ISNULL(@Kategori, N'')));

    IF NOT EXISTS (SELECT 1 FROM dbo.vw_Urunler WHERE UrunID = @UrunID)
    BEGIN
        THROW 50023, N'Güncellenecek ürün bulunamadı.', 1;
    END

    IF @UrunAdi = N''
    BEGIN
        THROW 50020, N'Ürün adı boş olamaz.', 1;
    END

    IF @Kategori = N''
    BEGIN
        THROW 50021, N'Ürün kategorisi boş olamaz.', 1;
    END

    IF @Fiyat IS NULL OR @Fiyat < 0
    BEGIN
        THROW 50022, N'Ürün fiyatı sıfırdan küçük olamaz.', 1;
    END

    UPDATE dbo.Urunler
    SET UrunAdi = @UrunAdi,
        Kategori = @Kategori,
        Fiyat = @Fiyat
    WHERE UrunID = @UrunID;

    SELECT @@ROWCOUNT AS EtkilenenSatir;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_UrunSil
    @UrunID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.vw_Urunler WHERE UrunID = @UrunID)
    BEGIN
        THROW 50023, N'Silinecek ürün bulunamadı.', 1;
    END

    /* Siparişi olan ürün, trg_Urunler_InsteadOfDelete trigger'ı tarafından engellenir */
    DELETE FROM dbo.Urunler
    WHERE UrunID = @UrunID;

    SELECT 1 AS EtkilenenSatir;
END;
GO

/* ============================================================
   REZERVASYONLAR
   ============================================================ */

CREATE OR ALTER PROCEDURE dbo.sp_RezervasyonListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        RezervasyonID,
        MusteriID,
        Musteri,
        MasaID,
        MasaNo,
        MasaKategori,
        KisiSayisi,
        RezervasyonTarihi
    FROM dbo.vw_Rezervasyonlar
    ORDER BY RezervasyonTarihi DESC, RezervasyonID DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_RezervasyonSecimListesi
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        RezervasyonID,
        N'#' + CAST(RezervasyonID AS NVARCHAR(10)) + N' • ' + Musteri +
        N' / Masa ' + CAST(MasaNo AS NVARCHAR(10)) + N' • ' +
        CONVERT(NVARCHAR(16), RezervasyonTarihi, 120) AS RezervasyonBilgi
    FROM dbo.vw_Rezervasyonlar
    ORDER BY RezervasyonTarihi DESC, RezervasyonID DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_RezervasyonAra
    @Arama NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET @Arama = LTRIM(RTRIM(ISNULL(@Arama, N'')));

    SELECT
        RezervasyonID,
        MusteriID,
        Musteri,
        MasaID,
        MasaNo,
        MasaKategori,
        KisiSayisi,
        RezervasyonTarihi
    FROM dbo.vw_Rezervasyonlar
    WHERE Musteri LIKE @Arama + N'%'
       OR CAST(MasaNo AS NVARCHAR(10)) LIKE @Arama + N'%'
    ORDER BY RezervasyonTarihi DESC, RezervasyonID DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_RezervasyonEkle
    @MusteriID         INT,
    @MasaID            INT,
    @KisiSayisi        INT,
    @RezervasyonTarihi DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @RezervasyonTarihi IS NULL
        SET @RezervasyonTarihi = GETDATE();

    IF NOT EXISTS (SELECT 1 FROM dbo.vw_Musteriler WHERE MusteriID = @MusteriID)
    BEGIN
        THROW 50030, N'Seçilen müşteri bulunamadı.', 1;
    END

    DECLARE @Kapasite INT = (SELECT Kapasite FROM dbo.vw_Masalar WHERE MasaID = @MasaID);

    IF @Kapasite IS NULL
    BEGIN
        THROW 50031, N'Seçilen masa bulunamadı.', 1;
    END

    IF @KisiSayisi IS NULL OR @KisiSayisi <= 0
    BEGIN
        THROW 50032, N'Kişi sayısı sıfırdan büyük olmalıdır.', 1;
    END

    IF @KisiSayisi > @Kapasite
    BEGIN
        THROW 50033, N'Kişi sayısı seçilen masanın kapasitesinden fazla olamaz.', 1;
    END

    INSERT INTO dbo.Rezervasyonlar (MusteriID, MasaID, KisiSayisi, RezervasyonTarihi)
    VALUES (@MusteriID, @MasaID, @KisiSayisi, @RezervasyonTarihi);

    /* trg_Rezervasyon_MasaDurumu trigger'ı ilgili masayı otomatik 'Rezerve' yapar */
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_RezervasyonGuncelle
    @RezervasyonID     INT,
    @MusteriID         INT,
    @MasaID            INT,
    @KisiSayisi        INT,
    @RezervasyonTarihi DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.vw_Rezervasyonlar WHERE RezervasyonID = @RezervasyonID)
    BEGIN
        THROW 50034, N'Güncellenecek rezervasyon bulunamadı.', 1;
    END

    IF @RezervasyonTarihi IS NULL
        SET @RezervasyonTarihi = (SELECT RezervasyonTarihi FROM dbo.vw_Rezervasyonlar WHERE RezervasyonID = @RezervasyonID);

    IF NOT EXISTS (SELECT 1 FROM dbo.vw_Musteriler WHERE MusteriID = @MusteriID)
    BEGIN
        THROW 50030, N'Seçilen müşteri bulunamadı.', 1;
    END

    DECLARE @Kapasite INT = (SELECT Kapasite FROM dbo.vw_Masalar WHERE MasaID = @MasaID);

    IF @Kapasite IS NULL
    BEGIN
        THROW 50031, N'Seçilen masa bulunamadı.', 1;
    END

    IF @KisiSayisi IS NULL OR @KisiSayisi <= 0
    BEGIN
        THROW 50032, N'Kişi sayısı sıfırdan büyük olmalıdır.', 1;
    END

    IF @KisiSayisi > @Kapasite
    BEGIN
        THROW 50033, N'Kişi sayısı seçilen masanın kapasitesinden fazla olamaz.', 1;
    END

    UPDATE dbo.Rezervasyonlar
    SET MusteriID = @MusteriID,
        MasaID = @MasaID,
        KisiSayisi = @KisiSayisi,
        RezervasyonTarihi = @RezervasyonTarihi
    WHERE RezervasyonID = @RezervasyonID;

    SELECT @@ROWCOUNT AS EtkilenenSatir;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_RezervasyonSil
    @RezervasyonID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.vw_Rezervasyonlar WHERE RezervasyonID = @RezervasyonID)
    BEGIN
        THROW 50034, N'Silinecek rezervasyon bulunamadı.', 1;
    END

    IF EXISTS (SELECT 1 FROM dbo.vw_Siparisler WHERE RezervasyonID = @RezervasyonID)
    BEGIN
        THROW 50035, N'Bu rezervasyona ait sipariş kayıtları bulunduğu için rezervasyon silinemez. Önce ilgili siparişleri silin.', 1;
    END

    DELETE FROM dbo.Rezervasyonlar
    WHERE RezervasyonID = @RezervasyonID;

    /* Trigger, masada başka rezervasyon kalmadıysa Durum'u 'Boş' yapar */
    SELECT 1 AS EtkilenenSatir;
END;
GO

/* ============================================================
   SİPARİŞLER
   ============================================================ */

CREATE OR ALTER PROCEDURE dbo.sp_SiparisListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        SiparisID,
        RezervasyonID,
        Musteri,
        MasaNo,
        UrunID,
        Urun,
        BirimFiyat,
        Adet,
        Tutar,
        SiparisTarihi
    FROM dbo.vw_Siparisler
    ORDER BY SiparisTarihi DESC, SiparisID DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_SiparisAra
    @Arama NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET @Arama = LTRIM(RTRIM(ISNULL(@Arama, N'')));

    SELECT
        SiparisID,
        RezervasyonID,
        Musteri,
        MasaNo,
        UrunID,
        Urun,
        BirimFiyat,
        Adet,
        Tutar,
        SiparisTarihi
    FROM dbo.vw_Siparisler
    WHERE Musteri LIKE @Arama + N'%'
       OR Urun LIKE @Arama + N'%'
       OR CAST(MasaNo AS NVARCHAR(10)) LIKE @Arama + N'%'
    ORDER BY SiparisTarihi DESC, SiparisID DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_SiparisEkle
    @RezervasyonID INT,
    @UrunID        INT,
    @Adet          INT,
    @SiparisTarihi DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @SiparisTarihi IS NULL
        SET @SiparisTarihi = GETDATE();

    IF NOT EXISTS (SELECT 1 FROM dbo.vw_Rezervasyonlar WHERE RezervasyonID = @RezervasyonID)
    BEGIN
        THROW 50040, N'Seçilen rezervasyon bulunamadı.', 1;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.vw_Urunler WHERE UrunID = @UrunID)
    BEGIN
        THROW 50041, N'Seçilen ürün bulunamadı.', 1;
    END

    IF @Adet IS NULL OR @Adet <= 0
    BEGIN
        THROW 50042, N'Sipariş adedi sıfırdan büyük olmalıdır.', 1;
    END

    INSERT INTO dbo.Siparisler (RezervasyonID, UrunID, Adet, SiparisTarihi)
    VALUES (@RezervasyonID, @UrunID, @Adet, @SiparisTarihi);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_SiparisGuncelle
    @SiparisID     INT,
    @RezervasyonID INT,
    @UrunID        INT,
    @Adet          INT,
    @SiparisTarihi DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.vw_Siparisler WHERE SiparisID = @SiparisID)
    BEGIN
        THROW 50043, N'Güncellenecek sipariş bulunamadı.', 1;
    END

    IF @SiparisTarihi IS NULL
        SET @SiparisTarihi = (SELECT SiparisTarihi FROM dbo.vw_Siparisler WHERE SiparisID = @SiparisID);

    IF NOT EXISTS (SELECT 1 FROM dbo.vw_Rezervasyonlar WHERE RezervasyonID = @RezervasyonID)
    BEGIN
        THROW 50040, N'Seçilen rezervasyon bulunamadı.', 1;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.vw_Urunler WHERE UrunID = @UrunID)
    BEGIN
        THROW 50041, N'Seçilen ürün bulunamadı.', 1;
    END

    IF @Adet IS NULL OR @Adet <= 0
    BEGIN
        THROW 50042, N'Sipariş adedi sıfırdan büyük olmalıdır.', 1;
    END

    UPDATE dbo.Siparisler
    SET RezervasyonID = @RezervasyonID,
        UrunID = @UrunID,
        Adet = @Adet,
        SiparisTarihi = @SiparisTarihi
    WHERE SiparisID = @SiparisID;

    SELECT @@ROWCOUNT AS EtkilenenSatir;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_SiparisSil
    @SiparisID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.vw_Siparisler WHERE SiparisID = @SiparisID)
    BEGIN
        THROW 50043, N'Silinecek sipariş bulunamadı.', 1;
    END

    DELETE FROM dbo.Siparisler
    WHERE SiparisID = @SiparisID;

    SELECT 1 AS EtkilenenSatir;
END;
GO

/* ============================================================
   ÖZEL SORGULAR VE RAPORLAR
   ============================================================ */

CREATE OR ALTER PROCEDURE dbo.sp_EnPahaliUrun
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        UrunID,
        Urun AS [Ürün Adı],
        Kategori,
        Fiyat
    FROM dbo.vw_EnPahaliUrun;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_EnCokUrunSatinAlanMusteri
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        MusteriID,
        Musteri AS [Müşteri],
        Telefon,
        ToplamUrunAdedi AS [Toplam Ürün Adedi],
        ToplamHarcama AS [Toplam Harcama]
    FROM dbo.vw_EnCokUrunSatinAlanMusteri;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MusteriHarcamaRaporu
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        MusteriID,
        Musteri AS [Müşteri],
        Telefon,
        RezervasyonSayisi AS [Rezervasyon Sayısı],
        ToplamUrunAdedi AS [Toplam Ürün Adedi],
        ToplamHarcama AS [Toplam Harcama]
    FROM dbo.vw_MusteriHarcamaRaporu
    ORDER BY ToplamHarcama DESC, Musteri ASC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_EnPopulerMasa
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        MasaID,
        MasaNo AS [Masa No],
        Kategori,
        RezervasyonSayisi AS [Rezervasyon Sayısı],
        ToplamKisiSayisi AS [Toplam Kişi Sayısı]
    FROM dbo.vw_EnPopulerMasa;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_EnCokSatanUrunler
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        UrunID,
        Urun AS [Ürün Adı],
        Kategori,
        SatilanAdet AS [Satılan Adet],
        ToplamGelir AS [Toplam Gelir]
    FROM dbo.vw_EnCokSatanUrunler;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_KategoriGelirRaporu
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        Kategori,
        SiparisSayisi AS [Sipariş Sayısı],
        SatilanAdet AS [Satılan Adet],
        ToplamGelir AS [Toplam Gelir]
    FROM dbo.vw_KategoriGelirRaporu
    ORDER BY ToplamGelir DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_DashboardOzet
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        MusteriSayisi,
        MasaSayisi,
        DoluMasaSayisi,
        UrunSayisi,
        RezervasyonSayisi,
        SiparisSayisi,
        ToplamCiro
    FROM dbo.vw_DashboardOzet;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_SonRezervasyonlar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (5)
        RezervasyonID,
        Musteri,
        MasaNo,
        KisiSayisi,
        RezervasyonTarihi
    FROM dbo.vw_Rezervasyonlar
    ORDER BY RezervasyonTarihi DESC, RezervasyonID DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_SonSiparisler
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (5)
        SiparisID,
        Musteri,
        Urun,
        Adet,
        Tutar,
        SiparisTarihi
    FROM dbo.vw_Siparisler
    ORDER BY SiparisTarihi DESC, SiparisID DESC;
END;
GO
