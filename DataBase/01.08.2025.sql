-- Örnek 1: KullaniciID = 1 (azer) için randevu ekleme
-- HekimID ve HizmetID'yi kendi veritabanýnýzdan doðru deðerlerle deðiþtirin.
EXEC sp_RandevuEkleGuncelle
    @RandevuID = NULL, 
    @KullaniciID = 10,
    @HekimID = 3, -- Örnek: Varsayýlan HekimID
    @HizmetID = 1, -- Örnek: Varsayýlan HizmetID
    @Tarih = '2025-11-20',
    @Saat = '10:00',
    @Durum = N'Beklemede';

	select*from dishekimleri
    select*from hastalar
	select*from Hizmetler
	select*from Randevular
	EXEC sp_RandevuEkleGuncelle
    @RandevuID = NULL, 
    @KullaniciID = 10,
    @HekimID = 2, -- Örnek: Kendi veritabanýnýzdaki geçerli bir HekimID'yi buraya yazýn.
    @HizmetID = 5, -- Örnek: Yeni eklediðiniz hizmetin HizmetID'sini buraya yazýn.
    @Tarih = '2025-07-16',
    @Saat = '12:30',
    @Durum = N'Onaylandý';
-- Örnek 2: KullaniciID = 2 (furki) için randevu ekleme
-- HekimID ve HizmetID'yi kendi veritabanýnýzdan doðru deðerlerle deðiþtirin.
EXEC sp_RandevuEkleGuncelle
    @RandevuID = NULL, 
    @KullaniciID = 10,
    @HekimID = 4, -- Örnek: Varsayýlan HekimID
    @HizmetID = 3, -- Örnek: Varsayýlan HizmetID
    @Tarih = '2026-08-05',
    @Saat = '13:30',
    @Durum = N'Onaylandý';

-- Örnek 3: KullaniciID = 3 (gorguc20) için randevu ekleme
-- HekimID ve HizmetID'yi kendi veritabanýnýzdan doðru deðerlerle deðiþtirin.
EXEC sp_RandevuEkleGuncelle
    @RandevuID = NULL, 
    @KullaniciID = 8,
    @HekimID = 2, -- Örnek: Varsayýlan HekimID
    @HizmetID = 1, -- Örnek: Varsayýlan HizmetID
    @Tarih = '2025-08-06',
    @Saat = '14:00',
    @Durum = N'Beklemede';
	select*from randevular
-- Örnek 4: KullaniciID = 6 (gorguc20) için randevu ekleme
-- HekimID ve HizmetID'yi kendi veritabanýnýzdan doðru deðerlerle deðiþtirin.
EXEC sp_RandevuEkleGuncelle
    @RandevuID = NULL, 
    @KullaniciID = 6,
    @HekimID = 1, -- Örnek: Varsayýlan HekimID
    @HizmetID = 1, -- Örnek: Varsayýlan HizmetID
    @Tarih = '2025-08-07',
    @Saat = '09:00',
    @Durum = N'Onaylandý';
	select*from DisHekimleri
	select*from kullanicilar
	select*from randevular
-- Örnek 5: KullaniciID = 8 (yamac20) için randevu ekleme
-- HekimID ve HizmetID'yi kendi veritabanýnýzdan doðru deðerlerle deðiþtirin.
EXEC sp_RandevuEkleGuncelle
    @RandevuID = NULL, 
    @KullaniciID = 8,
    @HekimID = 1, -- Örnek: Varsayýlan HekimID
    @HizmetID = 1, -- Örnek: Varsayýlan HizmetID
    @Tarih = '2025-08-07',
    @Saat = '16:00',
    @Durum = N'Beklemede';

CREATE PROCEDURE sp_RandevuListeleByHekim
    @HekimAd NVARCHAR(50)
AS
BEGIN
    BEGIN TRY
        SELECT *
        FROM Randevular R
        INNER JOIN DisHekimleri H ON R.HekimID = H.HekimID
        WHERE H.Ad + ' ' + H.Soyad = @HekimAd
    END TRY
    BEGIN CATCH
        PRINT 'Hata: ' + ERROR_MESSAGE();
    END CATCH
END


CREATE PROCEDURE sp_RandevuListeleFiltreli
    @HekimID INT,
    @Tarih DATE
