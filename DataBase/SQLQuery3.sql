CREATE TRIGGER trg_RandevuSil_OdemeSil
ON Randevular
AFTER DELETE
AS
BEGIN
    DELETE FROM OdemeKayitlari
    WHERE RandevuID IN (SELECT RandevuID FROM DELETED);
END;

CREATE TRIGGER trg_RandevuIptal_OdemeGuncelle
ON Randevular
AFTER UPDATE
AS
BEGIN
    UPDATE o
    SET o.OdemeDurumu = 'Ýptal'
    FROM OdemeKayitlari o
    JOIN INSERTED i ON o.RandevuID = i.RandevuID
    WHERE i.Durum = 'Ýptal';
END;

CREATE TABLE SistemLoglari (
    LogID INT IDENTITY(1,1) PRIMARY KEY,
    KullaniciID INT,
    IslemTuru NVARCHAR(100),
    Aciklama NVARCHAR(500),
    Tarih DATETIME DEFAULT GETDATE()
);

CREATE TRIGGER trg_Log_RandevuEkle
ON Randevular
AFTER INSERT
AS
BEGIN
    INSERT INTO SistemLoglari (KullaniciID, IslemTuru, Aciklama)
    SELECT 
        i.KullaniciID,
        'Randevu Oluþturma',
        'Yeni randevu oluþturuldu. HizmetID: ' + CAST(i.HizmetID AS NVARCHAR)
    FROM INSERTED i;
END;

CREATE TRIGGER trg_Log_OdemeYapildi
ON OdemeKayitlari
AFTER UPDATE
AS
BEGIN
    INSERT INTO SistemLoglari (KullaniciID, IslemTuru, Aciklama)
    SELECT 
        u.KullaniciID,
        'Ödeme Güncelleme',
        'Ödeme durumu "' + i.OdemeDurumu + '" olarak güncellendi. Tutar: ' + CAST(i.Tutar AS NVARCHAR)
    FROM INSERTED i
    JOIN Randevular r ON i.RandevuID = r.RandevuID
    JOIN Kullanicilar u ON r.KullaniciID = u.KullaniciID
    WHERE i.OdemeDurumu = 'Ödendi';
END;


CREATE VIEW vw_RandevuDetaylari AS
SELECT 
    r.RandevuID,
    CONCAT(h.AdSoyad, ' (', h.Email, ')') AS HastaBilgisi,
    CONCAT(d.Ad, ' ', d.Soyad, ' - ', d.Uzmanlik) AS HekimBilgisi,
    hz.Ad AS HizmetAdi,
    r.Tarih,
    r.Saat,
    r.Durum
FROM Randevular r
INNER JOIN Hastalar h ON r.KullaniciID = h.HastaID
INNER JOIN DisHekimleri d ON r.HekimID = d.HekimID
INNER JOIN Hizmetler hz ON r.HizmetID = hz.HizmetID;


CREATE VIEW vw_OdemeDetaylari AS
SELECT
    ok.OdemeID,
    ok.Tutar,
    ok.OdemeDurumu,
    ok.Tarih AS OdemeTarihi,
    ok.Notlar,

    r.RandevuID,
    r.Tarih AS RandevuTarihi,
    r.Saat AS RandevuSaati,
    r.Durum AS RandevuDurumu,

    h.AdSoyad AS HastaAdSoyad,
    hz.Ad AS HizmetAdi,

    d.Ad + ' ' + d.Soyad AS HekimAdSoyad

FROM OdemeKayitlari ok
INNER JOIN Randevular r ON ok.RandevuID = r.RandevuID
INNER JOIN Hastalar h ON ok.HastaID = h.HastaID
INNER JOIN Hizmetler hz ON r.HizmetID = hz.HizmetID
INNER JOIN DisHekimleri d ON r.HekimID = d.HekimID;
