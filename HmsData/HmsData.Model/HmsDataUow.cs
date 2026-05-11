using EfCore.Boost.DbRepo;
using EfCore.Boost.UOW;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using static HmsData.Model.HmsContext;

namespace HmsData.Model;

/// <summary>
/// Unit of Work for the HmsData application, providing access to repositories and routines.
/// Inherits from UowFactory to handle DbContext creation and database type detection.
/// </summary>
public class HmsDataUow(IConfiguration cfg, string connectionName) : UowFactory<HmsContext>(cfg, connectionName)
{
   #region dbsets

   /// <summary>
   /// Uses EfLongIdRepo for optimized access by long ID.
   /// </summary>
   public EfLongIdRepo<Feature> Features => new(Ctx, DbType);

   /// <summary>
   /// Gets the read-only repository for IpInfoView.
   /// </summary>
   public EfReadRepo<IcelandStreet> IcelandStreets => new(Ctx, DbType);

   #endregion

   #region routines

   /// <summary>
   /// Calls the BuildStreets stored procedure to populate the IcelandStreet table.
   /// </summary>
   public async Task BuildStreetsAsync()
   {
      await this.RunRoutineNonQueryAsync("hms", "BuildStreets");
   }

   #endregion

}