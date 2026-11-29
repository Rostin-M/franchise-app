using FranchiseApp.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FranchiseApp.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Franchise> Franchises { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Branch>()
                .HasOne<Franchise>()
                .WithMany()
                .HasForeignKey(b => b.FranchiseId);

            modelBuilder.Entity<Product>()
                .HasOne<Branch>()
                .WithMany()
                .HasForeignKey(p => p.BranchId);
        }
    }
}