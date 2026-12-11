IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211204840_InitialBaseline'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261211204840_InitialBaseline', N'10.0.0');
END;

COMMIT;
GO

--USE [BrigadaSaludRural_Pruebas];

SELECT MigrationId, ProductVersion
FROM __EFMigrationsHistory;

--USE [BrigadaSaludRural_Pruebas];

SELECT MigrationId, ProductVersion
FROM __EFMigrationsHistory;

--USE [BrigadaSaludRural_Pruebas];

SELECT
    TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

USE [BrigadaSaludRural_Pruebas];

SELECT
    Id,
    NombreCompleto,
    NombreUsuario,
    Rol,
    CASE
        WHEN PasswordHash = 'x' THEN 'Hash de prueba'
        WHEN LEN(PasswordHash) > 50 THEN 'Hash generado'
        ELSE 'Revisar hash'
    END AS EstadoHash
FROM Usuarios
ORDER BY Id;
