using Identity.Data;
using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Eshop.Auth.Data
{
    public class AuthDataSeeder : IHostedService
    {
        private readonly IServiceProvider _serviceProvider;

        public AuthDataSeeder(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            await using var scope = _serviceProvider.CreateAsyncScope();

            var context = scope.ServiceProvider.GetRequiredService<IdentityModuleDbContext>();
            await context.Database.EnsureCreatedAsync(cancellationToken);

            await SeedScopesAsync(scope.ServiceProvider, cancellationToken);
            await SeedClientsAsync(scope.ServiceProvider, cancellationToken);
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        private static async Task SeedScopesAsync(IServiceProvider provider, CancellationToken cancellationToken)
        {
            var scopeManager = provider.GetRequiredService<IOpenIddictScopeManager>();

            if (await scopeManager.FindByNameAsync("eshop_api", cancellationToken) is null)
            {
                await scopeManager.CreateAsync(new OpenIddictScopeDescriptor
                {
                    Name = "eshop_api",
                    DisplayName = "EShop API",
                    Resources =
                    {
                        "eshop_api_resource"
                    }
                }, cancellationToken);
            }
        }

        private static async Task SeedClientsAsync(IServiceProvider provider, CancellationToken cancellationToken)
        {
            var applicationManager = provider.GetRequiredService<IOpenIddictApplicationManager>();

            var client = await applicationManager.FindByClientIdAsync("eshop-web", cancellationToken);

            var redirectUris = new[]
            {
                new Uri("http://localhost:3000/callback"),
                new Uri("https://oauth.pstmn.io/v1/callback"),           // Postman
                new Uri("https://oauth.apidog.com/oauth/callback"),      // Apidog Web/Cloud
                new Uri("http://127.0.0.1:44044/callback")              // Apidog Desktop local listener
            };

            if (client is null)
            {
                await applicationManager.CreateAsync(new OpenIddictApplicationDescriptor
                {
                    ClientId = "eshop-web",
                    DisplayName = "EShop Web Application",
                    ClientType = ClientTypes.Public,

                    RedirectUris =
                    {
                        redirectUris[0],
                        redirectUris[1],
                        redirectUris[2],
                        redirectUris[3]
                    },

                    PostLogoutRedirectUris =
                    {
                        new Uri("http://localhost:3000")
                    },

                    Permissions =
                    {
                        // Endpoints
                        Permissions.Endpoints.Authorization,
                        Permissions.Endpoints.Token,
                        Permissions.Endpoints.EndSession,

                        // Grant types
                        Permissions.GrantTypes.AuthorizationCode,
                        Permissions.GrantTypes.RefreshToken,

                        // Response types
                        Permissions.ResponseTypes.Code,

                        // Scopes
                        Permissions.Scopes.Email,
                        Permissions.Scopes.Profile,
                        Permissions.Prefixes.Scope + "eshop_api"
                    },

                    Requirements =
                    {
                        Requirements.Features.ProofKeyForCodeExchange
                    }
                }, cancellationToken);
            }
            else
            {
                // Update redirect URIs to ensure Postman & Apidog are both supported
                var descriptor = new OpenIddictApplicationDescriptor();
                await applicationManager.PopulateAsync(descriptor, client, cancellationToken);

                foreach (var uri in redirectUris)
                {
                    if (!descriptor.RedirectUris.Contains(uri))
                    {
                        descriptor.RedirectUris.Add(uri);
                    }
                }

                await applicationManager.UpdateAsync(client, descriptor, cancellationToken);
            }
        }
    }
}
