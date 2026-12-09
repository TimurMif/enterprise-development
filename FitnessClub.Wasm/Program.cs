using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using FitnessClub.Wasm;
using FitnessClub.Wasm.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"] 
                          ?? builder.HostEnvironment.BaseAddress)
});

builder.Services.AddScoped<CrudApiService>();
builder.Services.AddScoped<AnalyticsService>();

await builder.Build().RunAsync();