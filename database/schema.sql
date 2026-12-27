-- New, empty demonstration database reconstructed from the original application.
-- Do not use this script against existing contact records. No real data is included.
IF DB_ID(N'EKontaktDemo') IS NULL
    CREATE DATABASE EKontaktDemo;
GO
USE EKontaktDemo;
GO
SET XACT_ABORT ON;
IF OBJECT_ID(N'dbo.EKontaktDB', N'U') IS NOT NULL OR OBJECT_ID(N'dbo.KategorijaKontakta', N'U') IS NOT NULL
BEGIN
    THROW 50000, 'Tables already exist; use a fresh demo database.', 1;
END;
BEGIN TRANSACTION;
CREATE TABLE dbo.KategorijaKontakta (
    IDKategorije INT NOT NULL PRIMARY KEY,
    NazivKategorije NVARCHAR(50) NOT NULL UNIQUE
);
INSERT INTO dbo.KategorijaKontakta (IDKategorije, NazivKategorije)
VALUES (1, N'Privatni'), (2, N'Poslovni');

CREATE TABLE dbo.EKontaktDB (
    IDKorisnika INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Ime NVARCHAR(100) NOT NULL,
    Prezime NVARCHAR(100) NOT NULL,
    Broj NVARCHAR(32) NOT NULL,
    Adresa NVARCHAR(255) NOT NULL DEFAULT N'',
    Pol NVARCHAR(20) NOT NULL DEFAULT N'',
    IDKategorije INT NOT NULL,
    CONSTRAINT FK_EKontakt_Kategorija FOREIGN KEY (IDKategorije) REFERENCES dbo.KategorijaKontakta(IDKategorije)
);
COMMIT TRANSACTION;
GO
