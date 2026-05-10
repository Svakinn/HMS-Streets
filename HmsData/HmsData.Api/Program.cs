using Microsoft.AspNetCore.HttpOverrides;
using HmsData.Api.BLL;
using HmsData.Model;

var builder = WebApplication.CreateBuilder(args);

// Inject our UoW-Factory, business logic (FeatureLogic) and our BackgroundWorker to the DI container
builder.Services.AddSingleton<IUowHmsDataFactory, UowHmsDataFactory>();
builder.Services.AddScoped<FeatureLogic>();
// Enable IP Forwarding
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
   options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
});
builder.Services.AddControllers();

var app = builder.Build();

app.UseForwardedHeaders();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();