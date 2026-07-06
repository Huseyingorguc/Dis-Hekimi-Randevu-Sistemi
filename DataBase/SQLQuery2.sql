ALTER PROCEDURE sp_KullaniciEkleGuncelle
    @KullaniciID INT,
    @Ad NVARCHAR(50),
    @Soyad NVARCHAR(50),
    @Email NVARCHAR(100),
    @Sifre NVARCHAR(100),
    @Rol NVARCHAR(20),
    @KullaniciAdi NVARCHAR(50)
AS
BEGIN
    BEGIN TRY
        -- E-posta eþsiz mi kontrolü
        IF EXISTS (
            SELECT 1 FROM Kullanicilar 
            WHERE Email = @Email AND KullaniciID != @KullaniciID
        )
        BEGIN
            RAISERROR('Bu email adresi zaten baþka bir kullanýcýya ait.', 16, 1);
            RETURN;
        END

        -- Kullanýcý ID varsa güncelleme, yoksa ekleme
        IF EXISTS (SELECT 1 FROM Kullanicilar WHERE KullaniciID = @KullaniciID)
        BEGIN
            UPDATE Kullanicilar
            SET Ad = @Ad,
                Soyad = @Soyad,
                Email = @Email,
                Sifre = @Sifre,
                Rol = @Rol,
                KullaniciAdi = @KullaniciAdi
            WHERE KullaniciID = @KullaniciID;

            PRINT 'Kullanýcý güncellendi.'
        END
        ELSE
        BEGIN
            INSERT INTO Kullanicilar (Ad, Soyad, Email, Sifre, Rol, KullaniciAdi)
            VALUES (@Ad, @Soyad, @Email, @Sifre, @Rol, @KullaniciAdi);

            PRINT 'Kullanýcý eklendi.'
        END
    END TRY
    BEGIN CATCH
        PRINT 'Hata: ' + ERROR_MESSAGE();
    END CATCH
END


-- Silme
CREATE PROCEDURE sp_KullaniciSil
    @KullaniciID INT
AS
BEGIN
    BEGIN TRY
        DELETE FROM Kullanicilar WHERE KullaniciID = @KullaniciID;
        PRINT 'Kullanýcý silindi.'
    END TRY
    BEGIN CATCH
        PRINT 'Hata: ' + ERROR_MESSAGE();
    END CATCH
END

-- Listele
CREATE PROCEDURE sp_KullaniciListele
AS
BEGIN
    BEGIN TRY
        SELECT * FROM Kullanicilar;
    END TRY
    BEGIN CATCH
        PRINT 'Hata: ' + ERROR_MESSAGE();
    END CATCH
END

-- 2. Hastalar
ALTER PROCEDURE sp_HastaEkleGuncelle
    @HastaID INT,
    @KullaniciID INT,
    @TCNo NVARCHAR(11),
    @DogumTarihi DATE,
    @Telefon NVARCHAR(20),
    @Adres NVARCHAR(250),
    @AdSoyad NVARCHAR(100),
    @Email NVARCHAR(50)
AS
BEGIN
    BEGIN TRY
        -- Yalnýzca "Hasta" rolündeki kullanýcýlar için iþlem yapýlabilir
        IF EXISTS (
            SELECT 1 FROM Kullanicilar WHERE KullaniciID = @KullaniciID AND Rol != 'Hasta'
        )
        BEGIN
            RAISERROR('Sadece "Hasta" rolündeki kullanýcýya hasta bilgisi girilebilir.', 16, 1);
            RETURN;
        END

        -- Güncelleme mi, ekleme mi kontrolü
        IF EXISTS (SELECT 1 FROM Hastalar WHERE HastaID = @HastaID)
        BEGIN
            UPDATE Hastalar
            SET KullaniciID = @KullaniciID,
                TCNo = @TCNo,
                DogumTarihi = @DogumTarihi,
                Telefon = @Telefon,
                Adres = @Adres,
                AdSoyad = @AdSoyad,
                Email = @Email
            WHERE HastaID = @HastaID;

            PRINT 'Hasta güncellendi.'
        END
        ELSE
        BEGIN
            INSERT INTO Hastalar (KullaniciID, TCNo, DogumTarihi, Telefon, Adres, AdSoyad, Email)
            VALUES (@KullaniciID, @TCNo, @DogumTarihi, @Telefon, @Adres, @AdSoyad, @Email);

            PRINT 'Hasta eklendi.'
        END
    END TRY
    BEGIN CATCH
        PRINT 'Hata: ' + ERROR_MESSAGE();
    END CATCH
