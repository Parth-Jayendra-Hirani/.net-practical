namespace CampusStudentRecords.Api.Models;

public sealed class StudentRecord
{
    public int Id { get; set; }
    public string EnrollmentNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public int Semester { get; set; }
    public string Status { get; set; } = "Active";
    public DateTime RegisteredAtUtc { get; set; } = DateTime.UtcNow;
}
