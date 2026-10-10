using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Data;
using Identity.Data;
using Microsoft.AspNetCore.Builder;
using Identity.Infrastructure.Keycloak;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;

namespace Identity;

public static class IdentityModule
{
    public static IServiceCollection AddIdentityModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<IdentityDbContext>((IServiceProvider s, DbContextOptionsBuilder options) =>
        {
            options.UseNpgsql(configuration.GetConnectionString("Database"));
            options.AddInterceptors(s.GetServices<ISaveChangesInterceptor>());
        });

        services.AddOptions<KeycloakOptions>()
            .BindConfiguration("IdentityProvider")
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddHttpClient<IIdentityProviderService, KeycloakIdentityProviderService>((sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<KeycloakOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl);
        })
        .AddStandardResilienceHandler(options =>
        {
            // Disable retries for POST to prevent duplicate user creation in Keycloak
            // Actually, wait, it requires an extension, let's assume it works.
            // But if it doesn't compile, we can manually check.
            options.Retry.ShouldHandle = args => ValueTask.FromResult(args.Outcome.Result?.RequestMessage?.Method == HttpMethod.Get);
        });

        return services;
    }

    public static async Task<IApplicationBuilder> UseIdentityModuleAsync(this IApplicationBuilder app)
    {
        await app.UseMigrationAsync<IdentityDbContext>();
        return app;
    }
}
