/* ============================================================
   Restoran Rezervasyon ve Sipariş Otomasyonu
   04 - TRIGGER'LAR
   ============================================================
   1) trg_Rezervasyon_MasaDurumu
      Rezervasyon eklenince / güncellenince / silinince ilgili masanın
      Durum sütununu otomatik olarak 'Rezerve' veya 'Boş' yapar.
      (Eski tasarımdaki "Kategori'yi Rezerve yapma" hatası düzeltildi.)
   2) trg_Masalar_InsteadOfDelete (INSTEAD OF DELETE)
      Rezervasyonu olan bir masanın silinmesini engeller.
   3) trg_Urunler_InsteadOfDelete (INSTEAD OF DELETE)
      Siparişi olan bir ürünün silinmesini engeller.
   ============================================================ */

USE [RESTAURANTOTOMASYONU];
GO

CREATE OR ALTER TRIGGER dbo.trg_Rezervasyon_MasaDurumu
ON dbo.Rezervasyonlar
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH EtkilenenMasalar AS
    (
        SELECT MasaID FROM inserted
        UNION
        SELECT MasaID FROM deleted
    )
    UPDATE m
    SET m.Durum = CASE
                      WHEN EXISTS (SELECT 1 FROM dbo.Rezervasyonlar r WHERE r.MasaID = m.MasaID)
                          THEN N'Rezerve'
                      ELSE N'Boş'
                  END
    FROM dbo.Masalar m
    INNER JOIN EtkilenenMasalar e ON e.MasaID = m.MasaID;
END;
GO

CREATE OR ALTER TRIGGER dbo.trg_Masalar_InsteadOfDelete
ON dbo.Masalar
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM dbo.Rezervasyonlar r
        INNER JOIN deleted d ON d.MasaID = r.MasaID
    )
    BEGIN
        THROW 50050, N'Bu masaya ait rezervasyon kayıtları bulunduğu için masa silinemez. Önce ilgili rezervasyonları silin.', 1;
    END

    DELETE m
    FROM dbo.Masalar m
    INNER JOIN deleted d ON d.MasaID = m.MasaID;
END;
GO

CREATE OR ALTER TRIGGER dbo.trg_Urunler_InsteadOfDelete
ON dbo.Urunler
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM dbo.Siparisler s
        INNER JOIN deleted d ON d.UrunID = s.UrunID
    )
    BEGIN
        THROW 50051, N'Bu ürüne ait sipariş kayıtları bulunduğu için ürün silinemez. Önce ilgili siparişleri silin.', 1;
    END

    DELETE u
    FROM dbo.Urunler u
    INNER JOIN deleted d ON d.UrunID = u.UrunID;
END;
GO