AS
BEGIN
    BEGIN TRY
        SELECT R.RandevuID, K.Ad + ' ' + K.Soyad AS HastaAdSoyad, 
               D.Ad + ' ' + D.Soyad AS HekimAdSoyad,
               H.Ad AS HizmetAd,
               R.Tarih, R.Saat, R.Durum
        FROM Randevular R
        JOIN Kullanicilar K ON K.KullaniciID = R.KullaniciID
        JOIN DisHekimleri D ON D.HekimID = R.HekimID
        JOIN Hizmetler H ON H.HizmetID = R.HizmetID
        WHERE (@HekimID IS NULL OR R.HekimID = @HekimID)
          AND (@Tarih IS NULL OR R.Tarih = @Tarih)
    END TRY
    BEGIN CATCH
        PRINT 'Hata: ' + ERROR_MESSAGE();
    END CATCH
END

CREATE PROCEDURE sp_GecmisRandevular
AS
BEGIN
    BEGIN TRY
        SELECT 
            R.RandevuID,
            R.Tarih,
            R.Saat,
            R.Durum,
            H.AdSoyad AS HastaAdSoyad,
            D.Ad + ' ' + D.Soyad AS HekimAdSoyad,
            Hiz.Ad AS HizmetAdi
        FROM Randevular R
        INNER JOIN Hastalar H ON R.KullaniciID = H.KullaniciID
        INNER JOIN DisHekimleri D ON R.HekimID = D.HekimID
        INNER JOIN Hizmetler Hiz ON R.HizmetID = Hiz.HizmetID
        WHERE R.Tarih < CAST(GETDATE() AS DATE)
        ORDER BY R.Tarih DESC, R.Saat DESC;
    END TRY
    BEGIN CATCH
        PRINT 'Geçmiþ randevular getirilirken hata oluþtu: ' + ERROR_MESSAGE();
    END CATCH
END

CREATE PROCEDURE sp_CakisanRandevular
AS
BEGIN
    BEGIN TRY
        SELECT 
            R1.RandevuID,
            R1.Tarih,
            R1.Saat,
            D.Ad + ' ' + D.Soyad AS HekimAdSoyad,
            H.AdSoyad AS HastaAdSoyad,
            Hiz.Ad AS HizmetAdi
        FROM Randevular R1
        INNER JOIN (
            SELECT HekimID, Tarih, Saat
            FROM Randevular
            GROUP BY HekimID, Tarih, Saat
            HAVING COUNT(*) > 1
        ) AS R2
            ON R1.HekimID = R2.HekimID AND R1.Tarih = R2.Tarih AND R1.Saat = R2.Saat
        INNER JOIN DisHekimleri D ON R1.HekimID = D.HekimID
        INNER JOIN Hastalar H ON R1.KullaniciID = H.KullaniciID
        INNER JOIN Hizmetler Hiz ON R1.HizmetID = Hiz.HizmetID
        ORDER BY R1.Tarih DESC, R1.Saat;
    END TRY
    BEGIN CATCH
        PRINT 'Çakýþan randevular getirilirken hata oluþtu: ' + ERROR_MESSAGE();
    END CATCH
END




ALTER PROCEDURE sp_GecmisRandevular
AS
BEGIN
    BEGIN TRY
        -- Randevular tablosu, Kullanicilar tablosuna baðlandýðý için
        -- bu sorguda Hastalar yerine Kullanicilar tablosu kullanýlmalýdýr.
        SELECT 
            R.RandevuID,
            R.Tarih,
            R.Saat,
            R.Durum,
            K.KullaniciAdi AS HastaKullaniciAdi, -- Kullanicilar tablosundan kullanýcý adýný alýyoruz
            D.Ad + ' ' + D.Soyad AS HekimAdSoyad,
            Hiz.Ad AS HizmetAdi
        FROM Randevular R
        INNER JOIN Kullanicilar K ON R.KullaniciID = K.KullaniciID -- Hastalar yerine Kullanicilar tablosu kullanýldý
        INNER JOIN DisHekimleri D ON R.HekimID = D.HekimID
        INNER JOIN Hizmetler Hiz ON R.HizmetID = Hiz.HizmetID
        WHERE R.Tarih < CAST(GETDATE() AS DATE)
        ORDER BY R.Tarih DESC, R.Saat DESC;
    END TRY
    BEGIN CATCH
        PRINT 'Geçmiþ randevular getirilirken hata oluþtu: ' + ERROR_MESSAGE();
    END CATCH
