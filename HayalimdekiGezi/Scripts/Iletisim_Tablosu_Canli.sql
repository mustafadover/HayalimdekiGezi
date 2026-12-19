-- HayalimdekiGezi: IletisimMesajlari tablosu (canlı veritabanı, MonsterASP Run T-SQL)
-- Migration: 20261219190159_IletisimMesajlari
-- Tekrar çalıştırılırsa zarar vermez (tablo/kayıt varsa atlar).

IF OBJECT_ID(N'dbo.IletisimMesajlari', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.IletisimMesajlari (
        Id      int IDENTITY(1,1) NOT NULL,
        AdSoyad nvarchar(100)  NOT NULL,
        Eposta  nvarchar(200)  NOT NULL,
        Konu    nvarchar(150)  NULL,
        Mesaj   nvarchar(3000) NOT NULL,
        Tarih   datetime2      NOT NULL,
        Okundu  bit            NOT NULL,
        CONSTRAINT PK_IletisimMesajlari PRIMARY KEY (Id)
    );
END;

IF NOT EXISTS (SELECT 1 FROM dbo.__EFMigrationsHistory WHERE MigrationId = N'20261219190159_IletisimMesajlari')
    INSERT INTO dbo.__EFMigrationsHistory (MigrationId, ProductVersion)
    VALUES (N'20261219190159_IletisimMesajlari', N'10.0.9');

-- Kontrol
SELECT
    (SELECT COUNT(*) FROM sys.tables WHERE name = 'IletisimMesajlari') AS TabloVar,
    (SELECT COUNT(*) FROM dbo.__EFMigrationsHistory WHERE MigrationId = N'20261219190159_IletisimMesajlari') AS MigrationKaydi,
    (SELECT COUNT(*) FROM dbo.__EFMigrationsHistory) AS ToplamMigration;
