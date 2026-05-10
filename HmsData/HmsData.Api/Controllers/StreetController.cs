using HmsData.Api.BLL;
using HmsData.Model;
using EfCore.Boost.DbRepo;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace HmsData.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class StreetController(FeatureLogic featureLogic) : ControllerBase
{
   private readonly FeatureLogic _featureLogic = featureLogic;



   [HttpGet("list")]
   public async Task<QueryResult<HmsContext.IcelandStreet>> ListIps(ODataQueryOptions<HmsContext.IcelandStreet> options, CancellationToken ct)
   {
      return await _featureLogic.StreetLookup(options, ct);
   }
}