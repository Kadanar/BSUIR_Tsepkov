using System.Text.Encodings.Web;
using System.Text.Unicode;
using BSUIR_Tsepkov.UI.Services;
using Microsoft.Extensions.WebEncoders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// Не кодировать кириллицу в разметке
builder.Services.Configure<WebEncoderOptions>(options =>
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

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

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
