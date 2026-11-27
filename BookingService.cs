using CampusPilot.Data;
using CampusPilot.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusPilot.Services;

public record BookingOutcome(ResourceBooking? Booking, string? Error)
{
    public bool Succeeded => Booking is not null && Error is null;
}

public class BookingService(CampusDbContext db)
{
    public async Task<List<ResourceBooking>> ListAsync(string? search, string? status)
    {
        IQueryable<ResourceBooking> query = db.Bookings.Include(b => b.Resource).AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(b => b.StudentName.ToLower().Contains(term) ||
                b.EnrollmentNumber.ToLower().Contains(term) ||
                b.Resource!.Name.ToLower().Contains(term));
        }
        if (!string.IsNullOrWhiteSpace(status) && status != "All")
            query = query.Where(b => b.Status == status);
        return await query.OrderByDescending(b => b.SubmittedAt).ThenByDescending(b => b.Id).ToListAsync();
    }

    public Task<ResourceBooking?> FindAsync(int id) => db.Bookings
        .Include(b => b.Resource).AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);

    public async Task<BookingOutcome> CreateAsync(BookingInput input)
    {
        var resource = await db.Resources.FindAsync(input.CampusResourceId);
        if (resource is null || !resource.IsActive)
            return new(null, "The selected campus resource is unavailable.");

        if (await IsOccupiedAsync(input.CampusResourceId, input.StartAt, input.EndAt))
            return new(null, "That resource is already booked during the selected time slot.");

        var booking = new ResourceBooking
        {
            Resource = resource,
            CampusResourceId = resource.Id,
            StudentName = input.StudentName.Trim(),
            EnrollmentNumber = input.EnrollmentNumber.Trim().ToUpperInvariant(),
            Purpose = input.Purpose.Trim(),
            StartAt = input.StartAt,
            EndAt = input.EndAt
        };
        db.Bookings.Add(booking);
        await db.SaveChangesAsync();
        return new(booking, null);
    }

    public async Task<BookingOutcome> ChangeStatusAsync(int id, string newStatus)
    {
        var booking = await db.Bookings.Include(b => b.Resource)
            .FirstOrDefaultAsync(b => b.Id == id);
        if (booking is null) return new(null, "Booking not found.");

        bool allowed = booking.Status switch
        {
            "Pending" => newStatus is "Approved" or "Declined",
            "Approved" => newStatus == "Completed",
            _ => false
        };
        if (!allowed) return new(null, "This status change is not allowed.");

        if (newStatus == "Approved" &&
            await IsOccupiedAsync(booking.CampusResourceId, booking.StartAt, booking.EndAt, id))
            return new(null, "The time slot is occupied by another active booking.");

        booking.Status = newStatus;
        await db.SaveChangesAsync();
        return new(booking, null);
    }

    private Task<bool> IsOccupiedAsync(int resourceId, DateTime start, DateTime end, int exceptId = 0) =>
        db.Bookings.AnyAsync(b => b.CampusResourceId == resourceId && b.Id != exceptId &&
            (b.Status == "Pending" || b.Status == "Approved") &&
            b.StartAt < end && start < b.EndAt);
}
