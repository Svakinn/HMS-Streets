SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'hms')
BEGIN
    EXEC('CREATE SCHEMA [hms]')
END
GO

IF OBJECT_ID('[hms].[IcelandStreet]', 'U') IS NULL
BEGIN
    CREATE TABLE [hms].[IcelandStreet](
        [Id] [bigint] IDENTITY(1,1) NOT NULL,
        [PostCode] [nvarchar](30) NOT NULL,
        [Street] [nvarchar](256) NOT NULL,
        [GeoLat] [decimal](9, 6) NOT NULL,
        [GeoLong] [decimal](9, 6) NOT NULL,
        [FirstGeoLat] [decimal](9, 6) NOT NULL,
        [FirstGeoLong] [decimal](9, 6) NOT NULL,
        [LastGeoLat] [decimal](9, 6) NOT NULL,
        [LastGeoLong] [decimal](9, 6) NOT NULL,
        [LastChangedUtc] [datetimeoffset](7) NOT NULL,
        [NoFrom] [int] NOT NULL DEFAULT 0,
        [NoTo] [int] NOT NULL DEFAULT 0,
        [FromNo] [int] NOT NULL DEFAULT 0,
        [ToNo] [int] NOT NULL DEFAULT 0,
    CONSTRAINT [PK_IcelandStreet] PRIMARY KEY CLUSTERED 
    (
        [Id] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY]
END
GO

CREATE OR ALTER PROCEDURE [hms].[BuildStreets]
AS
BEGIN
    SET NOCOUNT ON;

    -- Clear the table if not empty
    TRUNCATE TABLE [hms].[IcelandStreet];

    -- Temporary table to hold street boundaries and middle point
    WITH StreetBounds AS (
        SELECT 
            PostCode, 
            Street, 
            MIN(StreetNo) as MinNo, 
            MAX(StreetNo) as MaxNo,
            (MIN(StreetNo) + MAX(StreetNo)) / 2 as MidNo
        FROM [hms].[Feature]
        WHERE StreetNo > 0
        GROUP BY PostCode, Street
    ),
    StreetDetails AS (
        SELECT 
            sb.PostCode, 
            sb.Street,
            sb.MinNo,
            sb.MaxNo,
            -- First house
            (SELECT TOP 1 GeoLat FROM [hms].[Feature] f WHERE f.PostCode = sb.PostCode AND f.Street = sb.Street AND f.StreetNo = sb.MinNo ORDER BY f.ExternalId) as FirstLat,
            (SELECT TOP 1 GeoLong FROM [hms].[Feature] f WHERE f.PostCode = sb.PostCode AND f.Street = sb.Street AND f.StreetNo = sb.MinNo ORDER BY f.ExternalId) as FirstLong,
            -- Last house
            (SELECT TOP 1 GeoLat FROM [hms].[Feature] f WHERE f.PostCode = sb.PostCode AND f.Street = sb.Street AND f.StreetNo = sb.MaxNo ORDER BY f.ExternalId) as LastLat,
            (SELECT TOP 1 GeoLong FROM [hms].[Feature] f WHERE f.PostCode = sb.PostCode AND f.Street = sb.Street AND f.StreetNo = sb.MaxNo ORDER BY f.ExternalId) as LastLong,
            -- Middle house (closest to MidNo)
            (SELECT TOP 1 GeoLat FROM [hms].[Feature] f WHERE f.PostCode = sb.PostCode AND f.Street = sb.Street ORDER BY ABS(f.StreetNo - sb.MidNo), f.ExternalId) as MidLat,
            (SELECT TOP 1 GeoLong FROM [hms].[Feature] f WHERE f.PostCode = sb.PostCode AND f.Street = sb.Street ORDER BY ABS(f.StreetNo - sb.MidNo), f.ExternalId) as MidLong
        FROM StreetBounds sb
    )
    INSERT INTO [hms].[IcelandStreet] 
    (
        PostCode, Street, 
        GeoLat, GeoLong, 
        FirstGeoLat, FirstGeoLong, 
        LastGeoLat, LastGeoLong, 
        LastChangedUtc,
        NoFrom, NoTo, FromNo, ToNo
    )
    SELECT 
        PostCode, Street,
        MidLat, MidLong,
        FirstLat, FirstLong,
        LastLat, LastLong,
        SYSDATETIMEOFFSET(),
        MinNo, MaxNo, MinNo, MaxNo
    FROM StreetDetails;
END
GO

