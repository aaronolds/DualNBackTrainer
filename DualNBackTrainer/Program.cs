using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.Configuration;
using DualNBackTrainer;
using DualNBackTrainer.Services;
using DualNBackTrainer.Services.Api;
using DualNBackTrainer.Configuration;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Add configuration from appsettings.json files
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
builder.Configuration.AddJsonFile($"appsettings.{builder.HostEnvironment.Environment}.json", optional: true, reloadOnChange: true);

// Configure API settings
builder.Services.Configure<ApiSettings>(builder.Configuration.GetSection("ApiSettings"));

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// Register API service with configuration-based base URL
builder.Services.AddScoped<HttpClient>(sp => new HttpClient());
builder.Services.AddScoped<IApiService, ApiService>();

// Register services for dependency injection
builder.Services.AddScoped<IAudioService, AudioService>();
builder.Services.AddScoped<IStorageService, LocalStorageService>();
builder.Services.AddScoped<IGameStorageService, GameStorageService>();
builder.Services.AddScoped<IGameService, GameService>();
builder.Services.AddScoped<IThemeService, ThemeService>();
builder.Services.AddScoped<IUserService, UserService>();

await builder.Build().RunAsync();
