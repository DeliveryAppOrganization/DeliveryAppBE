using Delivery.Model.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Delivery.DAL.EF
{
    public class AppDbContext : IdentityDbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<AppUser> AppUsers { get; set; }
        public DbSet<Order> Order { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<AppUser>()
                .HasIndex(u => u.Email)
                .IsUnique();

            builder.Entity<Order>()
                .HasOne(uc => uc.AppUser)
                .WithMany(u => u.Orders)
                .HasForeignKey(uc => uc.AppUserId);

            builder.Entity<Order>()
                .HasIndex(o => o.Id)
                .IsUnique();

            builder.Entity<Order>()
                .HasIndex(o => o.Number)
                .IsUnique();
        }
    }
}
