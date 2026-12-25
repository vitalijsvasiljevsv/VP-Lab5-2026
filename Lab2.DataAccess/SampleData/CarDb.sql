SET XACT_ABORT ON;
SET NOCOUNT ON;

IF DB_NAME() IN (N'master', N'model', N'msdb', N'tempdb')
    OR OBJECT_ID(N'dbo.Owners') IS NOT NULL
    OR OBJECT_ID(N'dbo.Cars') IS NOT NULL
    OR OBJECT_ID(N'dbo.__EFMigrationsHistory') IS NOT NULL
    THROW 50000, 'Run this script in a new, empty demo database.', 1;

BEGIN TRANSACTION;

CREATE TABLE dbo.Owners (
    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Owners PRIMARY KEY,
    Name nvarchar(50) NOT NULL,
    Surname nvarchar(50) NOT NULL,
    Number nvarchar(20) NOT NULL
);

CREATE TABLE dbo.Cars (
    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Cars PRIMARY KEY,
    Brand nvarchar(100) NOT NULL,
    Model nvarchar(100) NOT NULL,
    [Year] int NOT NULL,
    OwnersId int NOT NULL,
    CONSTRAINT FK_Cars_Owners_OwnersId FOREIGN KEY (OwnersId)
        REFERENCES dbo.Owners(Id) ON DELETE CASCADE
);

CREATE INDEX IX_Cars_OwnersId ON dbo.Cars(OwnersId);

CREATE TABLE dbo.__EFMigrationsHistory (
    MigrationId nvarchar(150) NOT NULL CONSTRAINT PK___EFMigrationsHistory PRIMARY KEY,
    ProductVersion nvarchar(32) NOT NULL
);

INSERT dbo.__EFMigrationsHistory (MigrationId, ProductVersion)
VALUES (N'20261019181007_InitialDb', N'10.0.13');

INSERT dbo.Owners (Name, Surname, Number)
VALUES (N'Testa', N'Īpašnieks', N'00000001'),
       (N'Demo', N'Īpašniece', N'00000002');

INSERT dbo.Cars (Brand, Model, [Year], OwnersId)
VALUES (N'Audi', N'A4', 2011, 1),
       (N'Skoda', N'Octavia', 2018, 1),
       (N'BMW', N'E36', 1999, 2);

COMMIT TRANSACTION;