END
SELECT HastaID, AdSoyad, KullaniciID FROM Hastalar;
select*from randevular
select*from OdemeKayitlari


-- sp_OdemeEkleGuncelle: Ödeme kaydý ekler veya günceller
ALTER PROCEDURE sp_OdemeEkleGuncelle
    @OdemeID INT,
    @RandevuID INT,
    @HastaID INT,
    @Tutar DECIMAL(10, 2),
    @OdemeDurumu NVARCHAR(20),
    @Tarih DATE,
    @Notlar NVARCHAR(250)
AS
BEGIN
    SET NOCOUNT ON; -- Bu, gereksiz satýr sayýlarýnýn döndürülmesini engeller

    BEGIN TRY
        -- RandevuID'ye göre zaten bir ödeme var mý kontrolü (eðer ayný randevuya birden fazla ödeme eklemek istemiyorsak)
        -- Eðer her randevuya birden fazla ödeme eklemek istiyorsanýz, bu kontrolü kaldýrýn.
        -- ÞU ANKÝ DURUMDA BU KISITLAMA YOK, BU SADECE LOGÝKSEL BÝR KONTROL
        IF EXISTS (SELECT 1 FROM OdemeKayitlari WHERE RandevuID = @RandevuID AND OdemeID != @OdemeID)
        BEGIN
            RAISERROR('Bu randevu için zaten bir ödeme kaydý bulunmaktadýr.', 16, 1);
            RETURN;
        END

        IF EXISTS (SELECT 1 FROM OdemeKayitlari WHERE OdemeID = @OdemeID)
        BEGIN
            UPDATE OdemeKayitlari
            SET RandevuID = @RandevuID,
                HastaID = @HastaID,
                Tutar = @Tutar,
                OdemeDurumu = @OdemeDurumu,
                Tarih = @Tarih,
                Notlar = @Notlar
            WHERE OdemeID = @OdemeID;

            -- PRINT yerine, C# tarafýnda da yakalanabilen THROW veya RAISERROR kullanýrýz.
            -- Ancak baþarýlý iþlemler için sadece C# tarafýndan mesaj gösterebiliriz.
        END
        ELSE
        BEGIN
            INSERT INTO OdemeKayitlari (RandevuID, HastaID, Tutar, OdemeDurumu, Tarih, Notlar)
            VALUES (@RandevuID, @HastaID, @Tutar, @OdemeDurumu, @Tarih, @Notlar);
        END
    END TRY
    BEGIN CATCH
        -- Hata oluþtuðunda bu mesajý C# uygulamasýna ilet
        DECLARE @ErrorMessage NVARCHAR(MAX) = ERROR_MESSAGE();
        DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrorState INT = ERROR_STATE();

        RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH
END
GO

-- sp_OdemeSil: Ödeme kaydýný siler
ALTER PROCEDURE sp_OdemeSil
    @OdemeID INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        DELETE FROM OdemeKayitlari WHERE OdemeID = @OdemeID;
    END TRY
    BEGIN CATCH
        -- Hata oluþtuðunda bu mesajý C# uygulamasýna ilet
        DECLARE @ErrorMessage NVARCHAR(MAX) = ERROR_MESSAGE();
        DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrorState INT = ERROR_STATE();

        RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH
END
GO

ALTER TABLE Randevular
ADD HastaID INT;

-- Eðer iliþkilendirmek istersen:
ALTER TABLE Randevular
ADD CONSTRAINT FK_Randevular_Hastalar FOREIGN KEY (HastaID) REFERENCES Hastalar(HastaID);


CREATE PROCEDURE sp_RandevuIptal
    @RandevuID INT
AS
BEGIN
    UPDATE Randevular
    SET Durum = 'Ýptal'
    WHERE RandevuID = @RandevuID;
END
GO
select*from Randevular
SELECT 
    r.RandevuID,
    r.KullaniciID AS HastaID,
    r.HizmetID,
    h.Fiyat AS Tutar,
    r.Tarih
FROM Randevular r
JOIN Hizmetler h ON r.HizmetID = h.HizmetID
ORDER BY r.RandevuID;
