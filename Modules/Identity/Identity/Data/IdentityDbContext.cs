using Identity.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Identity.Data
{
    public class IdentityModuleDbContext : IdentityDbContext<ApplicationUser>
    {
        public IdentityModuleDbContext(DbContextOptions<IdentityModuleDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.HasDefaultSchema("identity");

            builder.UseOpenIddict();
        }
    }
}
