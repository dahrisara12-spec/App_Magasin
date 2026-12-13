using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace App_Magasin.Data
{
    // Contexte Identity (Code First) : tables AspNetUsers, AspNetRoles, AspNetUserRoles...
    // Il utilise la même base BD_Magasin que MagasinContext (Database First).
    public class MagasinIdentityContext : IdentityDbContext<ApplicationUser>
    {
        public MagasinIdentityContext(DbContextOptions<MagasinIdentityContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }
    }
}
