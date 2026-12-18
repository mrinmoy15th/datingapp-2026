using API.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace API.Data
{
    public class AppDbContext(DbContextOptions options) : IdentityDbContext<AppUser>(options)
    {
        public DbSet<Member> Members { get; set; }
        public DbSet<Photo> Photos { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<IdentityRole>().HasData(
                new IdentityRole
                {
                    Id = "member-id", Name="Member", NormalizedName="MEMBER", ConcurrencyStamp = "7e08811e-a216-4a13-bd75-97ccb3a472a9"
                },
                new IdentityRole
                {
                    Id = "moderator-id", Name="Moderator", NormalizedName="MODERATOR", ConcurrencyStamp = "bf8e65fd-a3a9-46fb-9346-4fb5ecf46651"
                },
                new IdentityRole
                {
                    Id = "admin-id", Name="Admin", NormalizedName="ADMIN",  ConcurrencyStamp = "6b4b30ad-a084-411b-ad34-230c6ed7bdcf"
                }
            );
        }
        
    }
}