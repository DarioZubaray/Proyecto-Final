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
builder.Services.AddScoped<LanguageService>();
builder.Services.AddScoped<BLL.Interfaces.IStudentBLL>(_ => BLL.Helpers.ServiceLocatorBLL.CreateStudentBLL());
builder.Services.AddScoped<BLL.Interfaces.IUserBLL>(_ => BLL.Helpers.ServiceLocatorBLL.CreateUserBLL());
builder.Services.AddScoped<BLL.Interfaces.IRoleBLL>(_ => BLL.Helpers.ServiceLocatorBLL.CreateRoleBLL());
builder.Services.AddScoped<BLL.Interfaces.IClassroomBLL>(_ => BLL.Helpers.ServiceLocatorBLL.CreateClassroomBLL());
builder.Services.AddScoped<BLL.Interfaces.ICourseBLL>(_ => BLL.Helpers.ServiceLocatorBLL.CreateCourseBLL());
builder.Services.AddScoped<BLL.Interfaces.IEnrollmentBLL>(_ => BLL.Helpers.ServiceLocatorBLL.CreateEnrollmentBLL());
builder.Services.AddScoped<BLL.Interfaces.IAttendanceBLL>(_ => BLL.Helpers.ServiceLocatorBLL.CreateAttendanceBLL());
builder.Services.AddScoped<BLL.Interfaces.IEvaluationBLL>(_ => BLL.Helpers.ServiceLocatorBLL.CreateEvaluationBLL());
builder.Services.AddScoped<BLL.Interfaces.ITicketBLL>(_ => BLL.Helpers.ServiceLocatorBLL.CreateTicketBLL());
builder.Services.AddScoped<BLL.Interfaces.IActivityBLL>(_ => BLL.Helpers.ServiceLocatorBLL.CreateActivityBLL());
builder.Services.AddScoped<BLL.Interfaces.IIntegrityBLL>(_ => BLL.Helpers.ServiceLocatorBLL.CreateIntegrityBLL());
builder.Services.AddScoped<BLL.Interfaces.IBackupBLL>(_ => BLL.Helpers.ServiceLocatorBLL.CreateBackupBLL());
builder.Services.AddScoped<BLL.Interfaces.IReportBLL>(_ => BLL.Helpers.ServiceLocatorBLL.CreateReportBLL());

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
