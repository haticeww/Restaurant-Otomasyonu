# Restoran Rezervasyon ve Sipariş Otomasyonu

Restoran işletmelerindeki masa durumu, müşteri kayıtları, rezervasyon takibi ve sipariş süreçlerini ilişkisel veritabanı mimarisiyle yöneten otomasyon projesi.

## Veritabanı Mimarisi (MSSQL)
- **Tablolar:** `Masalar`, `Musteriler`, `Rezervasyonlar`, `Urunler`, `Siparisler`
- **Stored Procedures:** Müşteri ve rezervasyon CRUD işlemleri + `sp_EnPopulerMasa` ve `sp_MusteriHarcamaRaporu`
- **Trigger:** `trg_RezervasyonSonrasiMasaDurumu` (Rezervasyon eklendiğinde ilgili masanın durumunu otomatik günceller)
- **Index:** `IX_Musteriler_Telefon` (Telefon numarasına göre hızlı müşteri araması sağlar)

## Proje Klasör Yapısı
- `/database`: Veritabanı kurulum ve nesne scriptleri
- `/docs`: ER Diyagramı ve proje görselleri

