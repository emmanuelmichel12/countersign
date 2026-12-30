using Microsoft.EntityFrameworkCore;
using Countersign.Core.Entities;

namespace Countersign.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Asset> Assets { get; set; }
        public DbSet<Site> Sites { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Site>(site =>
            {
                site.Property(s => s.Name).HasMaxLength(120);
                site.HasIndex(s => s.Name).IsUnique();
            });

            modelBuilder.Entity<Asset>(asset =>
            {
                asset.Property(a => a.SerialNumber).HasMaxLength(100);
                asset.Property(a => a.Name).HasMaxLength(120);
                asset.Property(a => a.Type).HasMaxLength(50);

                // Store the enum as text ("Operational") instead of a number
                asset.Property(a => a.Status).HasConversion<string>().HasMaxLength(50);

                asset.HasIndex(a => a.SerialNumber).IsUnique();
                asset.HasIndex(a => new { a.SiteId, a.Status });

                // Block deleting a site that still has assets
                asset.HasOne(a => a.Site)
                    .WithMany()
                    .HasForeignKey(a => a.SiteId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

    }
}