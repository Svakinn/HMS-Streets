using HmsData.Model;
using EfCore.Boost;
using EfCore.Boost.Design;
using Microsoft.Extensions.Configuration;

namespace HmsData.Migrate;

/// <summary>
/// We need data-factory for EF-code generation using dotnet ef migrations commands
/// The SecureContextfactory handles picking upp connection strings and settings, sutable for each db-flavour or azure
/// Or you pass in the connecton name: "--connName".
/// </summary>
public sealed class HmsContextFactory : DesignDbContextFactoryBase<HmsContext>
{
   /// <summary>
   /// Creates a new instance of the DbContext using configuration.
   /// </summary>
   /// <param name="configuration">The configuration root.</param>
   /// <param name="connName">The connection name to use.</param>
   /// <returns>A configured HmsContext instance.</returns>
   protected override HmsContext CreateContext(IConfigurationRoot configuration, string connName)
      => SecureContextFactory.CreateDbContextForMigrations<HmsContext, HmsContextFactory>(configuration, connName);
}