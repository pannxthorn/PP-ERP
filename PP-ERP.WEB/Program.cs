using PP_ERP.WEB;
using PP_ERP.WEB.Components;
using Syncfusion.Blazor;

var builder = WebApplication.CreateBuilder(args);

// Syncfusion license: the key is read from config (user-secrets, env var Syncfusion__LicenseKey,
// or a local appsettings file) and is never committed. Without it Syncfusion shows its trial banner.
var syncfusionLicenseKey = builder.Configuration["Syncfusion:LicenseKey"];
if (!string.IsNullOrWhiteSpace(syncfusionLicenseKey))
{
    Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(syncfusionLicenseKey);
}

// Add services to the container.
builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

builder.Services.AddSyncfusionBlazor();
// Thai text for Syncfusion grid/pager/dropdowns (UI is Thai-only)
builder.Services.AddSingleton(typeof(ISyncfusionStringLocalizer), typeof(PP_ERP.WEB.Services.Ui.SyncfusionThaiLocalizer));
builder.Services.AddHttpClient();

// Services
builder.Services.AddWebServices();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
   .AddInteractiveServerRenderMode();

app.Run();
