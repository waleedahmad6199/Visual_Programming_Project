using Microsoft.EntityFrameworkCore;
using ParkVisionAI.API.Data;
using ParkVisionAI.Shared.Models;

var builder = WebApplication.CreateBuilder(args);

// Register SQLite DbContext
builder.Services.AddDbContext<ParkingDbContext>(options =>
    options.UseSqlite("Data Source=parking.db"));

var app = builder.Build();

// ─── Database setup & seeding ────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ParkingDbContext>();
    db.Database.EnsureCreated();

    // Seed 10 slots if none exist
    if (!db.ParkingSlots.Any())
    {
        for (int i = 1; i <= 10; i++)
        {
            db.ParkingSlots.Add(new ParkingSlot
            {
                SlotNumber = $"A{i:D2}",
                IsOccupied = false
            });
        }
        db.SaveChanges();
    }
}

// ─── Endpoints ────────────────────────────────────────────────────────────────

// GET /api/parking/slots — returns all slots
app.MapGet("/api/parking/slots", async (ParkingDbContext db) =>
{
    var slots = await db.ParkingSlots.ToListAsync();
    return Results.Ok(slots);
});

// POST /api/parking/enter — assigns the first free slot to a vehicle
app.MapPost("/api/parking/enter", async (ParkingDbContext db) =>
{
    // Find first free slot
    var freeSlot = await db.ParkingSlots
        .Where(s => !s.IsOccupied)
        .OrderBy(s => s.Id)
        .FirstOrDefaultAsync();

    if (freeSlot is null)
        return Results.BadRequest(new { message = "No free slots available." });

    // Mark slot as occupied
    freeSlot.IsOccupied = true;

    // Create a new parking session with a simple token
    var session = new ParkingSession
    {
        VehicleToken = $"VEH-{Guid.NewGuid().ToString()[..8].ToUpper()}",
        SlotId = freeSlot.Id,
        ArrivalTime = DateTime.UtcNow
    };

    db.ParkingSessions.Add(session);
    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        message = $"Vehicle assigned to slot {freeSlot.SlotNumber}.",
        token = session.VehicleToken,
        slot = freeSlot.SlotNumber,
        arrivalTime = session.ArrivalTime
    });
});

// POST /api/parking/exit — frees the latest active session
app.MapPost("/api/parking/exit", async (ParkingDbContext db) =>
{
    // Get the most recent session
    var latestSession = await db.ParkingSessions
        .OrderByDescending(s => s.ArrivalTime)
        .FirstOrDefaultAsync();

    if (latestSession is null)
        return Results.BadRequest(new { message = "No active parking sessions." });

    // Free the slot
    var slot = await db.ParkingSlots.FindAsync(latestSession.SlotId);
    if (slot is not null)
        slot.IsOccupied = false;

    db.ParkingSessions.Remove(latestSession);
    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        message = $"Vehicle {latestSession.VehicleToken} has exited. Slot {slot?.SlotNumber} is now free.",
        token = latestSession.VehicleToken,
        freedSlot = slot?.SlotNumber
    });
});

app.Run();
