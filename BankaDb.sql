-- Veritabanı oluşturma (Eğer yoksa)
IF NOT EXISTS(SELECT * FROM sys.databases WHERE name = 'BankaOtoDb')
BEGIN
    CREATE DATABASE BankaOtoDb
END
GO

USE BankaOtoDb
GO

-- Müşteriler Tablosu
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Musteriler]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Musteriler](
        [ID] [int] IDENTITY(1,1) NOT NULL,
        [Ad] [nvarchar](50) NOT NULL,
        [Soyad] [nvarchar](50) NOT NULL,
        [MusteriNo] [int] NOT NULL UNIQUE,
        [Bakiye] [decimal](18, 2) NOT NULL DEFAULT 0,
        [Sifre] [nvarchar](64) NULL, -- SHA256 hash için 64 karakter
        [AktifMi] [bit] NOT NULL DEFAULT 1,
        CONSTRAINT [PK_Musteriler] PRIMARY KEY CLUSTERED ([ID] ASC)
    )
END
ELSE
BEGIN
    -- Tablo varsa şifre sütununu 64 karaktere genişlet (SHA256 için)
    IF EXISTS(SELECT * FROM sys.columns WHERE Name = N'Sifre' AND Object_ID = Object_ID(N'Musteriler'))
    BEGIN
        ALTER TABLE Musteriler ALTER COLUMN Sifre nvarchar(64) NULL
    END
    
    -- AktifMi kolonu yoksa ekle
    -- AktifMi kolonu yoksa ekle
    IF NOT EXISTS(SELECT * FROM sys.columns WHERE Name = N'AktifMi' AND Object_ID = Object_ID(N'Musteriler'))
    BEGIN
        ALTER TABLE Musteriler ADD AktifMi bit NOT NULL DEFAULT 1
    END

    -- YENİ: Döviz Bakiyeleri
    IF NOT EXISTS(SELECT * FROM sys.columns WHERE Name = N'BakiyeDolar' AND Object_ID = Object_ID(N'Musteriler'))
    BEGIN
        ALTER TABLE Musteriler ADD BakiyeDolar decimal(18,2) NOT NULL DEFAULT 0
        ALTER TABLE Musteriler ADD BakiyeEuro decimal(18,2) NOT NULL DEFAULT 0
        ALTER TABLE Musteriler ADD BakiyeAltin decimal(18,2) NOT NULL DEFAULT 0
    END
END
GO

-- Hareketler Tablosu (Para yatırma, çekme, havale kayıtları için)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Hareketler]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Hareketler](
        [ID] [int] IDENTITY(1,1) NOT NULL,
        [MusteriID] [int] NOT NULL,
        [IslemTuru] [nvarchar](50) NOT NULL,
        [Tutar] [decimal](18, 2) NOT NULL,
        [ParaBirimi] [nvarchar](10) NOT NULL DEFAULT 'TL', -- YENİ: TL, USD, EUR, GR
        [Kur] [decimal](18, 4) NOT NULL DEFAULT 1,         -- YENİ: İşlem anındaki kur
        [Tarih] [datetime] NOT NULL DEFAULT GETDATE(),
        [Aciklama] [nvarchar](250) NULL,
        CONSTRAINT [PK_Hareketler] PRIMARY KEY CLUSTERED ([ID] ASC),
        CONSTRAINT [FK_Hareketler_Musteriler] FOREIGN KEY([MusteriID]) REFERENCES [dbo].[Musteriler] ([ID])
    )
END
ELSE
BEGIN
    -- Hareketler tablosu varsa yeni kolonları ekle
    IF NOT EXISTS(SELECT * FROM sys.columns WHERE Name = N'ParaBirimi' AND Object_ID = Object_ID(N'Hareketler'))
    BEGIN
        ALTER TABLE Hareketler ADD ParaBirimi nvarchar(10) NOT NULL DEFAULT 'TL'
        ALTER TABLE Hareketler ADD Kur decimal(18, 4) NOT NULL DEFAULT 1
    END
