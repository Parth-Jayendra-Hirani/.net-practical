using CampusStudentRecords.Api.Contracts;
using CampusStudentRecords.Api.Models;
using CampusStudentRecords.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CampusStudentRecords.Api.Controllers;

[ApiController]
[Route("api/students")]
public sealed class StudentsController(IStudentRepository repository) : ControllerBase
{
    // GET /api/students?search=aarav&semester=5
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StudentRecord>>> List(
        [FromQuery] string? search, [FromQuery] int? semester)
    {
        var students = await repository.GetAllAsync();
        var query = students.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(s => s.FullName.Contains(term,
                StringComparison.OrdinalIgnoreCase) ||
                s.EnrollmentNumber.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                s.Department.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (semester.HasValue)
            query = query.Where(s => s.Semester == semester.Value);

        return Ok(query.ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentRecord>> Get(int id)
    {
        var student = await repository.GetByIdAsync(id);
        return student is null
            ? NotFound(new { message = $"No student exists with ID {id}." })
            : Ok(student);
    }

    [HttpGet("summary")]
    public async Task<IActionResult> Summary()
    {
        var students = await repository.GetAllAsync();
        return Ok(new
        {
            totalStudents = students.Count,
            activeStudents = students.Count(s => s.Status == "Active"),
            departments = students.Select(s => s.Department).Distinct().Count(),
            bySemester = students.GroupBy(s => s.Semester)
                .OrderBy(group => group.Key)
                .Select(group => new { semester = group.Key, count = group.Count() })
        });
    }

    [HttpPost]
    public async Task<ActionResult<StudentRecord>> Create([FromBody] StudentRequest request)
    {
        var student = await repository.AddAsync(request);
        return CreatedAtAction(nameof(Get), new { id = student.Id }, student);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<StudentRecord>> Update(int id,
        [FromBody] StudentRequest request)
    {
        var student = await repository.UpdateAsync(id, request);
        return student is null
            ? NotFound(new { message = $"No student exists with ID {id}." })
            : Ok(student);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        return await repository.DeleteAsync(id)
            ? NoContent()
            : NotFound(new { message = $"No student exists with ID {id}." });
    }
}
