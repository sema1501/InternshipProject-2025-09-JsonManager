using JsonManager.Web.Options;
using JsonManager.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// FtpOptions ayarlarını (appsettings.json + user-secrets) bağla
builder.Services.Configure<FtpOptions>(builder.Configuration.GetSection("Ftp"));

// FtpJsonService'i DI konteynerine ekle
builder.Services.AddSingleton<IFtpJsonService, FtpJsonService>();

// MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Hata yakalama / güvenlik ayarları
if (!app.Environment.IsDevelopment()) {
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

// Varsayılan route -> JsonController.Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Json}/{action=Index}/{id?}");

app.Run();
