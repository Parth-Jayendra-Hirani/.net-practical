using System.ComponentModel.DataAnnotations;

namespace CampusStudentRecords.Api.Contracts;

// Separate request model: clients cannot set Id or RegisteredAtUtc.
public sealed class StudentRequest
{
    [Required, StringLength(24, MinimumLength = 3)]
    public string EnrollmentNumber { get; set; } = string.Empty;

    [Required, StringLength(80, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(120)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string Department { get; set; } = string.Empty;

    [Range(1, 8)]
    public int Semester { get; set; }

    [Required, RegularExpression("^(Active|On Leave|Graduated)$",
        ErrorMessage = "Status must be Active, On Leave or Graduated.")]
    public string Status { get; set; } = "Active";
}
