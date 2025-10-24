using Recruitment.DAL;
using Recruitment.DAL.IRecruitmentRepo;
using Recruitment.DAL.RecruitmentRepo;
using Recruitment.UI.Components;
using MudBlazor.Services;
using Blazored.Toast;
using SessionManager.ISessionManager;
using SessionManager.SessionManager;
using Recruitment.UI.Configuration;
using Recruitment.BLL.IRecruitmentService;
using Recruitment.BLL.RecruitmentService;
using MudBlazor;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddServerSideBlazor().AddHubOptions(options =>
{
    options.MaximumReceiveMessageSize = 104857600; //100MB 
    //options.ClientTimeoutInterval = TimeSpan.FromMinutes(15); // default 30s
    //options.HandshakeTimeout = TimeSpan.FromMinutes(2); // default 15s
    //options.KeepAliveInterval = TimeSpan.FromSeconds(30); // send ping every 30s
    //options.MaximumParallelInvocationsPerClient = 10;
});
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(120);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddBlazorBootstrap();
builder.Services.AddBlazoredToast();


builder.Services.AddMudServices(config => 
{ 
    config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.BottomRight; 
    config.SnackbarConfiguration.HideTransitionDuration = 200; 
    config.SnackbarConfiguration.ShowTransitionDuration = 200; 
    config.SnackbarConfiguration.VisibleStateDuration = 3000; 
    config.SnackbarConfiguration.SnackbarVariant = Variant.Filled; 
});

builder.Services.AddScoped<DataAccessManager>(provider =>
{
    var config = provider.GetRequiredService<IConfiguration>();
    return new DataAccessManager(config);
});
builder.Services.AddTransient<ISessionStorageService, SessionStorageService>();
builder.Services.AddTransient<IRequisitionRepo, RequisitionRepo>();
builder.Services.AddTransient<IEmailService, EmailService>();
builder.Services.AddScoped<IdleService>();
builder.Services.AddTransient<ISR_ManagementRepo, SR_ManagementRepo>();
builder.Services.AddHttpClient<IAdminAuthService, AdminAuthService>();
builder.Services.AddSingleton<AuthStateProvider>();
builder.Services.AddSingleton<ResizeImg>();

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

app.MapFileUploadApi();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
