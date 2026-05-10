using HmsData.Api.DTO;
using HmsData.Model;
using EfCore.Boost.DbRepo;
using Microsoft.AspNetCore.OData.Query;

namespace HmsData.Api.BLL;

public sealed class FeatureLogic(IUowHmsDataFactory uowHmsDataFactory) //Factory injected from DI
{
   private readonly IUowHmsDataFactory _uowHmsDataFactory = uowHmsDataFactory;
   private HmsDataUow? _uowHmsData;

   private HmsDataUow UoW => _uowHmsData ??= _uowHmsDataFactory.Create(); //Lazy init of the UoW


   /// <summary>
   /// Demonstrates how easy it is to set up Odata filtered Queries
   /// The client sets upt the query (but we handle the boundaries for that query)
   /// </summary>
   /// <param name="options"></param>
   /// <param name="ct"></param>
   /// <returns></returns>
   public async Task<QueryResult<HmsContext.IcelandStreet>> StreetLookup(ODataQueryOptions<HmsContext.IcelandStreet> options, CancellationToken ct)
   {
      //Example base safe query (here we exclude the seeded Ip number with negative ID from the model (HasData))
      var baseQuery = UoW.IcelandStreets.QueryUnTracked().Where((tt => tt.Id > 0));
      //Client determines filters, paging, sorting etc., we don't care except by setting optional boundaries via ODataPolicy
      // policy = new ODataPolicy() { MaxExpansionDepth = 3, MaxTop = 100, AllowExpand = false}; //etc
      return await UoW.IcelandStreets.FilterODataAsync(baseQuery, options, null, false, ct); //, policy, false, ct);
   }
}