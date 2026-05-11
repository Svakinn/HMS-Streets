CREATE SCHEMA IF NOT EXISTS hms;

CREATE TABLE IF NOT EXISTS hms."IcelandStreet" (
    "Id" BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "PostCode" VARCHAR(30) NOT NULL,
    "Street" VARCHAR(256) NOT NULL,
    "GeoLat" DECIMAL(9, 6) NOT NULL,
    "GeoLong" DECIMAL(9, 6) NOT NULL,
    "FirstGeoLat" DECIMAL(9, 6) NOT NULL,
    "FirstGeoLong" DECIMAL(9, 6) NOT NULL,
    "LastGeoLat" DECIMAL(9, 6) NOT NULL,
    "LastGeoLong" DECIMAL(9, 6) NOT NULL,
    "LastChangedUtc" TIMESTAMPTZ NOT NULL,
    "FromNo" INT NOT NULL DEFAULT 0,
    "ToNo" INT NOT NULL DEFAULT 0
);

CREATE OR REPLACE PROCEDURE hms."BuildStreets"()
LANGUAGE plpgsql
AS $$
BEGIN
    -- Clear the table if not empty
    TRUNCATE TABLE hms."IcelandStreet";

    -- Temporary table to hold street boundaries and middle point
    INSERT INTO hms."IcelandStreet"
    (
        "PostCode", "Street",
        "GeoLat", "GeoLong",
        "FirstGeoLat", "FirstGeoLong",
        "LastGeoLat", "LastGeoLong",
        "LastChangedUtc",
        "FromNo", "ToNo"
    )
    WITH StreetBounds AS (
        SELECT
            "PostCode",
            "Street",
            MIN("StreetNo") as MinNo,
            MAX("StreetNo") as MaxNo,
            (MIN("StreetNo") + MAX("StreetNo")) / 2 as MidNo
        FROM hms."Feature"
        WHERE "StreetNo" > 0
        GROUP BY "PostCode", "Street"
    ),
    StreetDetails AS (
        SELECT
            sb.MinNo,
            sb.MaxNo,
            sb."PostCode",
            sb."Street",
            -- First house
            (SELECT "GeoLat" FROM hms."Feature" f WHERE f."PostCode" = sb."PostCode" AND f."Street" = sb."Street" AND f."StreetNo" = sb.MinNo ORDER BY f."ExternalId" LIMIT 1) as FirstLat,
            (SELECT "GeoLong" FROM hms."Feature" f WHERE f."PostCode" = sb."PostCode" AND f."Street" = sb."Street" AND f."StreetNo" = sb.MinNo ORDER BY f."ExternalId" LIMIT 1) as FirstLong,
            -- Last house
            (SELECT "GeoLat" FROM hms."Feature" f WHERE f."PostCode" = sb."PostCode" AND f."Street" = sb."Street" AND f."StreetNo" = sb.MaxNo ORDER BY f."ExternalId" LIMIT 1) as LastLat,
            (SELECT "GeoLong" FROM hms."Feature" f WHERE f."PostCode" = sb."PostCode" AND f."Street" = sb."Street" AND f."StreetNo" = sb.MaxNo ORDER BY f."ExternalId" LIMIT 1) as LastLong,
            -- Middle house (closest to MidNo)
            (SELECT "GeoLat" FROM hms."Feature" f WHERE f."PostCode" = sb."PostCode" AND f."Street" = sb."Street" ORDER BY ABS(f."StreetNo" - sb.MidNo), f."ExternalId" LIMIT 1) as MidLat,
            (SELECT "GeoLong" FROM hms."Feature" f WHERE f."PostCode" = sb."PostCode" AND f."Street" = sb."Street" ORDER BY ABS(f."StreetNo" - sb.MidNo), f."ExternalId" LIMIT 1) as MidLong
        FROM StreetBounds sb
    )
    SELECT
        "PostCode", "Street",
        MidLat, MidLong,
        FirstLat, FirstLong,
        LastLat, LastLong,
        NOW(),
        MinNo, MaxNo
    FROM StreetDetails;
END;
$$;
