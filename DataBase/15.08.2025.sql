ALTER TABLE DisHekimleri NOCHECK CONSTRAINT ALL;
ALTER TABLE Hastalar NOCHECK CONSTRAINT ALL;
ALTER TABLE Hizmetler NOCHECK CONSTRAINT ALL;
ALTER TABLE Kullanicilar NOCHECK CONSTRAINT ALL;
ALTER TABLE Randevular NOCHECK CONSTRAINT ALL;
ALTER TABLE OdemeKayitlari NOCHECK CONSTRAINT ALL;


-- Önce ödeme kayýtlarý
DELETE FROM OdemeKayitlari;

-- Sonra randevular
DELETE FROM Randevular;

-- Sonra hastalar
DELETE FROM Hastalar;

-- Önce ödeme kayýtlarý
DELETE FROM DisHekimleri;

-- Sonra randevular
DELETE FROM Hizmetler;

-- Sonra hastalar
DELETE FROM Kullanicilar;


DBCC CHECKIDENT ('Hastalar', RESEED, 0);
DBCC CHECKIDENT ('Randevular', RESEED, 0);
DBCC CHECKIDENT ('OdemeKayitlari', RESEED, 0);
DBCC CHECKIDENT ('DisHekimleri', RESEED, 0);
DBCC CHECKIDENT ('Hizmetler', RESEED, 0);
DBCC CHECKIDENT ('Kullanicilar', RESEED, 0);

ALTER TABLE DisHekimleri CHECK CONSTRAINT ALL;
ALTER TABLE Hastalar CHECK CONSTRAINT ALL;
ALTER TABLE Hizmetler CHECK CONSTRAINT ALL;
ALTER TABLE Kullanicilar CHECK CONSTRAINT ALL;
ALTER TABLE Randevular CHECK CONSTRAINT ALL;
ALTER TABLE OdemeKayitlari CHECK CONSTRAINT ALL;


INSERT INTO Hizmetler (Ad, Aciklama, SureDakika, Fiyat)
VALUES (N'Diþ Beyazlatma', N'Lazerle diþ beyazlatma iþlemi.', 60, 850.00);
GO

INSERT INTO Hizmetler (Ad, Aciklama, SureDakika, Fiyat)
VALUES (N'Kanal Tedavisi', N'Derin çürükler için kanal tedavisi.', 90, 1200.00);
GO

INSERT INTO Hizmetler (Ad, Aciklama,SureDakika, Fiyat)
VALUES (N'Diþ Çekimi', N'Hasarlý diþin çekim iþlemi.', 30, 400.00);

INSERT INTO Hizmetler (Ad, Aciklama, SureDakika, Fiyat)
VALUES (N'Dolgu (Kompozit)', N'Çürük diþin dolgu ile onarýmý.', 45, 550.00);
GO

INSERT INTO Hizmetler (Ad, Aciklama, SureDakika, Fiyat)
VALUES (N'Diþ Taþý Temizliði', N'Diþ üzerindeki tartar ve plaklarýn temizlenmesi.', 30, 300.00);
GO
INSERT INTO Hizmetler (Ad, Aciklama, SureDakika, Fiyat)
VALUES (N'Estetik Dolgu', N'Diþ renginde, estetik kompozit dolgu uygulamasý.', 60, 750.00);
GO

-- Hizmet 7: Ýmplant Tedavisi (Ýlk Muayene/Danýþmanlýk)
INSERT INTO Hizmetler (Ad, Aciklama, SureDakika, Fiyat)
VALUES (N'Ýmplant Danýþmanlýðý', N'Ýmplant tedavisi öncesi detaylý muayene ve danýþmanlýk.', 45, 300.00);
GO

-- Hizmet 8: Protez Bakým ve Onarýmý
INSERT INTO Hizmetler (Ad, Aciklama, SureDakika, Fiyat)
VALUES (N'Protez Bakým ve Onarýmý', N'Mevcut protezlerin temizliði, bakýmý veya küçük onarýmlarý.', 40, 450.00);
GO

-- Hizmet 9: Çocuk Diþ Hekimliði (Pedodonti) Muayenesi
INSERT INTO Hizmetler (Ad, Aciklama, SureDakika, Fiyat)
VALUES (N'Çocuk Diþ Muayenesi', N'Çocuklar için genel diþ saðlýðý kontrolü ve koruyucu uygulamalar.', 30, 350.00);
GO

