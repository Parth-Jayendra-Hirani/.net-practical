using CampusStudentRecords.Api.Contracts;
using CampusStudentRecords.Api.Models;

namespace CampusStudentRecords.Api.Repositories;

public interface IStudentRepository
{
    Task<IReadOnlyList<StudentRecord>> GetAllAsync();
    Task<StudentRecord?> GetByIdAsync(int id);
    Task<StudentRecord> AddAsync(StudentRequest request);
    Task<StudentRecord?> UpdateAsync(int id, StudentRequest request);
    Task<bool> DeleteAsync(int id);
}
