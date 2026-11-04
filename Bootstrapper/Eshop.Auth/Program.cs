using Identity;
using Identity.Data;
using Identity.Models;
using Eshop.Auth.Data;
using Serilog;
using Microsoft.AspNetCore.Identity;
using static OpenIddict.Abstractions.OpenIddictConstants;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, configuration) =>
{
    configuration.ReadFrom.Configuration(context.Configuration);
});

// --- Identity Module ---
builder.Services.AddIdentityModule(builder.Configuration);

// --- OpenIddict ---
builder.Services.AddOpenIddict()
    .AddCore(options =>
    {
        options.UseEntityFrameworkCore()
               .UseDbContext<IdentityModuleDbContext>();
    })
    .AddServer(options =>
    {
        // Enable the required endpoints
        options.SetAuthorizationEndpointUris("/connect/authorize")
               .SetTokenEndpointUris("/connect/token")
               .SetUserInfoEndpointUris("/connect/userinfo")
               .SetEndSessionEndpointUris("/connect/logout");

        // Enable the Authorization Code flow with PKCE
        options.AllowAuthorizationCodeFlow()
               .RequireProofKeyForCodeExchange();

        // Enable the Refresh Token flow
        options.AllowRefreshTokenFlow();

        // Register scopes
        options.RegisterScopes(
            Scopes.OpenId,
            Scopes.Profile,
            Scopes.Email,
            "eshop_api");

        // Token lifetimes
        options.SetAccessTokenLifetime(TimeSpan.FromHours(1));
        options.SetRefreshTokenLifetime(TimeSpan.FromDays(14));

        // Development signing and encryption credentials
        options.AddDevelopmentEncryptionCertificate()
               .AddDevelopmentSigningCertificate();

        // Use JWT access tokens
        options.DisableAccessTokenEncryption();

        // Register the ASP.NET Core host
        var aspNetCoreBuilder = options.UseAspNetCore()
               .EnableAuthorizationEndpointPassthrough()
               .EnableTokenEndpointPassthrough()
               .EnableUserInfoEndpointPassthrough()
               .EnableEndSessionEndpointPassthrough();

        if (builder.Environment.IsDevelopment())
        {
            aspNetCoreBuilder.DisableTransportSecurityRequirement();
        }
    })
    .AddValidation(options =>
    {
        options.UseLocalServer();
        options.UseAspNetCore();
    });

// --- Razor Pages & MVC ---
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();

// --- Email Sender (dev only) ---
builder.Services.AddTransient<Microsoft.AspNetCore.Identity.UI.Services.IEmailSender, Eshop.Auth.Services.DevEmailSender>();

// --- Auth Data Seeder ---
builder.Services.AddHostedService<AuthDataSeeder>();

var app = builder.Build();

// --- Middleware Pipeline ---
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSerilogRequestLogging();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.MapControllers();

// Run Identity migrations and seed data
await app.UseIdentityModuleAsync();

app.Run();
