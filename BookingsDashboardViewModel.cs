using CampusPilot.Models;

namespace CampusPilot.ViewModels;

public class BookingsDashboardViewModel
{
    public IReadOnlyList<ResourceBooking> Bookings { get; set; } = [];
    public IReadOnlyList<CampusResource> Resources { get; set; } = [];
    public string Search { get; set; } = string.Empty;
    public string Status { get; set; } = "All";
    public int Total { get; set; }
    public int Pending { get; set; }
    public int Approved { get; set; }
    public int Completed { get; set; }
}
