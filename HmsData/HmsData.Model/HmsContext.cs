using EfCore.Boost.Model;
using EfCore.Boost.Model.Attributes;
using Microsoft.EntityFrameworkCore;

namespace HmsData.Model;

/// <summary>
/// The primary database context for the HmsData application.
/// Defines the data model and configures EF Core conventions.
/// </summary>
public partial class HmsContext(DbContextOptions<HmsContext> options) : DbContext(options)
{
   /// <summary>
   /// The default database schema name used by this context.
   /// </summary>
   public const string DefaultSchemaName = "hms";

   #region dbsets

   /// <summary>
   /// Gets or sets the DbSet for Feature entities.
   /// </summary>
   public DbSet<Feature> Features { get; set; }
   public DbSet<IcelandStreet> icelandStreets { get; set; }

   #endregion

   #region onMOdelCreating

   /// <summary>
   /// Configures the database model during creation.
   /// Applies EFCore.Boost conventions and seed data.
   /// </summary>
   /// <param name="modelBuilder">The builder used to construct the model.</param>
   protected override void OnModelCreating(ModelBuilder modelBuilder)
   {
      base.OnModelCreating(modelBuilder);

      // Apply default EFCore.Boost conventions to the model.
      // This configures all supported attributes and sets the default schema to "core" (in this case).
      // Note: EFCore.Boost defaults to no cascade deletes, so you typically need none or far fewer
      // fluent foreign key configurations here.
      modelBuilder.ApplyEfBoostConventions(this, DefaultSchemaName);

      // Optional: add small seed data for a few basic tables.
      // Be aware this increases the size of the DbContext assembly.
      // Recommended seeding approaches:
      // - HasData: (like we demonstrate here) for small, static lookup data (migration-based)
      // - Runtime seeding: for flexible or environment-dependent data
      // - Migration SQL: for controlled, versioned data inserts
      // - EFCore.Boost based bulk import project: for larger datasets (e.g., CSV)
      //OnModelData(modelBuilder); //Run our has-data migration
   }

   #endregion

   #region data model



   /// <summary>
   /// Represents a feature (address/property) fetched from HMS.
   /// </summary>
   [Comment("Stored raw data from HMS Stadfangaskra")]
   [Index(nameof(ExternalId), IsUnique = true)]
   [Index(nameof(PostCode), nameof(Street))]
   [Index(nameof(Street))]
   [Index(nameof(LastChangedUtc), AllDescending = true)]
   public class Feature
   {
      /// <summary>
      /// Internal primary key.
      /// </summary>
      [DbAutoUid]
      public long Id { get; set; }

      /// <summary>
      /// External ID (HnitNum).
      /// </summary>
      public long ExternalId { get; set; }

      /// <summary>
      /// Postal code (POSTNR).
      /// </summary>
      [StrCode]
      public string PostCode { get; set; } = string.Empty;

      /// <summary>
      /// Street name (HEITI_NF).
      /// </summary>
      [StrMed]
      public string Street { get; set; } = string.Empty;

      /// <summary>
      /// Street number (HUSNR).
      /// </summary>
      public int StreetNo { get; set; }

      /// <summary>
      /// Street marking (HUSMERKING).
      /// </summary>
      [StrMed]
      public string StreetMark { get; set; } = string.Empty;

      /// <summary>
      /// Latitude (N_HNIT_WGS84).
      /// </summary>
      [Latitude]
      public decimal GeoLat { get; set; }

      /// <summary>
      /// Longitude (E_HNIT_WGS84).
      /// </summary>
      [Longitude]
      public decimal GeoLong { get; set; }

      /// <summary>
      /// Municipality number (SVFNR).
      /// </summary>
      [StrCode]
      public string SvfNo { get; set; } = string.Empty;

      /// <summary>
      /// Land number (LANDNR).
      /// </summary>
      [StrCode]
      public string LandNo { get; set; } = string.Empty;

      /// <summary>
      /// Home number (HEINUM).
      /// </summary>
      [StrCode]
      public string HomeNo { get; set; } = string.Empty;

      /// <summary>
      /// Gets or sets the UTC timestamp when the record was last changed.
      /// </summary>
      [LastChangedUtc]
      public DateTimeOffset LastChangedUtc { get; set; } = DateTimeOffset.UtcNow;
   }
   
   [Index(nameof(PostCode), nameof(Street))]
   [Index(nameof(Street))]
   [Index(nameof(LastChangedUtc), AllDescending = true)]
   public class  IcelandStreet
   {
      [DbAutoUid]
      public long Id { get; set; }
      [StrCode]
      public string PostCode { get; set; } = string.Empty;
      [StrMed]
      public string Street { get; set; } = string.Empty;
      public int NoFrom { get; set; } = 0;
      public int NoTo { get; set; } = 0;  
      [Latitude]
      public decimal GeoLat { get; set; }
      [Longitude]
      public decimal GeoLong { get; set; }
      [Latitude]
      public decimal FirstGeoLat { get; set; }
      [Longitude]
      public decimal FirstGeoLong { get; set; }
      [Latitude]
      public decimal LastGeoLat { get; set; }
      [Longitude]
      public decimal LastGeoLong { get; set; }
      [LastChangedUtc]
      public DateTimeOffset LastChangedUtc { get; set; } = DateTimeOffset.UtcNow;
      public int FromNo { get; set; } = 0;
      public int ToNo { get; set; } = 0;
   } 

   #endregion
}