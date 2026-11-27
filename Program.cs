using CampusPilot.Data;
using CampusPilot.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<BookingService>();

var dataDirectory = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
Directory.CreateDirectory(dataDirectory);
var databasePath = Path.Combine(dataDirectory, "campuspilot.db");
builder.Services.AddDbContext<CampusDbContext>(options =>
    options.UseSqlite($"Data Source={databasePath}"));

var app = builder.Build();
app.UseStaticFiles();
app.UseRouting();
app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=ResourceBookings}/{action=Index}/{id?}");

// Create the local SQLite database and populate only the resource catalog.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CampusDbContext>();
    await db.Database.EnsureCreatedAsync();
    await CampusSeed.SeedAsync(db);
}

app.Run();