END
GO

-- Mevcut şifreleri SHA256'ya dönüştür (1234 -> hash)
-- NOT: Bu migration sadece bir kez çalıştırılmalı!
-- Eğer şifreler zaten 64 karakter ise atla
UPDATE Musteriler 
SET Sifre = LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', Sifre), 2))
WHERE LEN(Sifre) < 64 AND Sifre IS NOT NULL
GO

-- Örnek Veri Ekleme (SHA256 hashli şifreler)
-- '1234' şifresinin SHA256 hash'i: 03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4
IF NOT EXISTS (SELECT TOP 1 * FROM Musteriler)
BEGIN
    INSERT INTO Musteriler (Ad, Soyad, MusteriNo, Bakiye, Sifre, AktifMi) 
    VALUES ('Ahmet', 'Yılmaz', 1001, 5000, '03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4', 1)
    
    INSERT INTO Musteriler (Ad, Soyad, MusteriNo, Bakiye, Sifre, AktifMi) 
    VALUES ('Ayşe', 'Demir', 1002, 12500, '03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4', 1)
    
    INSERT INTO Musteriler (Ad, Soyad, MusteriNo, Bakiye, Sifre, AktifMi) 
    VALUES ('Mehmet', 'Kaya', 1003, 750, '03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4', 1)
END
GO

-- Benzersiz müşteri numarası için sequence oluştur
IF NOT EXISTS (SELECT * FROM sys.sequences WHERE name = 'MusteriNoSequence')
BEGIN
    CREATE SEQUENCE [dbo].[MusteriNoSequence]
    AS INT
    START WITH 10000
    INCREMENT BY 1
    MINVALUE 10000
    MAXVALUE 99999
    CYCLE
END
GO

-- Yeni müşteri numarası almak için stored procedure
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_YeniMusteriNoAl')
    DROP PROCEDURE sp_YeniMusteriNoAl
GO

CREATE PROCEDURE sp_YeniMusteriNoAl
    @YeniNo INT OUTPUT
AS
BEGIN
    SET @YeniNo = NEXT VALUE FOR MusteriNoSequence
END
GO

PRINT 'Veritabanı güncelleme tamamlandı!'
PRINT 'Şifreler SHA256 formatına dönüştürüldü.'
PRINT 'Test kullanıcı şifresi: 1234'
GO

-- KrediKartlari Tablosu (Kredi Kartı Başvuruları ve Kartlar)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[KrediKartlari]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[KrediKartlari](
        [ID] [int] IDENTITY(1,1) NOT NULL,
        [MusteriID] [int] NOT NULL,
        [KartNo] [nvarchar](16) NOT NULL,           -- 16 haneli kart numarası
        [KartAdi] [nvarchar](50) NOT NULL,          -- Kart adı (örn: Gold, Platinum)
        [Limit] [decimal](18, 2) NOT NULL,          -- Kredi limiti
        [KullanilanLimit] [decimal](18, 2) NOT NULL DEFAULT 0, -- Harcanan miktar
        [FaizOrani] [decimal](5, 2) NOT NULL,       -- Faiz oranı (örn: 2.00)
        [Borc] [decimal](18, 2) NOT NULL DEFAULT 0, -- Toplam borç (faiz dahil)
        [OnayDurumu] [int] NOT NULL DEFAULT 0,      -- 0: Bekliyor, 1: Onaylandı, 2: Reddedildi
        [BasvuruTarihi] [datetime] NOT NULL DEFAULT GETDATE(),
        [OnayTarihi] [datetime] NULL,
        CONSTRAINT [PK_KrediKartlari] PRIMARY KEY CLUSTERED ([ID] ASC),
        CONSTRAINT [FK_KrediKartlari_Musteriler] FOREIGN KEY ([MusteriID]) REFERENCES [Musteriler]([ID])
    )
    PRINT 'KrediKartlari tablosu oluşturuldu.'
END
ELSE
BEGIN
    PRINT 'KrediKartlari tablosu zaten mevcut.'
END
GO
