-- 1. Kullanicilar Tablosu (Giriþ Bilgileri)
CREATE TABLE Kullanicilar (
    KullaniciID INT IDENTITY(1,1) PRIMARY KEY,
    Ad NVARCHAR(50) NOT NULL,
    Soyad NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Sifre NVARCHAR(100) NOT NULL,
    Rol NVARCHAR(20) NOT NULL -- 'Yonetici' veya 'Hasta'
);
ALTER TABLE Kullanicilar
ADD KullaniciAdi Nvarchar(50);
-- 2. Hastalar Tablosu (Detaylý Hasta Bilgisi)
CREATE TABLE Hastalar (
    HastaID INT IDENTITY(1,1) PRIMARY KEY,
    KullaniciID INT NOT NULL,
    TCNo NVARCHAR(11) NOT NULL UNIQUE,
    DogumTarihi DATE,
    Telefon NVARCHAR(20),
    Adres NVARCHAR(250),
    FOREIGN KEY (KullaniciID) REFERENCES Kullanicilar(KullaniciID)
);
select*from Hastalar
ALTER TABLE Hastalar
ADD Email Nvarchar(50);
ALTER TABLE Hastalar
ADD AdSoyad Nvarchar(50);
select*from Hastalar
-- 3. DisHekimleri Tablosu
CREATE TABLE DisHekimleri (
    HekimID INT IDENTITY(1,1) PRIMARY KEY,
    Ad NVARCHAR(50) NOT NULL,
    Soyad NVARCHAR(50) NOT NULL,
    Uzmanlik NVARCHAR(100),
    Email NVARCHAR(100),
    Telefon NVARCHAR(20)
);
ALTER TABLE DisHekimleri
ADD KullaniciID INT;

ALTER TABLE DisHekimleri
ADD Sifre NVARCHAR(100) NOT NULL DEFAULT '1234';
-- 4. Hizmetler Tablosu
CREATE TABLE Hizmetler (
    HizmetID INT IDENTITY(1,1) PRIMARY KEY,
    Ad NVARCHAR(100) NOT NULL,
    Aciklama NVARCHAR(250),
    SureDakika INT,
    Fiyat DECIMAL(10, 2)
);


-- 5. Randevular Tablosu
CREATE TABLE Randevular (
    RandevuID INT IDENTITY(1,1) PRIMARY KEY,
    KullaniciID INT NOT NULL,
    HekimID INT NOT NULL,
    HizmetID INT NOT NULL,
    Tarih DATE NOT NULL,
    Saat TIME NOT NULL,
    Durum NVARCHAR(20) NOT NULL DEFAULT 'Beklemede', -- Beklemede, Onaylandý, Ýptal
    FOREIGN KEY (KullaniciID) REFERENCES Kullanicilar(KullaniciID),
    FOREIGN KEY (HekimID) REFERENCES DisHekimleri(HekimID),
    FOREIGN KEY (HizmetID) REFERENCES Hizmetler(HizmetID)
);

-- 6. OdemeKayitlari Tablosu
CREATE TABLE OdemeKayitlari (
    OdemeID INT IDENTITY(1,1) PRIMARY KEY,
    RandevuID INT NOT NULL,
    HastaID INT NOT NULL,
    Tutar DECIMAL(10, 2) NOT NULL,
    OdemeDurumu NVARCHAR(20) NOT NULL DEFAULT 'Bekliyor', -- Bekliyor, Ödendi, Kýsmi
    Tarih DATE NOT NULL DEFAULT GETDATE(),
    Notlar NVARCHAR(250),
    FOREIGN KEY (RandevuID) REFERENCES Randevular(RandevuID),
    FOREIGN KEY (HastaID) REFERENCES Hastalar(HastaID)
);
