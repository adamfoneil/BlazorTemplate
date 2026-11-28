using AuthExtensions;
using Database;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Radzen;
using ShambleLog.Core;
using ShambleLog.Core.Middleware;
using ShambleLog.Core.Queries;
using ShambleLog.PostgreSQL;
using Web;
using Web.Components;
using Web.Components.Account;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddShambleLog<ApplicationDbContext>(config => config
    .TrackEFCoreQueries()
    .WithRetentionPeriod(new() { DeleteAfter = TimeSpan.FromDays(2), Interval = TimeSpan.FromHours(12) })
    .WithHttpRequestLogging()
    .WithIdentityUser());

// Shamblelog UI components
builder.Services.AddTransient<LogQuery, PostgreSQLLogQuery>();
builder.Services.AddTransient<CategorySummaryQuery>();
builder.Services.AddTransient<CategoryLevelQuery>();
builder.Services.AddTransient<ScopedQueryRunner>();
builder.Services.AddTransient<EFCoreMetricsQuery>();

builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddRadzenComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddCurrentUserInfo<ApplicationUser, ApplicationUserClaimsFactory>();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

var (connectionName, connectionString) = DbFactory.GetConnectionInfo(args, builder.Configuration);
builder.Services.Configure<DbConnectionInfo>(opt => opt.ConnectionName = connectionName);
builder.Services.AddDbContextFactory<ApplicationDbContext>(options => options.UseNpgsql(connectionString), ServiceLifetime.Singleton);
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentityCore<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = true;
        options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddClaimsPrincipalFactory<ApplicationUserClaimsFactory>() // custom claims factory here
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Add additional endpoints required by the Identity /Account Razor components.
app.MapAdditionalIdentityEndpoints();

app.Run();
