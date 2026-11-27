using System.ComponentModel.DataAnnotations;

namespace CampusPilot.Models;

public class ResourceBooking
{
    public int Id { get; set; }
    public int CampusResourceId { get; set; }
    public CampusResource? Resource { get; set; }
    [Required, MaxLength(70)]
    public string StudentName { get; set; } = string.Empty;
    [Required, MaxLength(20)]
    public string EnrollmentNumber { get; set; } = string.Empty;
    [Required, MaxLength(200)]
    public string Purpose { get; set; } = string.Empty;
    public DateTime StartAt { get; set; }
    public DateTime EndAt { get; set; }
    [Required, MaxLength(12)]
    public string Status { get; set; } = "Pending";
    public DateTime SubmittedAt { get; set; } = DateTime.Now;
}
