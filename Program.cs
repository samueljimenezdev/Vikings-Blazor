using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using VikingsValhalla.Client;
using VikingsValhalla.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configure HttpClient for API
var apiUrl = builder.Configuration["ApiUrl"] ?? "http://localhost:3000";
builder.Services.AddSingleton(sp => new HttpClient { BaseAddress = new Uri(apiUrl) });

// Register services
builder.Services.AddScoped<IVikingService, VikingService>();

await builder.Build().RunAsync();
