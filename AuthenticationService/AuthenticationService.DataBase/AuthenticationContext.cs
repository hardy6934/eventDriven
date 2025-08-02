using AuthenticationService.DataBase.Entities;
using Microsoft.EntityFrameworkCore; 
using AuthenticationService.Core.Enums; 

namespace AuthenticationService.DataBase
{
    public class AuthenticationContext : DbContext
    {
        public DbSet<Account> Accounts { get; set; } 
        public DbSet<RefreshToken> RefreshTokens { get; set; } 
        public DbSet<Role> Roles { get; set; } 

        public AuthenticationContext(DbContextOptions<AuthenticationContext> options)
            : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Account>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Role>()
                .HasIndex(u => u.Name)
                .IsUnique();
             
        }

    }

}
