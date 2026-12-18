# Restoran Rezervasyon ve Sipariş Otomasyonu

Restoran işletmelerindeki **masa durumu**, **müşteri kayıtları**, **rezervasyon takibi** ve **sipariş süreçlerini** ilişkisel veritabanı mimarisiyle yöneten **WinForms (C# / .NET Framework 4.7.2) + MSSQL** otomasyon projesi.

> **VTYS Final Projesi** — Tüm veritabanı işlemleri yalnızca **saklı prosedürler (Stored Procedure)** üzerinden yapılır. Uygulama tarafında (C# / arayüz) **hiçbir zaman ham SQL cümlesi yazılmaz**; `SqlCommand.CommandType` her zaman `CommandType.StoredProcedure` olarak ayarlanır.

---

## İçindekiler

- [Özellikler](#özellikler)
- [Ekran Görüntüleri](#ekran-görüntüleri)
- [Proje Planı ve Yapılan Adımlar](#proje-planı-ve-yapılan-adımlar)
- [Veritabanı Mimarisi](#veritabanı-mimarisi)
- [ER Diyagramı](#er-diyagramı)
- [View'lar (Görünümler)](#viewlar-görünümler)
- [Saklı Prosedürler](#saklı-prosedürler)
- [Trigger'lar](#triggerlar)
- [Index'ler](#indexler)
- [Özel Sorgular ve Raporlar](#özel-sorgular-ve-raporlar)
- [Arayüz Tasarımı](#arayüz-tasarımı)
- [İşlem Günlüğü](#işlem-günlüğü)
- [Kurulum ve Çalıştırma](#kurulum-ve-çalıştırma)
- [Klasör Yapısı](#klasör-yapısı)
- [Test Özeti](#test-özeti)
- [Commit Geçmişi](#commit-geçmişi)

---

## Özellikler

| Modül | Yapılan İşlemler |
|---|---|
| **Genel Bakış (Dashboard)** | Toplam ciro, rezervasyon, sipariş, dolu/toplam masa, müşteri ve ürün sayısı kartları; son 5 rezervasyon ve son 5 sipariş tablosu |
| **Masalar** | Ekleme, güncelleme, silme, listeleme, arama; masa durumu (`Boş` / `Rezerve`) rezervasyonlara göre otomatik güncellenir |
| **Müşteriler** | Ekleme, güncelleme, silme, listeleme, isim/telefona göre arama |
| **Rezervasyonlar** | Müşteri ve masa seçerek ekleme/güncelleme/silme, listeleme, arama; kapasite kontrolü; masa durumu trigger ile yönetilir |
| **Ürünler** | Menü ürünü ekleme, güncelleme, silme, listeleme, ad/kategoriye göre arama |
| **Siparişler** | Rezervasyona ürün ekleme, güncelleme, silme, listeleme, arama; **tahmini tutar** (adet × fiyat) anlık hesaplanır |
| **Raporlar** | 6 özel sorgu/rapor: en pahalı ürün, en çok ürün satın alan müşteri, müşteri harcama raporu, en popüler masa, en çok satan 5 ürün, kategori gelir raporu |
| **İşlem Günlüğü** | Sayfa açma, listeleme/yenileme, ekleme, güncelleme, silme, arama, rapor ve doğrulama uyarıları dahil tüm işlemler tarih-saat ile `islem_log.txt` dosyasına yazılır |

**Teknik öne çıkanlar**

- 5 ilişkili tablo, PK / FK / UNIQUE / CHECK kısıtları, `NVARCHAR` ile tam Türkçe karakter desteği
- **12 view (görünüm)** — tüm SELECT / listeleme / rapor / dashboard sorguları `vw_*` view'ları üzerinden çalışır
- 38 saklı prosedür (CRUD + seçim listeleri + arama + raporlar + dashboard)
- 3 trigger (otomatik masa durumu + iki `INSTEAD OF DELETE` silme koruması)
- 12 nonclustered index (arama ve birleştirme performansı için)
- Kullanıcı dostu, modern ve tutarlı arayüz: koyu lacivert kenar çubuğu, turuncu vurgu rengi, gömülü PNG ikonlar (`EmbeddedResource`), KPI kartları, biçimlendirilmiş `DataGridView`'ler, doğrulama ve anlaşılır Türkçe hata mesajları

---

## Ekran Görüntüleri

### Genel Bakış (Dashboard)

![Genel Bakış](docs/screenshots/01_genel_bakis.png)

### Masalar

![Masalar](docs/screenshots/02_masalar.png)

### Müşteriler

![Müşteriler](docs/screenshots/03_musteriler.png)

### Rezervasyonlar

![Rezervasyonlar](docs/screenshots/04_rezervasyonlar.png)

### Ürünler

![Ürünler](docs/screenshots/05_urunler.png)

### Siparişler

![Siparişler](docs/screenshots/06_siparisler.png)

### Raporlar

| Müşteri Harcama Raporu | En Çok Satan Ürünler (İlk 5) |
|---|---|
| ![Müşteri Harcama Raporu](docs/screenshots/08_rapor_musteri_harcama.png) | ![En Çok Satan Ürünler](docs/screenshots/09_rapor_en_cok_satanlar.png) |

| Kategori Gelir Raporu | Raporlar Sayfası |
|---|---|
| ![Kategori Gelir Raporu](docs/screenshots/10_rapor_kategori_gelir.png) | ![Raporlar](docs/screenshots/07_raporlar.png) |

---

## Proje Planı ve Yapılan Adımlar

1. **Gereksinim analizi ve mevcut projenin incelenmesi**
   - Mevcut 5 tablolu yapı (`Masalar`, `Musteriler`, `Rezervasyonlar`, `Urunler`, `Siparisler`) korundu.
   - Eski projede tespit edilen hatalar not edildi: trigger'ın `Masalar.Kategori` sütununu `'Rezerve'` yapması, kod içinde yanlış sunucu adı (`DESKTOP-MG1QQC9\SQLEXPRESS`) ve yanlış veritabanı adı (`RESTORANTOTOMASYONU`) yazılması, boş/sadece iskelet formlar, bağlantı dizesinin kod içinde gömülü olması, tutarsız FK veri tipleri.
2. **Veritabanının yeniden tasarlanması** (`database/01_sema.sql`)
   - `Masalar.Durum` sütunu eklendi; `Rezervasyonlar.RezervasyonTarihi` ve `Siparisler.SiparisTarihi` sütunları eklendi.
   - PK, FK, UNIQUE ve CHECK kısıtları, `NVARCHAR` metin tipleri, varsayılan değerler tanımlandı.
3. **Index'lerin eklenmesi** (`database/02_indexler.sql`)
   - Arama, birleştirme ve tarih sıralamalarını hızlandıran 12 nonclustered index oluşturuldu.
4. **View'ların (görünümlerin) hazırlanması** (`database/03_viewlar.sql`)
   - SELECT (listeleme, arama, birleştirme, rapor, dashboard) sorguları view olarak tanımlandı: 5 temel + 7 rapor/dashboard view'ı (toplam 12).
   - Saklı prosedürlerdeki tüm SELECT sorguları bu `dbo.vw_*` view'larına yönlendirildi; INSERT/UPDATE/DELETE tablolara yapılmaya devam eder.
5. **Saklı prosedürlerin yazılması** (`database/04_sakli_prosedurler.sql`)
   - Tüm tablolar için CRUD, seçim listesi, arama; raporlar ve dashboard özeti için toplam 38 prosedür.
   - Prosedür içlerinde iş kuralları ve anlaşılır Türkçe hata mesajları (`THROW`) eklendi.
6. **Trigger'ların yazılması** (`database/05_triggerlar.sql`)
   - Rezervasyon değişikliklerinde masa durumunu güncelleyen trigger ve silme koruması sağlayan `INSTEAD OF DELETE` trigger'ları.
7. **Örnek veriler** (`database/06_ornek_veriler.sql`)
   - 10 masa, 8 müşteri, 18 ürün, 12 rezervasyon ve 43 sipariş satırı; tamamı saklı prosedürler çağrılarak eklendi.
8. **Uygulama katmanları** (C#)
   - `Veritabani.cs` (yalnızca `CommandType.StoredProcedure`), `IslemGunlugu.cs`, `Tema.cs`, `IYenilenebilir.cs`, `YonetimFormBase.cs`.
9. **Formların geliştirilmesi**
   - `Form1` (kenar çubuğu + dashboard), `MasalarForm`, `MusterilerForm`, `RezervasyonlarForm`, `UrunlerForm`, `SiparislerForm`, `RaporlarForm`.
   - Eski boş `Müşteriler.*`, `Siparişler.*` dosyaları kaldırıldı; tüm dosya adları ASCII ve tutarlı hale getirildi.
10. **Test ve ekran görüntüleri**
    - Veritabanı test scripti ile tüm CRUD, trigger, kısıt, view ve rapor senaryoları doğrulandı.
    - Uygulama `--ekran-goruntusu <klasor>` modu ile 7 sayfa + 3 rapor ekran görüntüsü üretilerek `docs/screenshots/` altına eklendi.
11. **Dokümantasyon ve GitHub**
    - Bu README, ER diyagramı, `.gitignore`, tekrarlanabilir kurulum scriptleri ve commit'ler.
12. **SSMS veritabanı diyagramı** (`database/07_diyagram.sql`)
    - `ER Diyagrami`, SSMS'in `Veritabanı Diyagramları` altında `dbo.sysdiagrams` tablosunda saklanacak şekilde oluşturuldu; diyagram destek nesneleri ve diyagram tanımı kurulum script'ine eklendi.

### Eski projede düzeltilen hatalar

| Sorun (eski hali) | Çözüm (yeni hali) |
|---|---|
| Trigger `Masalar.Kategori` sütununu `'Rezerve'` yapıyordu | `Masalar.Durum` sütunu eklendi; trigger yalnızca `Durum` sütununu `Boş` / `Rezerve` olarak günceller, `Kategori` korunur |
| Bağlantı dizesi kod içinde sabit ve yanlış sunucu adıyla yazılıydı | Bağlantı dizesi `App.config` içinde `RestaurantDB` adıyla tutulur; yalnızca `Veritabani.cs` okur |
| Bir formda veritabanı adı `RESTORANTOTOMASYONU` olarak yanlış yazılmıştı | Tek doğru ad: `RESTAURANTOTOMASYONU` |
| Formların çoğu boş iskeletti, yalnızca `listele` butonu çalışıyordu | Tüm sayfalar için tam CRUD + arama + raporlar + dashboard geliştirildi |
| Müşteri ve sipariş dosyalarının adları Türkçe karakterliydi (`Müşteriler.cs`, `Siparişler.cs`) | `MusterilerForm.cs`, `SiparislerForm.cs` (ASCII adlar) |
| Silme işlemlerinde bağımlı kayıt kontrolü yoktu | `INSTEAD OF DELETE` trigger'ları + prosedür içi kontroller ile anlaşılır Türkçe uyarılar |
| Kapasite / kişi sayısı kontrolü yoktu | `sp_RezervasyonEkle` / `sp_RezervasyonGuncelle` içinde kapasite doğrulaması |
| Sade, temel arayüz | Modern tema, gömülü ikonlar, KPI kartları, durum çubuğu, biçimlendirilmiş tablolar |
| İşlem kaydı tutulmuyordu | `islem_log.txt` dosyasına tarih-saatli başarılı/hatalı kayıt |

---

## Veritabanı Mimarisi

Veritabanı adı: **`RESTAURANTOTOMASYONU`** — Collation: `Turkish_CI_AS` — SQL Server 2017 Express (`.\SQLEXPRESS`)

### Tablolar ve ilişkiler

| Tablo | Birincil Anahtar | Önemli Sütunlar / Kısıtlar | İlişki |
|---|---|---|---|
| **Masalar** | `MasaID` (IDENTITY) | `MasaNo` (int, UNIQUE, > 0), `Kategori` (nvarchar(50)), `Kapasite` (int, 1–50), `Durum` (nvarchar(20), varsayılan `Boş`, CHECK `Boş`/`Rezerve`) | 1 masa → N rezervasyon |
| **Musteriler** | `MusteriID` (IDENTITY) | `AdSoyad` (nvarchar(100), boş olamaz), `Telefon` (nvarchar(15), 10–15 karakter) | 1 müşteri → N rezervasyon |
| **Urunler** | `UrunID` (IDENTITY) | `UrunAdi` (nvarchar(100)), `Kategori` (nvarchar(50)), `Fiyat` (decimal(10,2), ≥ 0) | 1 ürün → N sipariş satırı |
| **Rezervasyonlar** | `RezervasyonID` (IDENTITY) | `MusteriID` (FK), `MasaID` (FK), `KisiSayisi` (int, > 0), `RezervasyonTarihi` (datetime, varsayılan `GETDATE()`) | 1 rezervasyon → N sipariş satırı |
| **Siparisler** | `SiparisID` (IDENTITY) | `RezervasyonID` (FK), `UrunID` (FK), `Adet` (int, > 0), `SiparisTarihi` (datetime, varsayılan `GETDATE()`) | Rezervasyon ile Ürün arasındaki N–N ilişkiyi çözer |

**İlişki özeti**

- `Musteriler (1) — (N) Rezervasyonlar (1) — (N) Siparisler (N) — (1) Urunler`
- `Masalar (1) — (N) Rezervasyonlar`

**3. Normal Form (3NF):** Her tablo tek bir varlığı temsil eder; sütunlar atomiktir (1NF), tüm nitelikler birincil anahtarın tamamına bağlıdır (2NF) ve geçişli bağımlılık yoktur (3NF). Örneğin sipariş satırında ürün adı/fiyatı tekrar edilmez, `UrunID` yabancı anahtarı ile `Urunler` tablosundan alınır; tutar `Adet × Fiyat` olarak sorgu anında hesaplanır.

### ER Diyagramı

![ER Diyagramı](docs/er_diyagrami.png)

Diyagram yalnızca görsel bir dosya değildir; SSMS'te **`RESTAURANTOTOMASYONU` → `Veritabanı Diyagramları` → `dbo.ER Diyagrami`** altında kayıtlıdır (`dbo.sysdiagrams` tablosunda saklanır):

![SSMS Veritabanı Diyagramı](docs/ssms_diyagrami.png)

- `database/07_diyagram.sql` diyagram destek nesnelerini (`sysdiagrams`, `sp_creatediagram` vb.) kurar ve `ER Diyagrami` kaydını aynı yerleşimle oluşturur.
- Kurulumdan sonra SSMS'te `Veritabanı Diyagramları` klasörüne sağ tıklayıp **Yenileme**'ye basın; `dbo.ER Diyagrami` görünür. Çift tıklayarak düzenleyebilir veya yeni diyagram ekleyebilirsiniz.

---

## View'lar (Görünümler)

Ödev şartı gereği **tüm SELECT sorguları view olarak hazırlanmıştır**. Toplam **12** view — tümü `database/03_viewlar.sql` içinde tanımlıdır. Saklı prosedürler listeleme, arama, seçim listesi, rapor ve dashboard sorgularını yalnızca bu `dbo.vw_*` view'larından yapar; `INSERT / UPDATE / DELETE` işlemleri tablolara gider.

### Temel listeleme ve birleştirme view'ları

| View | Kaynak | Kullanan prosedürler |
|---|---|---|
| `vw_Masalar` | `Masalar` | `sp_MasaListele`, `sp_MasaSecimListesi`, `sp_MasaAra`, `sp_MasaEkle/Guncelle/Sil` doğrulamaları |
| `vw_Musteriler` | `Musteriler` | `sp_MusteriListele`, `sp_MusteriSecimListesi`, `sp_MusteriAra`, `sp_MusteriEkle/Guncelle/Sil` doğrulamaları |
| `vw_Urunler` | `Urunler` | `sp_UrunListele`, `sp_UrunSecimListesi`, `sp_UrunAra`, `sp_UrunEkle/Guncelle/Sil` doğrulamaları |
| `vw_Rezervasyonlar` | `Rezervasyonlar` + `Musteriler` + `Masalar` | `sp_RezervasyonListele`, `sp_RezervasyonSecimListesi`, `sp_RezervasyonAra`, `sp_SonRezervasyonlar`, rezervasyon/müşteri doğrulamaları |
| `vw_Siparisler` | `Siparisler` + `Rezervasyonlar` + `Musteriler` + `Masalar` + `Urunler` (tutar = `Adet × Fiyat`) | `sp_SiparisListele`, `sp_SiparisAra`, `sp_SonSiparisler`, silme/güncelleme doğrulamaları |

### Rapor ve dashboard view'ları

| View | Açıklama | Kullanan prosedür |
|---|---|---|
| `vw_EnPahaliUrun` | Fiyatı en yüksek ürün (`TOP 1`) | `sp_EnPahaliUrun` |
| `vw_EnCokUrunSatinAlanMusteri` | En çok ürün satın alan müşteri (`TOP 1`) | `sp_EnCokUrunSatinAlanMusteri` |
| `vw_MusteriHarcamaRaporu` | Tüm müşteriler: rezervasyon sayısı, ürün adedi, toplam harcama | `sp_MusteriHarcamaRaporu` |
| `vw_EnPopulerMasa` | En çok rezervasyon alan masa (`TOP 1`) | `sp_EnPopulerMasa` |
| `vw_EnCokSatanUrunler` | Satılan adede göre ilk 5 ürün | `sp_EnCokSatanUrunler` |
| `vw_KategoriGelirRaporu` | Kategori bazında sipariş sayısı, adet ve gelir | `sp_KategoriGelirRaporu` |
| `vw_DashboardOzet` | Dashboard sayaçları ve toplam ciro (tek satır) | `sp_DashboardOzet` |

> View içinde `ORDER BY` yalnızca `TOP` ile birlikte kullanılabilir; sıralama gerektiren listelemelerde `ORDER BY` saklı prosedürde view'dan `SELECT` sonrası uygulanır.

---

## Saklı Prosedürler

Toplam **38** saklı prosedür — tümü `database/04_sakli_prosedurler.sql` içinde tanımlıdır. SELECT içeren prosedürler `database/03_viewlar.sql` içindeki view'ları kullanır.

### CRUD, listeleme, seçim ve arama prosedürleri

| Tablo | Prosedürler |
|---|---|
| **Masalar** | `sp_MasaListele`, `sp_MasaSecimListesi`, `sp_MasaAra`, `sp_MasaEkle`, `sp_MasaGuncelle`, `sp_MasaSil` |
| **Musteriler** | `sp_MusteriListele`, `sp_MusteriSecimListesi`, `sp_MusteriAra`, `sp_MusteriEkle`, `sp_MusteriGuncelle`, `sp_MusteriSil` |
| **Urunler** | `sp_UrunListele`, `sp_UrunSecimListesi`, `sp_UrunAra`, `sp_UrunEkle`, `sp_UrunGuncelle`, `sp_UrunSil` |
| **Rezervasyonlar** | `sp_RezervasyonListele`, `sp_RezervasyonSecimListesi`, `sp_RezervasyonAra`, `sp_RezervasyonEkle`, `sp_RezervasyonGuncelle`, `sp_RezervasyonSil` |
| **Siparisler** | `sp_SiparisListele`, `sp_SiparisAra`, `sp_SiparisEkle`, `sp_SiparisGuncelle`, `sp_SiparisSil` |

**Prosedür davranışları**

- `sp_*Ekle` → yeni kaydın ID'sini (`SCOPE_IDENTITY()`) `YeniID` olarak döndürür.
- `sp_*Guncelle` / `sp_*Sil` → `EtkilenenSatir` döndürür.
- Girdi doğrulamaları hem prosedür içinde (`THROW`) hem arayüzde yapılır: boş ad/kategori, geçersiz telefon (10–15 karakter), negatif fiyat, geçersiz adet/kişi sayısı, tekrar eden masa numarası, **masa kapasitesini aşan kişi sayısı**.
- Bağımlı kayıt varken silme engellenir: müşteri (rezervasyonu varsa), rezervasyon (siparişi varsa), masa (trigger), ürün (trigger).

### Rapor ve dashboard prosedürleri

| Amaç | Prosedür |
|---|---|
| En pahalı ürün | `sp_EnPahaliUrun` |
| En çok ürün satın alan müşteri | `sp_EnCokUrunSatinAlanMusteri` |
| Tüm müşterilerin harcama raporu | `sp_MusteriHarcamaRaporu` |
| En popüler masa | `sp_EnPopulerMasa` |
| En çok satan ilk 5 ürün | `sp_EnCokSatanUrunler` |
| Kategori bazında gelir | `sp_KategoriGelirRaporu` |
| Dashboard özet kartları | `sp_DashboardOzet` |
| Son 5 rezervasyon / sipariş | `sp_SonRezervasyonlar`, `sp_SonSiparisler` |

---

## Trigger'lar

| Trigger | Tablo / Olay | Görevi |
|---|---|---|
| `trg_Rezervasyon_MasaDurumu` | `Rezervasyonlar` — `AFTER INSERT, UPDATE, DELETE` | Etkilenen masayı `Masalar.Durum = 'Rezerve'` yapar; masada hiç rezervasyon kalmadıysa `'Boş'` durumuna döndürür. Rezervasyon başka masaya taşındıysa hem eski hem yeni masa güncellenir. `Kategori` sütununa dokunmaz. |
| `trg_Masalar_InsteadOfDelete` | `Masalar` — `INSTEAD OF DELETE` | Masaya ait rezervasyon varsa silmeyi engeller ve anlaşılır bir hata (`THROW 50050`) fırlatır; yoksa silme işlemini gerçekleştirir. |
| `trg_Urunler_InsteadOfDelete` | `Urunler` — `INSTEAD OF DELETE` | Ürüne ait sipariş satırı varsa silmeyi engeller (`THROW 50051`); yoksa siler. |

---

## Index'ler

Primary key'lerin (clustered) yanı sıra her tabloda arama/birleştirme için nonclustered index'ler bulunur:

| Tablo | Index'ler |
|---|---|
| **Masalar** | `UQ_Masalar_MasaNo` (UNIQUE), `IX_Masalar_Kategori` |
| **Musteriler** | `IX_Musteriler_Telefon`, `IX_Musteriler_AdSoyad` |
| **Urunler** | `IX_Urunler_UrunAdi`, `IX_Urunler_Kategori` |
| **Rezervasyonlar** | `IX_Rezervasyonlar_MusteriID`, `IX_Rezervasyonlar_MasaID`, `IX_Rezervasyonlar_Tarih` (DESC) |
| **Siparisler** | `IX_Siparisler_RezervasyonID`, `IX_Siparisler_UrunID`, `IX_Siparisler_Tarih` (DESC) |

---

## Özel Sorgular ve Raporlar

Raporlar sayfasında butonlarla çalıştırılan 6 özel sorgu ve örnek veri seti üzerindeki sonuçları:

| Rapor | Prosedür | Örnek Sonuç (örnek veri seti) |
|---|---|---|
| **En Pahalı Ürün** | `sp_EnPahaliUrun` | Karışık Izgara — Kebap & Izgara — **480,00 TL** |
| **En Çok Ürün Satın Alan Müşteri** | `sp_EnCokUrunSatinAlanMusteri` | Ahmet Çelik — 19 ürün — **3.075,00 TL** |
| **Müşteri Harcama Raporu** | `sp_MusteriHarcamaRaporu` | 8 müşterinin rezervasyon sayısı, ürün adedi ve toplam harcaması (en yüksek: Ahmet Çelik 3.075,00 TL) |
| **En Popüler Masa** | `sp_EnPopulerMasa` | Masa 8 (Bahçe) — 2 rezervasyon — 14 kişi |
| **En Çok Satan Ürünler (İlk 5)** | `sp_EnCokSatanUrunler` | Mercimek Çorbası (10 adet), Limonata (7), Ayran (7), Adana Kebap (6), Sezar Salata (6) |
| **Kategori Gelir Raporu** | `sp_KategoriGelirRaporu` | Kebap & Izgara 3.840,00 TL, Ana Yemek 1.500,00 TL, Tatlı 1.430,00 TL, … |

**Örnek veri özeti:** 8 müşteri • 10 masa (7 dolu / 3 boş) • 18 ürün • 12 rezervasyon • 43 sipariş satırı • **Toplam ciro: 10.825,00 TL**

---

## Arayüz Tasarımı

- **Ana form (`Form1`)**: Sol tarafta koyu lacivert (`#0F172A`) kenar çubuğu, uygulama logosu (`Icons/logo.png`) ve 7 menü butonu; sağda içerik alanı. Sayfalar içerik alanına gömülü olarak (`TopLevel = false`, `Dock = Fill`) açılır, menüden geçişte veriler otomatik yenilenir (`IYenilenebilir` arayüzü).
- **Ortak yönetim formu iskeleti (`YonetimFormBase`)**: Sol beyaz kartta etiketli giriş alanları ve **Kaydet / Güncelle / Sil / Temizle** butonları; sağ beyaz kartta başlık, arama kutusu (**Ara / Yenile**) ve `DataGridView`. Listede bir satıra tıklanınca kayıt forma doldurulur. Alt satırda durum mesajı.
- **Tema (`Tema.cs`)**: Renk paleti (`#F1F5F9` arka plan, `#EA580C` turuncu vurgu, `#16A34A` başarı, `#DC2626` tehlike, `#2563EB` bilgi), Segoe UI yazı tipleri, buton/grid/input stilleri, gömülü PNG ikonlar.
- **İkonlar**: `Icons/` klasöründeki 9 PNG ikon projeye `EmbeddedResource` olarak gömülüdür ve çalışma zamanında `Tema.Ikon("ad")` ile yüklenir.
- **Geri bildirim**: Başarılı işlemlerde bilgi mesajı + yeşil durum yazısı; hatalı/eksik girişlerde uyarı mesajı + kırmızı durum yazısı; silme öncesi onay sorusu.
- **Bağlantı katmanı (`Veritabani.cs`)**: `TabloGetir`, `TekDegerGetir`, `Param`, `ParaParam` yardımcıları. Her komut `CommandType.StoredProcedure` kullanır; bağlantı dizesi `App.config` içindeki `RestaurantDB` değerinden okunur.

---

## İşlem Günlüğü

Uygulamada yapılan **tüm işlemler** — sayfa açma, listeleme/yenileme, ekleme, güncelleme, silme, arama, rapor çalıştırma ve form doğrulama uyarıları (eksik/hatalı giriş, kayıt seçilmedi) — çalışma zamanında uygulama klasöründeki **`islem_log.txt`** dosyasına eklenir (çıktı klasörü: `RestaurantOtomasyonu/bin/Debug/islem_log.txt`; `.gitignore` ile hariç tutulur).

Biçim:

```text
[TARİH SAAT] [BAŞARILI|HATA] İşlem Adı | Detay
```

Gerçek günlükten örnek satırlar:

```text
[2026-12-18 13:24:29] [BAŞARILI] Genel Bakış | Dashboard verileri yüklendi (özet kartları, son rezervasyonlar ve son siparişler).
[2026-12-18 13:24:29] [BAŞARILI] Sayfa Açma | dashboard
[2026-12-18 13:24:30] [BAŞARILI] Masa Listeleme | 10 kayıt listelendi.
[2026-12-18 13:24:30] [BAŞARILI] Sayfa Açma | masalar
[2026-12-18 13:24:33] [BAŞARILI] Rapor | En Pahalı Ürün (sp_EnPahaliUrun) • 1 satır
```

Ekleme, güncelleme, silme, arama ve doğrulama uyarılarının günlüğe yansıması:

```text
[2026-12-18 12:25:10] [BAŞARILI] Müşteri Ekleme | Müşteri başarıyla eklendi: Deniz Yıldız (Kayıt ID: 9).
[2026-12-18 12:25:42] [BAŞARILI] Rezervasyon Ekleme | Rezervasyon başarıyla oluşturuldu (Rezervasyon No: 13). Masa durumu "Rezerve" olarak güncellendi.
[2026-12-18 12:26:05] [HATA] Masa Silme | Bu masaya ait rezervasyon kayıtları bulunduğu için masa silinemez. Önce ilgili rezervasyonları silin.
[2026-12-18 12:26:20] [HATA] Müşteri Ekleme | Telefon numarası 10 ile 15 karakter arasında olmalıdır.
```

---

## Kurulum ve Çalıştırma

### Gereksinimler

- Windows 10/11
- **Visual Studio 2022 veya üzeri** (".NET masaüstü geliştirme" iş yükü) — proje **.NET Framework 4.7.2** hedefler
- **SQL Server Express** (varsayılan örnek adı `.\SQLEXPRESS`) veya tam sürüm SQL Server
- Windows kimlik doğrulaması (`Integrated Security=True`)

### 1) Depoyu klonlayın

```bash
git clone https://github.com/haticeww/Restaurant-Otomasyonu.git
cd Restaurant-Otomasyonu
```

### 2) Veritabanını oluşturun

`database/restaurant_veritabani.sql` dosyası 01–07 scriptlerinin birleştirilmiş halidir; veritabanını **silip sıfırdan kurar**, tablo/index/view/saklı prosedür/trigger'ları oluşturur, örnek verileri ekler ve SSMS'te görünen `ER Diyagrami` kaydını oluşturur.

- **SSMS ile:** `database/restaurant_veritabani.sql` dosyasını açıp çalıştırın (F5).
- **sqlcmd ile:**

```powershell
sqlcmd -S .\SQLEXPRESS -E -f 65001 -b -i database\restaurant_veritabani.sql
```

> Tek tek çalıştırmak isterseniz sıra: `01_sema.sql` → `02_indexler.sql` → `03_viewlar.sql` → `04_sakli_prosedurler.sql` → `05_triggerlar.sql` → `06_ornek_veriler.sql` → `07_diyagram.sql`. Scriptler `GO` ile ayrılmıştır; SSMS'de tek seferde çalıştırılabilir, `sqlcmd` ile çalıştırırken dosya bazında ilerleyin.
>
> Yalnızca diyagramı eklemek isterseniz (verileri silmeden) `07_diyagram.sql` dosyasını çalıştırmanız yeterlidir; script diyagram destek nesnelerini yoksa kurar ve `ER Diyagrami` kaydını oluşturur.

### 3) Bağlantı dizesini kontrol edin

`RestaurantOtomasyonu/App.config`:

```xml
<connectionStrings>
  <add name="RestaurantDB"
       connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=RESTAURANTOTOMASYONU;Integrated Security=True;MultipleActiveResultSets=False;"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

SQL Server örnek adınız farklıysa (ör. `(localdb)\MSSQLLocalDB`, `SUNUCUADI`) yalnızca `Data Source` değerini güncelleyin.

### 4) Projeyi açın ve çalıştırın

- Visual Studio: `RestaurantOtomasyonu.slnx` (veya `RestaurantOtomasyonu/RestaurantOtomasyonu.csproj`) dosyasını açın, **F5** ile çalıştırın.
- Komut satırından derleme:

```powershell
msbuild RestaurantOtomasyonu.slnx /p:Configuration=Debug
```

- Derlenen uygulama: `RestaurantOtomasyonu/bin/Debug/RestaurantOtomasyonu.exe`

Uygulama açıldığında **Genel Bakış** sayfası gelir; sol menüden diğer sayfalara geçebilirsiniz.

### Ekran görüntülerini yeniden üretme (isteğe bağlı)

```powershell
RestaurantOtomasyonu.exe --ekran-goruntusu "docs\screenshots"
```

Bu yardımcı mod tüm sayfaları ve raporları sırayla açar, `DrawToBitmap` ile PNG ekran görüntülerini kaydeder ve çıkar.

---

## Klasör Yapısı

```text
Restaurant-Otomasyonu/
├── README.md                         # Bu doküman
├── .gitignore                        # bin/, obj/, .vs/, islem_log.txt vb.
├── RestaurantOtomasyonu.slnx         # Visual Studio çözüm dosyası
├── database/
│   ├── 01_sema.sql                   # Veritabanı + 5 tablo (PK, FK, CHECK, UNIQUE)
│   ├── 02_indexler.sql               # 12 nonclustered index
│   ├── 03_viewlar.sql                # 12 view (tüm SELECT sorguları)
│   ├── 04_sakli_prosedurler.sql      # 38 saklı prosedür
│   ├── 05_triggerlar.sql             # 3 trigger
│   ├── 06_ornek_veriler.sql          # Örnek veriler (10 masa, 8 müşteri, 18 ürün, 12 rezervasyon, 43 sipariş)
│   ├── 07_diyagram.sql               # SSMS Veritabanı Diyagramı: ER Diyagrami (sysdiagrams + destek nesneleri)
│   └── restaurant_veritabani.sql     # Hepsini tek seferde kuran birleşik script (01–07)
├── docs/
│   ├── er_diyagrami.png              # ER diyagramı
│   ├── ssms_diyagrami.png            # SSMS'te Veritabanı Diyagramları altında kayıtlı diyagram
│   └── screenshots/                  # Uygulama ekran görüntüleri (10 PNG)
└── RestaurantOtomasyonu/
    ├── RestaurantOtomasyonu.csproj
    ├── App.config                    # RestaurantDB bağlantı dizesi
    ├── Program.cs                    # Giriş noktası + ekran görüntüsü yardımcı modu
    ├── Form1.cs / Form1.Designer.cs  # Ana form: kenar çubuğu + dashboard
    ├── Veritabani.cs                 # Yalnızca CommandType.StoredProcedure erişimi
    ├── IslemGunlugu.cs               # islem_log.txt yazıcısı
    ├── Tema.cs                       # Renkler, yazı tipleri, stiller, gömülü ikonlar
    ├── IYenilenebilir.cs             # Sayfa yenileme arayüzü
    ├── YonetimFormBase.cs            # Ortak CRUD form iskeleti ve yardımcıları
    ├── MasalarForm.cs                # Masalar sayfası
    ├── MusterilerForm.cs             # Müşteriler sayfası
    ├── RezervasyonlarForm.cs         # Rezervasyonlar sayfası
    ├── UrunlerForm.cs                # Ürünler sayfası
    ├── SiparislerForm.cs             # Siparişler sayfası (tahmini tutar)
    ├── RaporlarForm.cs               # Raporlar sayfası (6 özel sorgu)
    ├── Icons/                        # 9 gömülü PNG ikon
    └── Properties/                   # AssemblyInfo, Resources, Settings
```

---

## Test Özeti

### Veritabanı testleri (SQL)

| Test | Sonuç |
|---|---|
| Trigger — rezervasyon ekleme → masa `Durum` `Rezerve` olur | ✅ Başarılı |
| Trigger — rezervasyon başka masaya güncellenince eski masa `Boş`, yeni masa `Rezerve` olur | ✅ Başarılı |
| Trigger — rezervasyon silinince (başka rezervasyon yoksa) masa `Boş` olur | ✅ Başarılı |
| `sp_MasaSil` — rezervasyonu olan masa → `trg_Masalar_InsteadOfDelete` engelledi | ✅ Beklenen hata |
| `sp_UrunSil` — siparişi olan ürün → `trg_Urunler_InsteadOfDelete` engelledi | ✅ Beklenen hata |
| `sp_MusteriSil` — rezervasyonu olan müşteri → engellendi | ✅ Beklenen hata |
| `sp_RezervasyonSil` — siparişi olan rezervasyon → engellendi | ✅ Beklenen hata |
| `sp_RezervasyonEkle` — kapasite aşımı (Masa 3, 5 kişi / kapasite 2) → engellendi | ✅ Beklenen hata |
| `sp_MasaEkle` — tekrar eden masa numarası → engellendi | ✅ Beklenen hata |
| Tam CRUD zinciri (müşteri → masa → ürün → rezervasyon → sipariş; ekleme, güncelleme, silme) | ✅ Başarılı (transaction içinde test edilip geri alındı) |
| 12 view'ın varlığı ve beklenen satır sayıları (10 / 8 / 18 / 12 / 43; raporlar 1, 8, 1, 5, 1, 8, 1) | ✅ Başarılı |
| View içeren tüm SELECT / arama / rapor / dashboard prosedürleri | ✅ Beklenen sonuçlar |
| Trigger + view birlikte — rezervasyon ekleme/silme sonrası `vw_Masalar` durum güncellemesi | ✅ Başarılı |
| Arama prosedürleri (`sp_MasaAra`, `sp_MusteriAra`, `sp_UrunAra`, `sp_RezervasyonAra`, `sp_SiparisAra`) | ✅ Sonuç döndürdü |
| Tüm rapor ve dashboard prosedürleri | ✅ Beklenen sonuçlar |
| SSMS veritabanı diyagramı — `dbo.sysdiagrams` içinde `ER Diyagrami` kaydı, 5 tablo ve ilişkileriyle açılıyor | ✅ Başarılı |

### Uygulama testleri

| Test | Sonuç |
|---|---|
| Visual Studio 18 MSBuild ile derleme (Debug) | ✅ Hatasız |
| `--ekran-goruntusu` ile 7 sayfa + 3 raporun açılması (tüm formların `VerileriYenile`, combo doldurma, rapor çağrıları) | ✅ Hatasız, 10 ekran görüntüsü |
| ComboBox'ların saklı prosedürlerle dolması (`sp_MusteriSecimListesi`, `sp_MasaSecimListesi`, `sp_RezervasyonSecimListesi`, `sp_UrunSecimListesi`) | ✅ |
| Dashboard kartları ve son kayıt tabloları | ✅ |
| C# tarafında ham SQL olmaması — yalnızca `CommandType.StoredProcedure` | ✅ (`Veritabani.cs`) |
| İşlem günlüğü yazımı (`islem_log.txt` — sayfa açma, listeleme, ekleme/güncelleme/silme, arama, rapor, doğrulama uyarıları) | ✅ |

### Veritabanı nesne sayıları

| Nesne | Adet |
|---|---|
| Kullanıcı tablosu | 5 |
| View (görünüm) | 12 |
| Saklı prosedür | 38 |
| Trigger | 3 |
| Nonclustered index (UNIQUE dahil) | 12 |
| Primary key (clustered) | 5 |

---

## Commit Geçmişi

Proje, her biri farklı bir günde yapılan commit'lerle GitHub'a yüklenmiştir:

| Tarih | Commit | Açıklama |
|---|---|---|
| 11.12.2026 | `b54fbc0` | İlk proje dosyaları (Add files via upload) |
| 16.12.2026 | `43002d7` | Veritabanı SP, index ve trigger eklendi |
| 18.12.2026 | bu commit | Proje tamamlandı: WinForms arayüzü, tüm CRUD formları, raporlar, trigger/index düzeltmeleri, örnek veriler, ER diyagramı, ekran görüntüleri, SELECT view'ları ve README |

---

## Kullanılan Teknolojiler

`C#` • `.NET Framework 4.7.2` • `Windows Forms` • `MSSQL / T-SQL` • `ADO.NET (SqlClient)` • `System.Configuration` • `GDI+ (System.Drawing)`

## Bağlantı

**GitHub:** [haticeww/Restaurant-Otomasyonu](https://github.com/haticeww/Restaurant-Otomasyonu)
