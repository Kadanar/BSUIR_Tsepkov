using BSUIR_Tsepkov.PigGame.Components;
using BSUIR_Tsepkov.PigGame.Game;
using BSUIR_Tsepkov.PigGame.Hubs;
using BSUIR_Tsepkov.PigGame.Shared;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();

// SignalR и игровая логика на сервере
builder.Services.AddSignalR();
builder.Services.AddSingleton<IDice, Dice>();
builder.Services.AddSingleton<GameManager>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(BSUIR_Tsepkov.PigGame.Client._Imports).Assembly);

app.MapHub<GameHub>(GameHubMethods.HubUrl);

app.Run();