END


-- Silme
CREATE PROCEDURE sp_HastaSil
    @HastaID INT
AS
BEGIN
    BEGIN TRY
        DELETE FROM Hastalar WHERE HastaID = @HastaID;
        PRINT 'Hasta silindi.'
    END TRY
    BEGIN CATCH
        PRINT 'Hata: ' + ERROR_MESSAGE();
    END CATCH
END

-- Listele
CREATE PROCEDURE sp_HastaListele
AS
BEGIN
    BEGIN TRY
        SELECT * FROM Hastalar;
    END TRY
    BEGIN CATCH
        PRINT 'Hata: ' + ERROR_MESSAGE();
    END CATCH
END
--3 Randevular
ALTER PROCEDURE sp_RandevuEkleGuncelle
    @RandevuID INT,
    @KullaniciID INT,
    @HekimID INT,
    @HizmetID INT,
    @Tarih DATE,
    @Saat TIME,
    @Durum NVARCHAR(20)
AS
BEGIN
    BEGIN TRY
        -- ÇAKIÞMA KONTROLÜ
        IF EXISTS (
            SELECT 1 FROM Randevular
            WHERE HekimID = @HekimID
              AND Tarih = @Tarih
              AND Saat = @Saat
              AND RandevuID != @RandevuID
        )
        BEGIN
            RAISERROR('Seçilen saat bu hekim için zaten dolu.', 16, 1);
            RETURN;
        END

        -- GÜNCELLEME veya EKLEME
        IF EXISTS (SELECT 1 FROM Randevular WHERE RandevuID = @RandevuID)
        BEGIN
            UPDATE Randevular
            SET KullaniciID = @KullaniciID,
                HekimID = @HekimID,
                HizmetID = @HizmetID,
                Tarih = @Tarih,
                Saat = @Saat,
                Durum = @Durum
            WHERE RandevuID = @RandevuID;

            PRINT 'Randevu baþarýyla güncellendi.';
        END
        ELSE
        BEGIN
            INSERT INTO Randevular (KullaniciID, HekimID, HizmetID, Tarih, Saat, Durum)
            VALUES (@KullaniciID, @HekimID, @HizmetID, @Tarih, @Saat, @Durum);

            PRINT 'Yeni randevu baþarýyla eklendi.';
        END
    END TRY
    BEGIN CATCH
        PRINT 'Hata oluþtu: ' + ERROR_MESSAGE();
    END CATCH
END
GO


CREATE PROCEDURE sp_RandevuSil
    @RandevuID INT
AS
BEGIN
    BEGIN TRY
        DELETE FROM Randevular WHERE RandevuID = @RandevuID;
        PRINT 'Randevu baþarýyla silindi.';
    END TRY
    BEGIN CATCH
        PRINT 'Silme iþleminde hata oluþtu: ' + ERROR_MESSAGE();
    END CATCH
END
GO

	CREATE PROCEDURE sp_RandevuListele
	AS
	BEGIN
		BEGIN TRY
			SELECT * FROM Randevular;
		END TRY
		BEGIN CATCH
			PRINT 'Listeleme iþleminde hata oluþtu: ' + ERROR_MESSAGE();
		END CATCH
	END
	GO
--4 dis hekimi
ALTER PROCEDURE sp_DisHekimiEkleGuncelle
    @HekimID INT,
    @KullaniciID INT,
    @Ad NVARCHAR(50),
    @Soyad NVARCHAR(50),
    @Uzmanlik NVARCHAR(100),
    @Email NVARCHAR(100),
    @Telefon NVARCHAR(20)
