/* ============================================================
   Restoran Rezervasyon ve Sipariş Otomasyonu
   01 - VERİTABANI VE TABLO YAPISI (MSSQL / T-SQL)
   ============================================================
   Bu script veritabanını sıfırdan oluşturur.
   Dikkat: RESTAURANTOTOMASYONU veritabanı varsa silinip yeniden kurulur.
   ============================================================ */

USE [master];
GO

IF DB_ID(N'RESTAURANTOTOMASYONU') IS NOT NULL
BEGIN
    ALTER DATABASE [RESTAURANTOTOMASYONU] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [RESTAURANTOTOMASYONU];
END
GO

CREATE DATABASE [RESTAURANTOTOMASYONU]
    COLLATE Turkish_CI_AS;
GO

USE [RESTAURANTOTOMASYONU];
GO

/* ------------------------------------------------------------
   1) MASALAR
   Kategori = masanın bulunduğu bölüm/tür (İç Salon, Teras, VIP ...)
   Durum    = Boş / Rezerve (rezervasyon trigger'ı tarafından yönetilir)
   ------------------------------------------------------------ */
CREATE TABLE dbo.Masalar
(
    MasaID    INT IDENTITY(1,1) NOT NULL,
    MasaNo    INT NOT NULL,
    Kategori  NVARCHAR(50) NOT NULL,
    Kapasite  INT NOT NULL,
    Durum     NVARCHAR(20) NOT NULL
        CONSTRAINT DF_Masalar_Durum DEFAULT (N'Boş'),

    CONSTRAINT PK_Masalar PRIMARY KEY CLUSTERED (MasaID),
    CONSTRAINT UQ_Masalar_MasaNo UNIQUE (MasaNo),
    CONSTRAINT CK_Masalar_MasaNo CHECK (MasaNo > 0),
    CONSTRAINT CK_Masalar_Kapasite CHECK (Kapasite BETWEEN 1 AND 50),
    CONSTRAINT CK_Masalar_Durum CHECK (Durum IN (N'Boş', N'Rezerve'))
);
GO

/* ------------------------------------------------------------
   2) MÜŞTERİLER
   ------------------------------------------------------------ */
CREATE TABLE dbo.Musteriler
(
    MusteriID INT IDENTITY(1,1) NOT NULL,
    AdSoyad   NVARCHAR(100) NOT NULL,
    Telefon   NVARCHAR(15) NOT NULL,

    CONSTRAINT PK_Musteriler PRIMARY KEY CLUSTERED (MusteriID),
    CONSTRAINT CK_Musteriler_AdSoyad CHECK (LEN(LTRIM(RTRIM(AdSoyad))) > 0),
    CONSTRAINT CK_Musteriler_Telefon CHECK (LEN(Telefon) BETWEEN 10 AND 15)
);
GO

/* ------------------------------------------------------------
   3) ÜRÜNLER (MENÜ)
   ------------------------------------------------------------ */
CREATE TABLE dbo.Urunler
(
    UrunID   INT IDENTITY(1,1) NOT NULL,
    UrunAdi  NVARCHAR(100) NOT NULL,
    Kategori NVARCHAR(50) NOT NULL,
    Fiyat    DECIMAL(10,2) NOT NULL,

    CONSTRAINT PK_Urunler PRIMARY KEY CLUSTERED (UrunID),
    CONSTRAINT CK_Urunler_UrunAdi CHECK (LEN(LTRIM(RTRIM(UrunAdi))) > 0),
    CONSTRAINT CK_Urunler_Kategori CHECK (LEN(LTRIM(RTRIM(Kategori))) > 0),
    CONSTRAINT CK_Urunler_Fiyat CHECK (Fiyat >= 0)
);
GO

/* ------------------------------------------------------------
   4) REZERVASYONLAR
   Bir müşteri bir masaya rezervasyon yapar (Musteriler 1 - N Rezervasyonlar,
   Masalar 1 - N Rezervasyonlar).
   ------------------------------------------------------------ */
CREATE TABLE dbo.Rezervasyonlar
(
    RezervasyonID      INT IDENTITY(1,1) NOT NULL,
    MusteriID          INT NOT NULL,
    MasaID             INT NOT NULL,
    KisiSayisi         INT NOT NULL,
    RezervasyonTarihi  DATETIME NOT NULL
        CONSTRAINT DF_Rezervasyonlar_Tarih DEFAULT (GETDATE()),

    CONSTRAINT PK_Rezervasyonlar PRIMARY KEY CLUSTERED (RezervasyonID),
    CONSTRAINT CK_Rezervasyonlar_KisiSayisi CHECK (KisiSayisi > 0),
    CONSTRAINT FK_Rezervasyonlar_Musteriler FOREIGN KEY (MusteriID)
        REFERENCES dbo.Musteriler (MusteriID),
    CONSTRAINT FK_Rezervasyonlar_Masalar FOREIGN KEY (MasaID)
        REFERENCES dbo.Masalar (MasaID)
);
GO

/* ------------------------------------------------------------
   5) SİPARİŞLER
   Bir rezervasyona ait ürün sipariş satırları.
   Rezervasyonlar ile Urunler arasındaki N - N ilişkiyi çözer.
   ------------------------------------------------------------ */
CREATE TABLE dbo.Siparisler
(
    SiparisID     INT IDENTITY(1,1) NOT NULL,
    RezervasyonID INT NOT NULL,
    UrunID        INT NOT NULL,
    Adet          INT NOT NULL,
    SiparisTarihi DATETIME NOT NULL
        CONSTRAINT DF_Siparisler_Tarih DEFAULT (GETDATE()),

    CONSTRAINT PK_Siparisler PRIMARY KEY CLUSTERED (SiparisID),
    CONSTRAINT CK_Siparisler_Adet CHECK (Adet > 0),
    CONSTRAINT FK_Siparisler_Rezervasyonlar FOREIGN KEY (RezervasyonID)
        REFERENCES dbo.Rezervasyonlar (RezervasyonID),
    CONSTRAINT FK_Siparisler_Urunler FOREIGN KEY (UrunID)
        REFERENCES dbo.Urunler (UrunID)
);
GO
