using CampusPilot.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusPilot.Data;

public static class CampusSeed
{
    public static async Task SeedAsync(CampusDbContext db)
    {
        if (await db.Resources.AnyAsync()) return;
        db.Resources.AddRange(
            new CampusResource { Name = "Innovation Lab", Location = "Block C · Level 2", Kind = "Workspace", Capacity = 16 },
            new CampusResource { Name = "Robotics Workbench", Location = "Tech Centre · Bay 04", Kind = "Equipment", Capacity = 4 },
            new CampusResource { Name = "Media Recording Booth", Location = "Library · Studio 1", Kind = "Studio", Capacity = 3 },
            new CampusResource { Name = "Seminar Pod A", Location = "Academic Wing · Level 1", Kind = "Meeting", Capacity = 10 },
            new CampusResource { Name = "3D Printer Station", Location = "Fabrication Lab · F2", Kind = "Equipment", Capacity = 2 });
        await db.SaveChangesAsync();
    }
}
