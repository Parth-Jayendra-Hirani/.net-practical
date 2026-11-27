using CampusPilot.Data;
using CampusPilot.Models;
using CampusPilot.Services;
using CampusPilot.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CampusPilot.Controllers;

public class ResourceBookingsController(BookingService service, CampusDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search, string? status = "All")
    {
        var all = await service.ListAsync(null, null);
        var model = new BookingsDashboardViewModel
        {
            Bookings = await service.ListAsync(search, status),
            Resources = await db.Resources.AsNoTracking().OrderBy(r => r.Name).ToListAsync(),
            Search = search ?? string.Empty,
            Status = status ?? "All",
            Total = all.Count,
            Pending = all.Count(b => b.Status == "Pending"),
            Approved = all.Count(b => b.Status == "Approved"),
            Completed = all.Count(b => b.Status == "Completed")
        };
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadResourcesAsync();
        return View(new BookingInput
        {
            StartAt = DateTime.Today.AddDays(1).AddHours(10),
            EndAt = DateTime.Today.AddDays(1).AddHours(11)
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingInput input)
    {
        if (ModelState.IsValid)
        {
            var result = await service.CreateAsync(input);
            if (result.Succeeded)
            {
                TempData["Notice"] = $"Booking #{result.Booking!.Id} submitted successfully.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, result.Error!);
        }
        await LoadResourcesAsync();
        return View(input);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, string status)
    {
        if (status is not ("Approved" or "Declined" or "Completed"))
            return BadRequest("Unknown status.");

        var result = await service.ChangeStatusAsync(id, status);
        TempData[result.Succeeded ? "Notice" : "Warning"] =
            result.Succeeded ? $"Booking #{id} marked {status}." : result.Error;
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadResourcesAsync() =>
        ViewBag.ResourceOptions = new SelectList(await db.Resources.AsNoTracking()
            .Where(r => r.IsActive).OrderBy(r => r.Name).ToListAsync(), "Id", "Name");
}
