using CampusPilot.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusPilot.Data;

public class CampusDbContext(DbContextOptions<CampusDbContext> options) : DbContext(options)
{
    public DbSet<CampusResource> Resources => Set<CampusResource>();
    public DbSet<ResourceBooking> Bookings => Set<ResourceBooking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ResourceBooking>()
            .HasOne(booking => booking.Resource)
            .WithMany()
            .HasForeignKey(booking => booking.CampusResourceId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ResourceBooking>()
            .HasIndex(booking => new { booking.CampusResourceId, booking.StartAt, booking.EndAt });
    }
}