AS
BEGIN
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM DisHekimleri WHERE HekimID = @HekimID)
        BEGIN
            UPDATE DisHekimleri
            SET Ad = @Ad,
                Soyad = @Soyad,
                Uzmanlik = @Uzmanlik,
                Email = @Email,
                Telefon = @Telefon,
                KullaniciID = @KullaniciID
            WHERE HekimID = @HekimID;

            PRINT 'Diþ hekimi bilgileri baþarýyla güncellendi.';
        END
        ELSE
        BEGIN
            INSERT INTO DisHekimleri (KullaniciID, Ad, Soyad, Uzmanlik, Email, Telefon)
            VALUES (@KullaniciID, @Ad, @Soyad, @Uzmanlik, @Email, @Telefon);

            PRINT 'Yeni diþ hekimi baþarýyla eklendi.';
        END  
    END TRY
    BEGIN CATCH
        PRINT 'Hata oluþtu: ' + ERROR_MESSAGE();
    END CATCH
END

select*from DisHekimleri
CREATE PROCEDURE sp_DisHekimiSil
    @HekimID INT
AS
BEGIN
    BEGIN TRY
        DELETE FROM DisHekimleri WHERE HekimID = @HekimID;
        PRINT 'Diþ hekimi baþarýyla silindi.';
    END TRY
    BEGIN CATCH
        PRINT 'Silme iþleminde hata oluþtu: ' + ERROR_MESSAGE();
    END CATCH
END
GO

CREATE PROCEDURE sp_DisHekimiListele
AS
BEGIN
    BEGIN TRY
        SELECT * FROM DisHekimleri;
    END TRY
    BEGIN CATCH
        PRINT 'Listeleme iþleminde hata oluþtu: ' + ERROR_MESSAGE();
    END CATCH
END
GO

--5 hizmetler 
CREATE PROCEDURE sp_HizmetEkleGuncelle
    @HizmetID INT,
    @Ad NVARCHAR(100),
    @Aciklama NVARCHAR(250),
    @SureDakika INT,
    @Fiyat DECIMAL(10,2)
AS
BEGIN
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM Hizmetler WHERE HizmetID = @HizmetID)
        BEGIN
            UPDATE Hizmetler
            SET Ad = @Ad,
                Aciklama = @Aciklama,
                SureDakika = @SureDakika,
                Fiyat = @Fiyat
            WHERE HizmetID = @HizmetID;

            PRINT 'Hizmet bilgisi baþarýyla güncellendi.';
        END
        ELSE
        BEGIN
            INSERT INTO Hizmetler (Ad, Aciklama, SureDakika, Fiyat)
            VALUES (@Ad, @Aciklama, @SureDakika, @Fiyat);

            PRINT 'Yeni hizmet baþarýyla eklendi.';
        END
    END TRY
    BEGIN CATCH
        PRINT 'Hata oluþtu: ' + ERROR_MESSAGE();
    END CATCH
END
GO

CREATE PROCEDURE sp_HizmetSil
    @HizmetID INT
AS
BEGIN
    BEGIN TRY
        DELETE FROM Hizmetler WHERE HizmetID = @HizmetID;
        PRINT 'Hizmet baþarýyla silindi.';
    END TRY
    BEGIN CATCH
        PRINT 'Silme iþleminde hata oluþtu: ' + ERROR_MESSAGE();
    END CATCH
END
GO

CREATE PROCEDURE sp_HizmetListele
AS
BEGIN
    BEGIN TRY
        SELECT * FROM Hizmetler;
    END TRY
    BEGIN CATCH
        PRINT 'Listeleme iþleminde hata oluþtu: ' + ERROR_MESSAGE();
    END CATCH
END
GO

--6 ödeme kayýtlarý 
CREATE PROCEDURE sp_OdemeEkleGuncelle
    @OdemeID INT,
    @RandevuID INT,
    @HastaID INT,
    @Tutar DECIMAL(10,2),
    @OdemeDurumu NVARCHAR(20),
    @Tarih DATE,
    @Notlar NVARCHAR(250)
