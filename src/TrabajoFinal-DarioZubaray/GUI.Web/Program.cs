using BE.Properties;
using BLL.Helpers;
using GUI.Web.Components;
using GUI.Web.Services;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped<SessionAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<SessionAuthStateProvider>());
builder.Services.AddScoped<TabManagerService>();
builder.Services.AddScoped<DialogService>();
builder.Services.AddScoped<ToastService>();
builder.Services.AddScoped<ThemeService>();
builder.Services.AddScoped<BLL.Interfaces.IStudentBLL>(_ => BLL.Helpers.ServiceLocatorBLL.CreateStudentBLL());
builder.Services.AddScoped<BLL.Interfaces.IUserBLL>(_ => BLL.Helpers.ServiceLocatorBLL.CreateUserBLL());
builder.Services.AddScoped<BLL.Interfaces.IRoleBLL>(_ => BLL.Helpers.ServiceLocatorBLL.CreateRoleBLL());
builder.Services.AddScoped<BLL.Interfaces.IClassroomBLL>(_ => BLL.Helpers.ServiceLocatorBLL.CreateClassroomBLL());

CultureHelperBLL.SetCulture(AppPreferencesBLL.LastLanguage);
Resources.Culture = new System.Globalization.CultureInfo(AppPreferencesBLL.LastLanguage);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
