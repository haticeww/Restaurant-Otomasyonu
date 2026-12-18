/* ============================================================
   Restoran Rezervasyon ve Sipariş Otomasyonu
   06 - ÖRNEK VERİLER
   ============================================================
   Tüm örnek kayıtlar saklı prosedürler çağrılarak eklenir.
   Böylece script aynı zamanda CRUD prosedürlerini ve trigger'ları test eder.
   Not: Bu script boş (yeni kurulmuş) veritabanı için hazırlanmıştır.
   ============================================================ */

USE [RESTAURANTOTOMASYONU];
GO

SET NOCOUNT ON;
GO

/* ---------- MASALAR ---------- */
EXEC dbo.sp_MasaEkle @MasaNo = 1,  @Kategori = N'İç Salon',      @Kapasite = 4;
EXEC dbo.sp_MasaEkle @MasaNo = 2,  @Kategori = N'İç Salon',      @Kapasite = 4;
EXEC dbo.sp_MasaEkle @MasaNo = 3,  @Kategori = N'İç Salon',      @Kapasite = 2;
EXEC dbo.sp_MasaEkle @MasaNo = 4,  @Kategori = N'Pencere Kenarı', @Kapasite = 4;
EXEC dbo.sp_MasaEkle @MasaNo = 5,  @Kategori = N'Pencere Kenarı', @Kapasite = 2;
EXEC dbo.sp_MasaEkle @MasaNo = 6,  @Kategori = N'Teras',          @Kapasite = 6;
EXEC dbo.sp_MasaEkle @MasaNo = 7,  @Kategori = N'Teras',          @Kapasite = 4;
EXEC dbo.sp_MasaEkle @MasaNo = 8,  @Kategori = N'Bahçe',          @Kapasite = 8;
EXEC dbo.sp_MasaEkle @MasaNo = 9,  @Kategori = N'VIP Salon',      @Kapasite = 10;
EXEC dbo.sp_MasaEkle @MasaNo = 10, @Kategori = N'VIP Salon',      @Kapasite = 6;
GO

/* ---------- MÜŞTERİLER ---------- */
EXEC dbo.sp_MusteriEkle @AdSoyad = N'Ayşe Yılmaz',  @Telefon = N'05321234567';
EXEC dbo.sp_MusteriEkle @AdSoyad = N'Mehmet Kaya',  @Telefon = N'05329876543';
EXEC dbo.sp_MusteriEkle @AdSoyad = N'Zeynep Demir', @Telefon = N'05421112233';
EXEC dbo.sp_MusteriEkle @AdSoyad = N'Ahmet Çelik',  @Telefon = N'05534445566';
EXEC dbo.sp_MusteriEkle @AdSoyad = N'Elif Şahin',   @Telefon = N'05067778899';
EXEC dbo.sp_MusteriEkle @AdSoyad = N'Burak Öztürk', @Telefon = N'05351231232';
EXEC dbo.sp_MusteriEkle @AdSoyad = N'Selin Arslan', @Telefon = N'05442223344';
EXEC dbo.sp_MusteriEkle @AdSoyad = N'Emre Koç',     @Telefon = N'05366667788';
GO