-- Hizmet 10: Gece Plaðý Uygulamasý
INSERT INTO Hizmetler (Ad, Aciklama, SureDakika, Fiyat)
VALUES (N'Gece Plaðý Uygulamasý', N'Diþ sýkma/gýcýrdatma (bruksizm) için kiþiye özel gece plaðý yapýmý.', 60, 1000.00);
GO
select*from Kullanicilar
select*from DisHekimleri
select*from Hastalar
select*from Hizmetler
SELECT
    K.KullaniciID,
    K.KullaniciAdi,
    K.Ad AS KullaniciAd,
    K.Soyad AS KullaniciSoyad,
    K.Rol,
    D.HekimID,
    D.Ad AS HekimAd,
    D.Soyad AS HekimSoyad,
    H.HastaID,
    H.AdSoyad AS HastaAdSoyad
FROM
    Kullanicilar K
LEFT JOIN
    DisHekimleri D ON K.KullaniciID = D.KullaniciID AND K.Rol = N'Hekim'
LEFT JOIN
    Hastalar H ON K.KullaniciID = H.KullaniciID AND K.Rol = N'Hasta'
ORDER BY K.KullaniciID;

SELECT*FROM Randevular

EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=11, @HekimID=4, @HizmetID=7, @Tarih='2025-08-15', @Saat='09:30', @Durum=N'Onaylandý';
EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=11, @HekimID=1, @HizmetID=3, @Tarih='2025-08-22', @Saat='14:00', @Durum=N'Onaylandý';
EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=11, @HekimID=5, @HizmetID=9, @Tarih='2025-08-08', @Saat='16:00', @Durum=N'Onaylandý';
EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=12, @HekimID=3, @HizmetID=2, @Tarih='2025-08-15', @Saat='10:00', @Durum=N'Onaylandý';
EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=12, @HekimID=6, @HizmetID=1, @Tarih='2025-08-22', @Saat='11:30', @Durum=N'Onaylandý';
EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=12, @HekimID=2, @HizmetID=8, @Tarih='2025-08-08', @Saat='15:00', @Durum=N'Onaylandý';

EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=13, @HekimID=2, @HizmetID=4, @Tarih='2025-08-15', @Saat='13:30', @Durum=N'Onaylandý';
EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=13, @HekimID=5, @HizmetID=10, @Tarih='2025-08-22', @Saat='09:00', @Durum=N'Onaylandý';
EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=13, @HekimID=6, @HizmetID=5, @Tarih='2025-08-08', @Saat='10:30', @Durum=N'Onaylandý';

EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=14, @HekimID=6, @HizmetID=6, @Tarih='2025-08-15', @Saat='15:30', @Durum=N'Onaylandý';
EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=14, @HekimID=1, @HizmetID=3, @Tarih='2025-08-22', @Saat='12:30', @Durum=N'Onaylandý';
EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=14, @HekimID=4, @HizmetID=8, @Tarih='2025-08-08', @Saat='11:00', @Durum=N'Onaylandý';

EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=15, @HekimID=1, @HizmetID=5, @Tarih='2025-08-15', @Saat='14:30', @Durum=N'Onaylandý';
EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=15, @HekimID=2, @HizmetID=9, @Tarih='2025-08-22', @Saat='09:30', @Durum=N'Onaylandý';
EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=15, @HekimID=5, @HizmetID=6, @Tarih='2025-08-08', @Saat='13:00', @Durum=N'Onaylandý';

EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=16, @HekimID=4, @HizmetID=2, @Tarih='2025-08-15', @Saat='09:00', @Durum=N'Onaylandý';
EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=16, @HekimID=3, @HizmetID=4, @Tarih='2025-08-22', @Saat='15:00', @Durum=N'Onaylandý';
EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=16, @HekimID=6, @HizmetID=7, @Tarih='2025-08-08', @Saat='16:30', @Durum=N'Onaylandý';

EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=17, @HekimID=5, @HizmetID=3, @Tarih='2025-08-15', @Saat='12:00', @Durum=N'Onaylandý';
EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=17, @HekimID=2, @HizmetID=10, @Tarih='2025-08-22', @Saat='11:00', @Durum=N'Onaylandý';
EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=17, @HekimID=1, @HizmetID=1, @Tarih='2025-08-08', @Saat='10:00', @Durum=N'Onaylandý';

EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=18, @HekimID=3, @HizmetID=8, @Tarih='2025-08-15', @Saat='14:00', @Durum=N'Onaylandý';
EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=18, @HekimID=6, @HizmetID=4, @Tarih='2025-08-22', @Saat='13:00', @Durum=N'Onaylandý';
EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=18, @HekimID=4, @HizmetID=9, @Tarih='2025-08-08', @Saat='15:30', @Durum=N'Onaylandý';

EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=19, @HekimID=2, @HizmetID=1, @Tarih='2025-08-15', @Saat='09:30', @Durum=N'Onaylandý';
EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=19, @HekimID=1, @HizmetID=5, @Tarih='2025-08-22', @Saat='16:00', @Durum=N'Onaylandý';
EXEC sp_RandevuEkleGuncelle @RandevuID=NULL, @KullaniciID=19, @HekimID=3, @HizmetID=7, @Tarih='2025-08-08', @Saat='12:30', @Durum=N'Onaylandý';

EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=1, @HastaID=8, @Tutar=1200.00, @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-20', @Notlar=N'Randevu ücreti';
EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=2,  @HastaID=1,  @Tutar=300.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-16', @Notlar=N'Randevu ücreti';
EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=3,  @HastaID=2,  @Tutar=350.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-08', @Notlar=N'Randevu ücreti';
EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=4,  @HastaID=2,  @Tutar=750.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-16', @Notlar=N'Randevu ücreti';
EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=5,  @HastaID=2,  @Tutar=1000.00, @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-08', @Notlar=N'Randevu ücreti';

EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=6,  @HastaID=3,  @Tutar=1200.00, @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-16', @Notlar=N'Randevu ücreti';
EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=7,  @HastaID=3,  @Tutar=400.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-16', @Notlar=N'Randevu ücreti';
EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=8,  @HastaID=3,  @Tutar=550.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-08', @Notlar=N'Randevu ücreti';

EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=9,  @HastaID=4,  @Tutar=850.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-08', @Notlar=N'Randevu ücreti';
EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=10, @HastaID=4,  @Tutar=400.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-07-16', @Notlar=N'Randevu ücreti';
EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=11, @HastaID=4,  @Tutar=550.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-09-08', @Notlar=N'Randevu ücreti';

EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=12, @HastaID=5,  @Tutar=850.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-11-20', @Notlar=N'Randevu ücreti';
EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=13, @HastaID=5,  @Tutar=350.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-08', @Notlar=N'Randevu ücreti';
EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=14, @HastaID=5,  @Tutar=550.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-22', @Notlar=N'Randevu ücreti';

EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=15, @HastaID=6,  @Tutar=350.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-08', @Notlar=N'Randevu ücreti';
EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=16, @HastaID=6,  @Tutar=1200.00, @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-15', @Notlar=N'Randevu ücreti';
EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=17, @HastaID=6,  @Tutar=850.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-22', @Notlar=N'Randevu ücreti';

EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=18, @HastaID=7,  @Tutar=450.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-15', @Notlar=N'Randevu ücreti';
EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=19, @HastaID=7,  @Tutar=1000.00, @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-15', @Notlar=N'Randevu ücreti';
EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=20, @HastaID=7,  @Tutar=400.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-22', @Notlar=N'Randevu ücreti';

EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=21, @HastaID=8,  @Tutar=550.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-08', @Notlar=N'Randevu ücreti';
EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=22, @HastaID=8,  @Tutar=750.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-15', @Notlar=N'Randevu ücreti';
EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=23, @HastaID=8,  @Tutar=550.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-22', @Notlar=N'Randevu ücreti';

EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=24, @HastaID=9,  @Tutar=450.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-08', @Notlar=N'Randevu ücreti';
EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=25, @HastaID=9,  @Tutar=400.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-15', @Notlar=N'Randevu ücreti';
EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=26, @HastaID=9,  @Tutar=350.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-22', @Notlar=N'Randevu ücreti';

EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=27, @HastaID=10, @Tutar=750.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-08', @Notlar=N'Randevu ücreti';
EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=28, @HastaID=10, @Tutar=1200.00, @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-15', @Notlar=N'Randevu ücreti';
EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=29, @HastaID=10, @Tutar=300.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-22', @Notlar=N'Randevu ücreti';

EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=30, @HastaID=11, @Tutar=300.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-08', @Notlar=N'Randevu ücreti';
EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=31, @HastaID=11, @Tutar=350.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-15', @Notlar=N'Randevu ücreti';
EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=32, @HastaID=11, @Tutar=1000.00, @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-22', @Notlar=N'Randevu ücreti';

EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=33, @HastaID=12, @Tutar=300.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-08', @Notlar=N'Randevu ücreti';
EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=34, @HastaID=12, @Tutar=450.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-15', @Notlar=N'Randevu ücreti';
EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=35, @HastaID=12, @Tutar=350.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-22', @Notlar=N'Randevu ücreti';

EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=36, @HastaID=13, @Tutar=350.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-08', @Notlar=N'Randevu ücreti';
EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=37, @HastaID=13, @Tutar=850.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-15', @Notlar=N'Randevu ücreti';
EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=38, @HastaID=13, @Tutar=400.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-22', @Notlar=N'Randevu ücreti';

EXEC sp_OdemeEkleGuncelle @OdemeID=NULL, @RandevuID=39, @HastaID=14, @Tutar=300.00,  @OdemeDurumu=N'Tamamlandý', @Tarih='2025-08-08', @Notlar=N'Randevu ücreti';
select*from Kullanicilar
select*from Hastalar
select*from Randevular
select*from Hizmetler
select*from OdemeKayitlari