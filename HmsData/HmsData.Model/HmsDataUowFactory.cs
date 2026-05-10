using Microsoft.Extensions.Configuration;

namespace HmsData.Model;

// This is our useful bit when injecting the Uow into an application.
// This factory enables us to do it like this:
// builder.Services.AddSingleton<IUowHmsDataFactory, UowHmsDataFactory>();
public interface IUowHmsDataFactory
{
   HmsDataUow Create(string? connectionName = null);
}

public sealed class UowHmsDataFactory(IConfiguration cfg) : IUowHmsDataFactory
{
   public HmsDataUow Create(string? connectionName = null) => new HmsDataUow(cfg,
      string.IsNullOrWhiteSpace(connectionName) ? cfg["DefaultAppConnName"]! : connectionName);
}