/* ---------- ÜRÜNLER ---------- */
EXEC dbo.sp_UrunEkle @UrunAdi = N'Mercimek Çorbası',        @Kategori = N'Çorba',           @Fiyat = 95.00;
EXEC dbo.sp_UrunEkle @UrunAdi = N'Kremalı Mantar Çorbası',  @Kategori = N'Çorba',           @Fiyat = 115.00;
EXEC dbo.sp_UrunEkle @UrunAdi = N'Çoban Salata',            @Kategori = N'Salata',          @Fiyat = 120.00;
EXEC dbo.sp_UrunEkle @UrunAdi = N'Sezar Salata',            @Kategori = N'Salata',          @Fiyat = 165.00;
EXEC dbo.sp_UrunEkle @UrunAdi = N'Izgara Köfte',            @Kategori = N'Ana Yemek',       @Fiyat = 280.00;
EXEC dbo.sp_UrunEkle @UrunAdi = N'Tavuk Şiş',               @Kategori = N'Ana Yemek',       @Fiyat = 260.00;
EXEC dbo.sp_UrunEkle @UrunAdi = N'Adana Kebap',             @Kategori = N'Kebap & Izgara',  @Fiyat = 320.00;
EXEC dbo.sp_UrunEkle @UrunAdi = N'Karışık Izgara',          @Kategori = N'Kebap & Izgara',  @Fiyat = 480.00;
EXEC dbo.sp_UrunEkle @UrunAdi = N'Margarita Pizza',         @Kategori = N'Pizza',           @Fiyat = 230.00;
EXEC dbo.sp_UrunEkle @UrunAdi = N'Karışık Pizza',           @Kategori = N'Pizza',           @Fiyat = 295.00;
EXEC dbo.sp_UrunEkle @UrunAdi = N'Et Döner',                @Kategori = N'Ana Yemek',       @Fiyat = 240.00;
EXEC dbo.sp_UrunEkle @UrunAdi = N'Cheesecake',              @Kategori = N'Tatlı',           @Fiyat = 140.00;
EXEC dbo.sp_UrunEkle @UrunAdi = N'Sütlaç',                  @Kategori = N'Tatlı',           @Fiyat = 90.00;
EXEC dbo.sp_UrunEkle @UrunAdi = N'Baklava',                 @Kategori = N'Tatlı',           @Fiyat = 150.00;
EXEC dbo.sp_UrunEkle @UrunAdi = N'Ayran',                   @Kategori = N'İçecek',          @Fiyat = 40.00;
EXEC dbo.sp_UrunEkle @UrunAdi = N'Kola',                    @Kategori = N'İçecek',          @Fiyat = 55.00;
EXEC dbo.sp_UrunEkle @UrunAdi = N'Limonata',                @Kategori = N'İçecek',          @Fiyat = 70.00;
EXEC dbo.sp_UrunEkle @UrunAdi = N'Türk Kahvesi',            @Kategori = N'Sıcak İçecek',    @Fiyat = 65.00;
GO

/* ---------- REZERVASYONLAR VE SİPARİŞLER ---------- */
DECLARE @Bugun DATETIME = CAST(CAST(GETDATE() AS DATE) AS DATETIME);

/* Müşteri ID'leri */
DECLARE @Ayse   INT = (SELECT MusteriID FROM dbo.Musteriler WHERE AdSoyad = N'Ayşe Yılmaz');
DECLARE @Mehmet INT = (SELECT MusteriID FROM dbo.Musteriler WHERE AdSoyad = N'Mehmet Kaya');
DECLARE @Zeynep INT = (SELECT MusteriID FROM dbo.Musteriler WHERE AdSoyad = N'Zeynep Demir');
DECLARE @Ahmet  INT = (SELECT MusteriID FROM dbo.Musteriler WHERE AdSoyad = N'Ahmet Çelik');
DECLARE @Elif   INT = (SELECT MusteriID FROM dbo.Musteriler WHERE AdSoyad = N'Elif Şahin');
DECLARE @Burak  INT = (SELECT MusteriID FROM dbo.Musteriler WHERE AdSoyad = N'Burak Öztürk');
DECLARE @Selin  INT = (SELECT MusteriID FROM dbo.Musteriler WHERE AdSoyad = N'Selin Arslan');
DECLARE @Emre   INT = (SELECT MusteriID FROM dbo.Musteriler WHERE AdSoyad = N'Emre Koç');

/* Masa ID'leri */
DECLARE @Masa1 INT = (SELECT MasaID FROM dbo.Masalar WHERE MasaNo = 1);
DECLARE @Masa3 INT = (SELECT MasaID FROM dbo.Masalar WHERE MasaNo = 3);
DECLARE @Masa4 INT = (SELECT MasaID FROM dbo.Masalar WHERE MasaNo = 4);
DECLARE @Masa5 INT = (SELECT MasaID FROM dbo.Masalar WHERE MasaNo = 5);
DECLARE @Masa6 INT = (SELECT MasaID FROM dbo.Masalar WHERE MasaNo = 6);
DECLARE @Masa8 INT = (SELECT MasaID FROM dbo.Masalar WHERE MasaNo = 8);
DECLARE @Masa9 INT = (SELECT MasaID FROM dbo.Masalar WHERE MasaNo = 9);

/* Ürün ID'leri */
DECLARE @Mercimek      INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunAdi = N'Mercimek Çorbası');
DECLARE @Kremali       INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunAdi = N'Kremalı Mantar Çorbası');
DECLARE @Coban         INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunAdi = N'Çoban Salata');
DECLARE @Sezar         INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunAdi = N'Sezar Salata');
DECLARE @TavukSis      INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunAdi = N'Tavuk Şiş');
DECLARE @Adana         INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunAdi = N'Adana Kebap');
DECLARE @KarisikIzgara INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunAdi = N'Karışık Izgara');
DECLARE @Margarita     INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunAdi = N'Margarita Pizza');
DECLARE @KarisikPizza  INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunAdi = N'Karışık Pizza');
DECLARE @EtDoner       INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunAdi = N'Et Döner');
DECLARE @Cheesecake    INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunAdi = N'Cheesecake');
DECLARE @Sutlac        INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunAdi = N'Sütlaç');
DECLARE @Baklava       INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunAdi = N'Baklava');
DECLARE @Ayran         INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunAdi = N'Ayran');
DECLARE @Kola          INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunAdi = N'Kola');
DECLARE @Limonata      INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunAdi = N'Limonata');
DECLARE @TurkKahvesi   INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunAdi = N'Türk Kahvesi');

