using BSUIR_Tsepkov.PigGame.Client.Services;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddSingleton<GameClient>();

await builder.Build().RunAsync();
