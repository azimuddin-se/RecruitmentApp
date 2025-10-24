using FactoryRecruitmentApp.Components;
using MudBlazor.Services;
using Recruitment.DAL;
using Recruitment.DAL.IRecruitmentRepo;
using Recruitment.DAL.RecruitmentRepo;
using SessionManager.ISessionManager;
using SessionManager.SessionManager;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddScoped<DataAccessManager>(provider =>
{
    var config = provider.GetRequiredService<IConfiguration>();
    return new DataAccessManager(config);
});
builder.Services.AddTransient<ISessionStorageService, SessionStorageService>();
builder.Services.AddTransient<ISnglRecruitmentRepo, SnglRecruitmentRepo>();
builder.Services.AddTransient<IRequisitionRepo, RequisitionRepo>();

builder.Services.AddMudServices();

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
