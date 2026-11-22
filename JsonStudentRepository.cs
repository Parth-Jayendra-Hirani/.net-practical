using System.Text.Json;
using CampusStudentRecords.Api.Contracts;
using CampusStudentRecords.Api.Errors;
using CampusStudentRecords.Api.Models;

namespace CampusStudentRecords.Api.Repositories;

// A local JSON file replaces SQL Server for a zero-database lab setup.
// The semaphore protects file reads/writes against concurrent API requests.
public sealed class JsonStudentRepository : IStudentRepository
{
    private readonly string _filePath;
    private readonly SemaphoreSlim _mutex = new(1, 1);
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    public JsonStudentRepository(IWebHostEnvironment environment)
    {
        var dataDirectory = Path.Combine(environment.ContentRootPath, "App_Data");
        Directory.CreateDirectory(dataDirectory);
        _filePath = Path.Combine(dataDirectory, "students.json");

        // The file is created on first use; provided demo entries are editable.
        if (!File.Exists(_filePath))
        {
            var examples = new List<StudentRecord>
            {
                new() { Id = 1, EnrollmentNumber = "CE-26021", FullName = "Aarav Mehta",
                    Email = "aarav.mehta@example.edu", Department = "Computer Engineering",
                    Semester = 5, Status = "Active" },
                new() { Id = 2, EnrollmentNumber = "IT-26018", FullName = "Nisha Patel",
                    Email = "nisha.patel@example.edu", Department = "Information Technology",
                    Semester = 3, Status = "On Leave" },
                new() { Id = 3, EnrollmentNumber = "AI-26007", FullName = "Riya Desai",
                    Email = "riya.desai@example.edu", Department = "AI & Data Science",
                    Semester = 7, Status = "Active" }
            };
            File.WriteAllText(_filePath, JsonSerializer.Serialize(examples, _jsonOptions));
        }
    }

    public async Task<IReadOnlyList<StudentRecord>> GetAllAsync()
    {
        await _mutex.WaitAsync();
        try { return (await ReadUnsafeAsync()).OrderBy(s => s.Id).ToList(); }
        finally { _mutex.Release(); }
    }

    public async Task<StudentRecord?> GetByIdAsync(int id)
    {
        await _mutex.WaitAsync();
        try { return (await ReadUnsafeAsync()).FirstOrDefault(s => s.Id == id); }
        finally { _mutex.Release(); }
    }

    public async Task<StudentRecord> AddAsync(StudentRequest request)
    {
        await _mutex.WaitAsync();
        try
        {
            var records = await ReadUnsafeAsync();
            RejectDuplicate(records, request.EnrollmentNumber, exceptId: null);

            var student = ToRecord(request);
            student.Id = records.Count == 0 ? 1 : records.Max(s => s.Id) + 1;
            records.Add(student);
            await WriteUnsafeAsync(records);
            return student;
        }
        finally { _mutex.Release(); }
    }

    public async Task<StudentRecord?> UpdateAsync(int id, StudentRequest request)
    {
        await _mutex.WaitAsync();
        try
        {
            var records = await ReadUnsafeAsync();
            var existing = records.FirstOrDefault(s => s.Id == id);
            if (existing is null) return null;

            RejectDuplicate(records, request.EnrollmentNumber, exceptId: id);
            existing.EnrollmentNumber = request.EnrollmentNumber.Trim();
            existing.FullName = request.FullName.Trim();
            existing.Email = request.Email.Trim();
            existing.Department = request.Department.Trim();
            existing.Semester = request.Semester;
            existing.Status = request.Status;
            await WriteUnsafeAsync(records);
            return existing;
        }
        finally { _mutex.Release(); }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await _mutex.WaitAsync();
        try
        {
            var records = await ReadUnsafeAsync();
            var removed = records.RemoveAll(s => s.Id == id);
            if (removed == 0) return false;
            await WriteUnsafeAsync(records);
            return true;
        }
        finally { _mutex.Release(); }
    }

    private async Task<List<StudentRecord>> ReadUnsafeAsync()
    {
        var json = await File.ReadAllTextAsync(_filePath);
        return JsonSerializer.Deserialize<List<StudentRecord>>(json, _jsonOptions) ?? [];
    }

    private async Task WriteUnsafeAsync(List<StudentRecord> records)
    {
        // A temporary file prevents partially-written student records.
        var tempFile = _filePath + ".tmp";
        await File.WriteAllTextAsync(tempFile,
            JsonSerializer.Serialize(records, _jsonOptions));
        File.Move(tempFile, _filePath, overwrite: true);
    }

    private static StudentRecord ToRecord(StudentRequest request) => new()
    {
        EnrollmentNumber = request.EnrollmentNumber.Trim(),
        FullName = request.FullName.Trim(),
        Email = request.Email.Trim(),
        Department = request.Department.Trim(),
        Semester = request.Semester,
        Status = request.Status,
        RegisteredAtUtc = DateTime.UtcNow
    };

    private static void RejectDuplicate(List<StudentRecord> records,
        string enrollmentNumber, int? exceptId)
    {
        if (records.Any(s => s.Id != exceptId &&
            s.EnrollmentNumber.Equals(enrollmentNumber.Trim(),
                StringComparison.OrdinalIgnoreCase)))
        {
            throw new DuplicateEnrollmentException(enrollmentNumber.Trim());
        }
    }
}
