using EmployeeManagement.DTOs;
using EmployeeManagement.Models;

namespace EmployeeManagement.Services
{
    public interface IEmployeeService
    {
        Task<List<Employee>> GetAllAsync(string? search);

        Task<Employee?> GetByIdAsync(Guid id);

        Task<Employee> CreateAsync(EmployeeDto dto);

        Task<Employee?> UpdateAsync(Guid id, EmployeeDto dto);

        Task<bool> DeleteAsync(Guid id);

    }
}
