using System.Text.Encodings.Web;
using System.Text.Unicode;
using BSUIR_Tsepkov.UI.Middleware;
using BSUIR_Tsepkov.UI.Models;
using BSUIR_Tsepkov.UI.Services;
using BSUIR_Tsepkov.UI.Services.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Extensions.WebEncoders;
using Serilog;
using Serilog.Filters;

var builder = WebApplication.CreateBuilder(args);

// Serilog: всё пишется в консоль, а в файл попадают только записи компонента LogMiddleware
builder.Host.UseSerilog((context, config) => config
    .ReadFrom.Configuration(context.Configuration)
    .WriteTo.Console()
    .WriteTo.Logger(lc => lc
        .Filter.ByIncludingOnly(Matching.FromSource<LogMiddleware>())
        .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)));

builder.Services.AddControllersWithViews(options =>
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);
builder.Services.AddRazorPages(options =>
{
    // Страницы администратора доступны только пользователю с ролью POWER-USER
    options.Conventions.AuthorizeAreaFolder("Admin", "/", "admin");
});

// Не кодировать кириллицу в разметке
builder.Services.Configure<WebEncoderOptions>(options =>
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

builder.Services.AddHttpContextAccessor();

// Параметры Keycloak
builder.Services.Configure<KeycloakData>(builder.Configuration.GetSection("Keycloak"));
var keycloakData = builder.Configuration.GetSection("Keycloak").Get<KeycloakData>()!;

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
    })
    .AddCookie()
    .AddOpenIdConnect(options =>
    {
        options.Authority = $"{keycloakData.Host}/realms/{keycloakData.Realm}";
        options.ClientId = keycloakData.ClientId;
        options.ClientSecret = keycloakData.ClientSecret;
        options.ResponseType = "code";
        options.Scope.Add("openid");
        options.SaveTokens = true;
        options.RequireHttpsMetadata = false; // локальный Keycloak работает по http
        options.MetadataAddress = $"{keycloakData.Host}/realms/{keycloakData.Realm}/.well-known/openid-configuration";
        options.UseTokenLifetime = true;
        options.MapInboundClaims = false;
        options.TokenValidationParameters.NameClaimType = "preferred_username";
        options.TokenValidationParameters.RoleClaimType = "role";
    });

builder.Services.AddAuthorization(opt =>
{
    opt.AddPolicy("admin", p => p.RequireRole("POWER-USER"));
});

builder.Services.AddHttpClient<ITokenAccessor, KeycloakTokenAccessor>();
builder.Services.AddHttpClient<IAuthService, KeycloakAuthService>();

// Адрес сервиса API берётся из appsettings.json
var apiUri = new Uri(builder.Configuration["UriData:ApiUri"]!);
builder.Services.AddHttpClient<IProductService, ApiProductService>(client => client.BaseAddress = apiUri);
builder.Services.AddHttpClient<ICategoryService, ApiCategoryService>(client => client.BaseAddress = apiUri);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseLogMiddleware();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
