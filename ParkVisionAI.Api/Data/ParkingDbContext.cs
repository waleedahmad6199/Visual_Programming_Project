using Microsoft.EntityFrameworkCore;
using ParkVisionAI.Shared.Models;

namespace ParkVisionAI.API.Data;

public class ParkingDbContext : DbContext
{
    public ParkingDbContext(DbContextOptions<ParkingDbContext> options) : base(options) { }

    public DbSet<ParkingSlot> ParkingSlots { get; set; }
    public DbSet<ParkingSession> ParkingSessions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // No seed data here — we handle seeding in Program.cs at runtime
    }
}
