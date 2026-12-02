using Microsoft.EntityFrameworkCore;
using Ruvelu.Core.Entities;

namespace Ruvelu.Data
{
public class RuveluDbContext : DbContext
{
    public RuveluDbContext(DbContextOptions<RuveluDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<User> Users {get; set;} = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u=> u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u=> u.Username)
                .IsUnique();
        }
}
}