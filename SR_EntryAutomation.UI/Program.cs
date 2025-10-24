using Blazored.Toast;
using MudBlazor.Services;
using Recruitment.DAL;
using Recruitment.DAL.IRecruitmentRepo;
using Recruitment.DAL.RecruitmentRepo;
using SR_EntryAutomation.UI.Components;
using SR_EntryAutomation.UI.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddServerSideBlazor().AddHubOptions(options =>
{
    options.MaximumReceiveMessageSize = 10485760; //10MB 
});
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddBlazorBootstrap();
builder.Services.AddBlazoredToast();
builder.Services.AddMudServices();

builder.Services.AddScoped<DataAccessManager>();
builder.Services.AddTransient<ISR_ManagementRepo, SR_ManagementRepo>();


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
