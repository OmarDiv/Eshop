using Identity.Data;
using Identity.Models;
using Microsoft.AspNetCore.Builder;
using Shared.Data;

namespace Identity
{
    public static class IdentityModule
    {
        public static IServiceCollection AddIdentityModule(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<IdentityModuleDbContext>(options =>
            {
                options.UseNpgsql(configuration.GetConnectionString("Database"));
                options.UseOpenIddict();
            });

            services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                // Password policy
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;

                // Lockout
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;

                // User
                options.User.RequireUniqueEmail = true;

                // Sign-in
                options.SignIn.RequireConfirmedEmail = false; // Set to true in production
            })
            .AddEntityFrameworkStores<IdentityModuleDbContext>()
            .AddDefaultTokenProviders();

            return services;
        }

        public static async Task<IApplicationBuilder> UseIdentityModuleAsync(this IApplicationBuilder app)
        {
            await app.UseMigrationAsync<IdentityModuleDbContext>();
            return app;
        }
    }
}