/* Geçici tablo: saklı prosedürlerin döndürdüğü yeni ID'yi yakalamak için */
DECLARE @Sonuc TABLE (YeniID INT);
DECLARE @r1 INT, @r2 INT, @r3 INT, @r4 INT, @r5 INT, @r6 INT;
DECLARE @r7 INT, @r8 INT, @r9 INT, @r10 INT, @r11 INT, @r12 INT;
DECLARE @r1Tarih DATETIME, @r2Tarih DATETIME, @r3Tarih DATETIME, @r4Tarih DATETIME;
DECLARE @r5Tarih DATETIME, @r6Tarih DATETIME, @r7Tarih DATETIME, @r8Tarih DATETIME;
DECLARE @r9Tarih DATETIME, @r10Tarih DATETIME, @r11Tarih DATETIME, @r12Tarih DATETIME;
DECLARE @t DATETIME;

/* --- Rezervasyon 1: Ayşe Yılmaz - Masa 4 (8 gün önce 19:00) --- */
SET @r1Tarih = DATEADD(HOUR, 19, DATEADD(DAY, -8, @Bugun));
DELETE FROM @Sonuc;
INSERT INTO @Sonuc (YeniID)
EXEC dbo.sp_RezervasyonEkle @MusteriID = @Ayse, @MasaID = @Masa4, @KisiSayisi = 4, @RezervasyonTarihi = @r1Tarih;
SET @r1 = (SELECT YeniID FROM @Sonuc);

