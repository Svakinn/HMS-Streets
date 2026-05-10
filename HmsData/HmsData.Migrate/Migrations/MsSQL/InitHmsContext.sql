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
IF SCHEMA_ID(N'hms') IS NULL EXEC(N'CREATE SCHEMA [hms];');

CREATE TABLE [hms].[Feature] (
    [Id] bigint NOT NULL IDENTITY,
    [ExternalId] bigint NOT NULL,
    [PostCode] nvarchar(30) NOT NULL,
    [Street] nvarchar(256) NOT NULL,
    [StreetNo] int NOT NULL,
    [StreetMark] nvarchar(256) NOT NULL,
    [GeoLat] decimal(9,6) NOT NULL,
    [GeoLong] decimal(9,6) NOT NULL,
    [SvfNo] nvarchar(30) NOT NULL,
    [LandNo] nvarchar(30) NOT NULL,
    [HomeNo] nvarchar(30) NOT NULL,
    [LastChangedUtc] datetimeoffset NOT NULL,
    CONSTRAINT [PK_Feature] PRIMARY KEY ([Id])
);
DECLARE @description AS sql_variant;
SET @description = N'Stored raw data from HMS Stadfangaskra';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'hms', 'TABLE', N'Feature';

CREATE TABLE [hms].[IcelandStreet] (
    [Id] bigint NOT NULL IDENTITY,
    [PostCode] nvarchar(30) NOT NULL,
    [Street] nvarchar(256) NOT NULL,
    [GeoLat] decimal(9,6) NOT NULL,
    [GeoLong] decimal(9,6) NOT NULL,
    [FirstGeoLat] decimal(9,6) NOT NULL,
    [FirstGeoLong] decimal(9,6) NOT NULL,
    [LastGeoLat] decimal(9,6) NOT NULL,
    [LastGeoLong] decimal(9,6) NOT NULL,
    [LastChangedUtc] datetimeoffset NOT NULL,
    CONSTRAINT [PK_IcelandStreet] PRIMARY KEY ([Id])
);

CREATE UNIQUE INDEX [IX_Feature_ExternalId] ON [hms].[Feature] ([ExternalId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260510151726_InitHmsContext', N'10.0.7');

COMMIT;
GO

