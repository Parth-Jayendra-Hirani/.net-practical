using System.ComponentModel.DataAnnotations;

namespace CampusPilot.Models;

public class BookingInput : IValidatableObject
{
    [Range(1, int.MaxValue, ErrorMessage = "Choose a campus resource.")]
    public int CampusResourceId { get; set; }

    [Required, StringLength(70, MinimumLength = 2)]
    public string StudentName { get; set; } = string.Empty;

    [Required, RegularExpression(@"^[A-Za-z0-9/-]{4,20}$",
        ErrorMessage = "Use 4-20 letters, digits, / or -.")]
    public string EnrollmentNumber { get; set; } = string.Empty;

    [Required, StringLength(200, MinimumLength = 8)]
    public string Purpose { get; set; } = string.Empty;

    public DateTime StartAt { get; set; }
    public DateTime EndAt { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartAt <= DateTime.Now)
            yield return new ValidationResult("Choose a future start time.", [nameof(StartAt)]);
        if (EndAt <= StartAt)
            yield return new ValidationResult("End must be after start.", [nameof(EndAt)]);
        if (EndAt > StartAt && EndAt - StartAt > TimeSpan.FromHours(8))
            yield return new ValidationResult("Bookings cannot exceed eight hours.", [nameof(EndAt)]);
    }
}

public class BookingStatusInput
{
    [Required]
    [RegularExpression("^(Approved|Declined|Completed)$",
        ErrorMessage = "Use Approved, Declined or Completed.")]
    public string Status { get; set; } = string.Empty;
}