SET @t = DATEADD(MINUTE, 25, @r1Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r1, @UrunID = @Mercimek, @Adet = 2, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 30, @r1Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r1, @UrunID = @KarisikIzgara, @Adet = 1, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 32, @r1Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r1, @UrunID = @Adana, @Adet = 1, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 35, @r1Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r1, @UrunID = @Coban, @Adet = 1, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 40, @r1Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r1, @UrunID = @Ayran, @Adet = 2, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 65, @r1Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r1, @UrunID = @Baklava, @Adet = 1, @SiparisTarihi = @t;

/* --- Rezervasyon 2: Mehmet Kaya - Masa 6 (7 gün önce 20:00) --- */
SET @r2Tarih = DATEADD(HOUR, 20, DATEADD(DAY, -7, @Bugun));
DELETE FROM @Sonuc;
INSERT INTO @Sonuc (YeniID)
EXEC dbo.sp_RezervasyonEkle @MusteriID = @Mehmet, @MasaID = @Masa6, @KisiSayisi = 6, @RezervasyonTarihi = @r2Tarih;
SET @r2 = (SELECT YeniID FROM @Sonuc);

SET @t = DATEADD(MINUTE, 20, @r2Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r2, @UrunID = @Mercimek, @Adet = 3, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 25, @r2Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r2, @UrunID = @Adana, @Adet = 2, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 28, @r2Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r2, @UrunID = @KarisikIzgara, @Adet = 1, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 30, @r2Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r2, @UrunID = @Kola, @Adet = 2, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 35, @r2Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r2, @UrunID = @KarisikPizza, @Adet = 1, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 70, @r2Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r2, @UrunID = @Sutlac, @Adet = 1, @SiparisTarihi = @t;

/* --- Rezervasyon 3: Zeynep Demir - Masa 3 (7 gün önce 19:30) --- */
SET @r3Tarih = DATEADD(MINUTE, 30, DATEADD(HOUR, 19, DATEADD(DAY, -7, @Bugun)));
DELETE FROM @Sonuc;
INSERT INTO @Sonuc (YeniID)
EXEC dbo.sp_RezervasyonEkle @MusteriID = @Zeynep, @MasaID = @Masa3, @KisiSayisi = 2, @RezervasyonTarihi = @r3Tarih;
SET @r3 = (SELECT YeniID FROM @Sonuc);

SET @t = DATEADD(MINUTE, 15, @r3Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r3, @UrunID = @Kremali, @Adet = 2, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 25, @r3Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r3, @UrunID = @EtDoner, @Adet = 2, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 28, @r3Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r3, @UrunID = @Limonata, @Adet = 2, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 55, @r3Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r3, @UrunID = @Cheesecake, @Adet = 1, @SiparisTarihi = @t;

/* --- Rezervasyon 4: Ahmet Çelik - Masa 9 (6 gün önce 20:00) --- */
SET @r4Tarih = DATEADD(HOUR, 20, DATEADD(DAY, -6, @Bugun));
DELETE FROM @Sonuc;
INSERT INTO @Sonuc (YeniID)
EXEC dbo.sp_RezervasyonEkle @MusteriID = @Ahmet, @MasaID = @Masa9, @KisiSayisi = 8, @RezervasyonTarihi = @r4Tarih;
SET @r4 = (SELECT YeniID FROM @Sonuc);

SET @t = DATEADD(MINUTE, 20, @r4Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r4, @UrunID = @Mercimek, @Adet = 4, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 35, @r4Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r4, @UrunID = @KarisikIzgara, @Adet = 2, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 38, @r4Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r4, @UrunID = @Adana, @Adet = 2, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 40, @r4Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r4, @UrunID = @Coban, @Adet = 2, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 42, @r4Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r4, @UrunID = @Sezar, @Adet = 2, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 45, @r4Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r4, @UrunID = @Ayran, @Adet = 4, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 75, @r4Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r4, @UrunID = @Baklava, @Adet = 2, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 90, @r4Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r4, @UrunID = @TurkKahvesi, @Adet = 1, @SiparisTarihi = @t;

/* --- Rezervasyon 5: Elif Şahin - Masa 5 (5 gün önce 12:30) --- */
SET @r5Tarih = DATEADD(MINUTE, 30, DATEADD(HOUR, 12, DATEADD(DAY, -5, @Bugun)));
DELETE FROM @Sonuc;
INSERT INTO @Sonuc (YeniID)
EXEC dbo.sp_RezervasyonEkle @MusteriID = @Elif, @MasaID = @Masa5, @KisiSayisi = 2, @RezervasyonTarihi = @r5Tarih;
SET @r5 = (SELECT YeniID FROM @Sonuc);

SET @t = DATEADD(MINUTE, 10, @r5Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r5, @UrunID = @Sezar, @Adet = 1, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 15, @r5Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r5, @UrunID = @Margarita, @Adet = 1, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 18, @r5Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r5, @UrunID = @Limonata, @Adet = 1, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 50, @r5Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r5, @UrunID = @Cheesecake, @Adet = 1, @SiparisTarihi = @t;

/* --- Rezervasyon 6: Burak Öztürk - Masa 1 (4 gün önce 19:00) --- */
SET @r6Tarih = DATEADD(HOUR, 19, DATEADD(DAY, -4, @Bugun));
DELETE FROM @Sonuc;
INSERT INTO @Sonuc (YeniID)
EXEC dbo.sp_RezervasyonEkle @MusteriID = @Burak, @MasaID = @Masa1, @KisiSayisi = 4, @RezervasyonTarihi = @r6Tarih;
SET @r6 = (SELECT YeniID FROM @Sonuc);

SET @t = DATEADD(MINUTE, 12, @r6Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r6, @UrunID = @Adana, @Adet = 1, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 15, @r6Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r6, @UrunID = @Mercimek, @Adet = 1, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 18, @r6Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r6, @UrunID = @Ayran, @Adet = 1, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 45, @r6Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r6, @UrunID = @Baklava, @Adet = 1, @SiparisTarihi = @t;

/* --- Rezervasyon 7: Selin Arslan - Masa 8 (3 gün önce 20:00) --- */
SET @r7Tarih = DATEADD(HOUR, 20, DATEADD(DAY, -3, @Bugun));
DELETE FROM @Sonuc;
INSERT INTO @Sonuc (YeniID)
EXEC dbo.sp_RezervasyonEkle @MusteriID = @Selin, @MasaID = @Masa8, @KisiSayisi = 6, @RezervasyonTarihi = @r7Tarih;
SET @r7 = (SELECT YeniID FROM @Sonuc);

SET @t = DATEADD(MINUTE, 20, @r7Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r7, @UrunID = @TavukSis, @Adet = 2, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 25, @r7Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r7, @UrunID = @Sezar, @Adet = 2, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 28, @r7Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r7, @UrunID = @Limonata, @Adet = 3, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 60, @r7Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r7, @UrunID = @Sutlac, @Adet = 2, @SiparisTarihi = @t;

/* --- Rezervasyon 8: Emre Koç - Masa 1 (2 gün önce 13:00) --- */
SET @r8Tarih = DATEADD(HOUR, 13, DATEADD(DAY, -2, @Bugun));
DELETE FROM @Sonuc;
INSERT INTO @Sonuc (YeniID)
EXEC dbo.sp_RezervasyonEkle @MusteriID = @Emre, @MasaID = @Masa1, @KisiSayisi = 3, @RezervasyonTarihi = @r8Tarih;
SET @r8 = (SELECT YeniID FROM @Sonuc);

SET @t = DATEADD(MINUTE, 10, @r8Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r8, @UrunID = @EtDoner, @Adet = 1, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 12, @r8Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r8, @UrunID = @Kola, @Adet = 1, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 40, @r8Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r8, @UrunID = @Cheesecake, @Adet = 1, @SiparisTarihi = @t;

/* --- Rezervasyon 9: Ayşe Yılmaz - Masa 4 (dün 19:30) --- */
SET @r9Tarih = DATEADD(MINUTE, 30, DATEADD(HOUR, 19, DATEADD(DAY, -1, @Bugun)));
DELETE FROM @Sonuc;
INSERT INTO @Sonuc (YeniID)
EXEC dbo.sp_RezervasyonEkle @MusteriID = @Ayse, @MasaID = @Masa4, @KisiSayisi = 4, @RezervasyonTarihi = @r9Tarih;
SET @r9 = (SELECT YeniID FROM @Sonuc);

SET @t = DATEADD(MINUTE, 15, @r9Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r9, @UrunID = @TavukSis, @Adet = 1, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 20, @r9Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r9, @UrunID = @Sezar, @Adet = 1, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 22, @r9Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r9, @UrunID = @Limonata, @Adet = 1, @SiparisTarihi = @t;
SET @t = DATEADD(MINUTE, 50, @r9Tarih);
EXEC dbo.sp_SiparisEkle @RezervasyonID = @r9, @UrunID = @Cheesecake, @Adet = 1, @SiparisTarihi = @t;

/* --- Rezervasyon 10: Mehmet Kaya - Masa 9 (bugün 20:00) ---
   Gelecekteki rezervasyon olduğu için henüz siparişi yoktur. --- */
SET @r10Tarih = DATEADD(HOUR, 20, @Bugun);
DELETE FROM @Sonuc;
INSERT INTO @Sonuc (YeniID)
EXEC dbo.sp_RezervasyonEkle @MusteriID = @Mehmet, @MasaID = @Masa9, @KisiSayisi = 5, @RezervasyonTarihi = @r10Tarih;
SET @r10 = (SELECT YeniID FROM @Sonuc);

/* --- Rezervasyon 11: Zeynep Demir - Masa 6 (yarın 19:00) --- */
SET @r11Tarih = DATEADD(HOUR, 19, DATEADD(DAY, 1, @Bugun));
DELETE FROM @Sonuc;
INSERT INTO @Sonuc (YeniID)
EXEC dbo.sp_RezervasyonEkle @MusteriID = @Zeynep, @MasaID = @Masa6, @KisiSayisi = 4, @RezervasyonTarihi = @r11Tarih;
SET @r11 = (SELECT YeniID FROM @Sonuc);

/* --- Rezervasyon 12: Ahmet Çelik - Masa 8 (2 gün sonra 20:30) --- */
SET @r12Tarih = DATEADD(MINUTE, 30, DATEADD(HOUR, 20, DATEADD(DAY, 2, @Bugun)));
DELETE FROM @Sonuc;
INSERT INTO @Sonuc (YeniID)
EXEC dbo.sp_RezervasyonEkle @MusteriID = @Ahmet, @MasaID = @Masa8, @KisiSayisi = 8, @RezervasyonTarihi = @r12Tarih;
SET @r12 = (SELECT YeniID FROM @Sonuc);
GO

/* ---------- KONTROL ÖZETİ ---------- */
SELECT N'Masalar' AS Tablo, COUNT(*) AS KayitSayisi FROM dbo.Masalar
UNION ALL SELECT N'Musteriler', COUNT(*) FROM dbo.Musteriler
UNION ALL SELECT N'Urunler', COUNT(*) FROM dbo.Urunler
UNION ALL SELECT N'Rezervasyonlar', COUNT(*) FROM dbo.Rezervasyonlar
UNION ALL SELECT N'Siparisler', COUNT(*) FROM dbo.Siparisler;

SELECT MasaNo, Kategori, Kapasite, Durum FROM dbo.Masalar ORDER BY MasaNo;
GO
