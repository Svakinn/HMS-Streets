/*
    Database deploy script (MsSQL)
    Generated: 2026-05-10 15:17:30
    ConnName: HmsDataMs
*/

/*** BEGIN InitHmsContext.sql ***/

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


GO
/*** END InitHmsContext.sql ***/


/*** BEGIN MsSQL.sql ***/

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create OR ALTER PROCEDURE [hms].[GetIpId](@IpNo nvarchar(50)) AS
BEGIN
  SET NOCOUNT ON;
  declare @FoundId BIGINT, @processed bit, @lCh DateTime;
  set @FoundId = null;
  SELECT @FoundId = i.Id, @processed = Processed, @lCh = LastChangedUtc from [hms].[IpInfo] i where i.IpNo = @IpNo;
  if (@FoundId is null) begin
	    insert into [hms].[IpInfo] (IpNo,LastChangedUtc,Processed) values (@IpNo,SYSUTCDATETIME(),0);
		set @FoundId = SCOPE_IDENTITY();
  end
	-- Recheck hostname after 6 months
  else if (@processed = 1 and @lCh + 180 > SYSUTCDATETIME()) begin
    update [hms].[IpInfo] set Processed = 0 where Id = @FoundId;
  end
  SELECT @FoundId AS IpId;
END
GO
CREATE OR ALTER VIEW [hms].[IpInfoView] AS
SELECT i.Id, i.IpNo, i.HostName
FROM [hms].[IpInfo] i
GO
CREATE OR ALTER PROCEDURE [hms].[GetIpViewByIpId] @IpId BIGINT AS
BEGIN
  SET NOCOUNT ON;
  SELECT
    v.Id,
    v.IpNo,
    v.HostName
  FROM [hms].[IpInfo] AS v
  WHERE v.Id = @IpId;
END
GO


GO
/*** END MsSQL.sql ***/

