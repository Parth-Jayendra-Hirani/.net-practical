namespace CampusStudentRecords.Api.Errors;

public sealed class DuplicateEnrollmentException : Exception
{
    public DuplicateEnrollmentException(string enrollmentNumber)
        : base($"Enrollment number '{enrollmentNumber}' already exists.") { }
}
