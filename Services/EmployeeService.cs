using EmployeeManagement.Data;
using EmployeeManagement.DTOs;
using EmployeeManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly AppDbContext _context;
        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Employee>> GetAllAsync(string? search)
        {
            var query = _context.Employees.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e =>
                    e.Name.Contains(search) ||
                    e.Email.Contains(search) ||
                    e.Department.Contains(search));
            }

            var result = await query.OrderBy(e => e.UId).ToListAsync();

            return result;
        }

        public async Task<Employee?> GetByIdAsync(Guid id)
        {
            return await _context.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.UId == id);
        }

        public async Task<Employee> CreateAsync(EmployeeDto dto)
        {
            var employee = new Employee
            {
                Name = dto.FullName.Trim(),
                Email = dto.Email.Trim(),
                Department = dto.Department.Trim(),
                Salary = dto.Salary
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return employee;
        }

        public async Task<Employee?> UpdateAsync(Guid id, EmployeeDto dto)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee is null)
                return null;

            employee.Name = dto.FullName.Trim();
            employee.Email = dto.Email.Trim();
            employee.Department = dto.Department.Trim();
            employee.Salary = dto.Salary;

            await _context.SaveChangesAsync();

            return employee;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee is null)
                return false;

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