AS
BEGIN
    BEGIN TRY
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

            PRINT 'Ödeme kaydý baþarýyla güncellendi.';
        END
        ELSE
        BEGIN
            INSERT INTO OdemeKayitlari (RandevuID, HastaID, Tutar, OdemeDurumu, Tarih, Notlar)
            VALUES (@RandevuID, @HastaID, @Tutar, @OdemeDurumu, @Tarih, @Notlar);

            PRINT 'Yeni ödeme kaydý baþarýyla eklendi.';
        END
    END TRY
    BEGIN CATCH
        PRINT 'Hata oluþtu: ' + ERROR_MESSAGE();
    END CATCH
END
GO
delete from Kullanicilar where KullaniciID=6
select*from Hizmetler
select*from Randevular
select*from Hastalar
select*from Kullanicilar
select*from DisHekimleri

INSERT INTO Randevular (HastaID,KullaniciID, HekimID, HizmetID, Tarih, Saat, Durum)
VALUES (1,3, 2, 3, '2025-08-20', '10:00', 'Beklemede');

-- 2. Ödeme kayýtlarý (test için)
INSERT INTO OdemeKayitlari (RandevuID, HastaID, Tutar, OdemeDurumu, Tarih, Notlar)
VALUES 
(37, 1, 500.00, 'Bekliyor', '2025-08-15', 'Diþ temizliði ücreti'),
(37, 1, 750.00, 'Ödendi', '2025-08-10', 'Dolgu ücreti');

-- 3. Kontrol için
SELECT * FROM OdemeKayitlari;
CREATE PROCEDURE sp_OdemeSil
    @OdemeID INT
AS
BEGIN
    BEGIN TRY
        DELETE FROM OdemeKayitlari WHERE OdemeID = @OdemeID;
        PRINT 'Ödeme kaydý baþarýyla silindi.';
    END TRY
    BEGIN CATCH
        PRINT 'Silme iþleminde hata oluþtu: ' + ERROR_MESSAGE();
    END CATCH
END
GO

CREATE PROCEDURE sp_OdemeListele
AS
BEGIN
    BEGIN TRY
        SELECT * FROM OdemeKayitlari;
    END TRY
    BEGIN CATCH
        PRINT 'Listeleme iþleminde hata oluþtu: ' + ERROR_MESSAGE();
    END CATCH
END
GO
ALTER PROCEDURE sp_OdemeListele
AS
BEGIN
    BEGIN TRY
        SELECT 
            OK.OdemeID,
            OK.RandevuID,
            OK.HastaID,
            OK.Tutar,
            OK.OdemeDurumu,
            OK.Tarih,
            OK.Notlar,
            R.Tarih AS RandevuTarihi,
            R.Saat AS RandevuSaati,
            D.Ad + ' ' + D.Soyad AS HekimAdSoyad, -- DisHekimleri tablosundan hekim adý soyadý
            H.AdSoyad AS HastaAdSoyad, -- Hastalar tablosundan hasta adý soyadý (RandevuID'den gelen HastaID ile eþleþmeli)
            Hiz.Ad AS HizmetAdi -- Hizmetler tablosundan hizmet adý
        FROM OdemeKayitlari OK
        INNER JOIN Randevular R ON OK.RandevuID = R.RandevuID
        INNER JOIN Hastalar H ON OK.HastaID = H.HastaID -- OK.HastaID, H.HastaID ile JOIN yapýlýyor
        INNER JOIN DisHekimleri D ON R.HekimID = D.HekimID
        INNER JOIN Hizmetler Hiz ON R.HizmetID = Hiz.HizmetID
        ORDER BY OK.Tarih DESC, OK.OdemeID DESC;
    END TRY
    BEGIN CATCH
        PRINT 'Ödemeler listelenirken hata oluþtu: ' + ERROR_MESSAGE();
    END CATCH
END
GO
