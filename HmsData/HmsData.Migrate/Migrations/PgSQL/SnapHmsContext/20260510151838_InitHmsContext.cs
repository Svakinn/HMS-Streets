using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Boost.Migrate.Migrations.PgSQL.SnapHmsContext
{
    /// <inheritdoc />
    public partial class InitHmsContext : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "hms");

            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:citext", ",,")
                .Annotation("Npgsql:PostgresExtension:pgcrypto", ",,");

            migrationBuilder.CreateTable(
                name: "Feature",
                schema: "hms",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ExternalId = table.Column<long>(type: "bigint", nullable: false),
                    PostCode = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    Street = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: false),
                    StreetNo = table.Column<int>(type: "integer", nullable: false),
                    StreetMark = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: false),
                    GeoLat = table.Column<decimal>(type: "numeric(9,6)", precision: 9, scale: 6, nullable: false),
                    GeoLong = table.Column<decimal>(type: "numeric(9,6)", precision: 9, scale: 6, nullable: false),
                    SvfNo = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    LandNo = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    HomeNo = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    LastChangedUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Feature", x => x.Id);
                },
                comment: "Stored raw data from HMS Stadfangaskra");

            migrationBuilder.CreateTable(
                name: "IcelandStreet",
                schema: "hms",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PostCode = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    Street = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: false),
                    GeoLat = table.Column<decimal>(type: "numeric(9,6)", precision: 9, scale: 6, nullable: false),
                    GeoLong = table.Column<decimal>(type: "numeric(9,6)", precision: 9, scale: 6, nullable: false),
                    FirstGeoLat = table.Column<decimal>(type: "numeric(9,6)", precision: 9, scale: 6, nullable: false),
                    FirstGeoLong = table.Column<decimal>(type: "numeric(9,6)", precision: 9, scale: 6, nullable: false),
                    LastGeoLat = table.Column<decimal>(type: "numeric(9,6)", precision: 9, scale: 6, nullable: false),
                    LastGeoLong = table.Column<decimal>(type: "numeric(9,6)", precision: 9, scale: 6, nullable: false),
                    LastChangedUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IcelandStreet", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Feature_ExternalId",
                schema: "hms",
                table: "Feature",
                column: "ExternalId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Feature",
                schema: "hms");

            migrationBuilder.DropTable(
                name: "IcelandStreet",
                schema: "hms");
        }
    }
}
