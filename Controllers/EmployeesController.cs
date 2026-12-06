using EmployeeManagement.DTOs;
using EmployeeManagement.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly EmployeeService _service;
        public EmployeesController(EmployeeService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? search)
        {
            var employees = await _service.GetAllAsync(search);
            return Ok(employees);
        }

        [HttpGet("id")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var employee = await _service.GetByIdAsync(id);

            if (employee is null)
                return NotFound(new { message = "Employee not found." });

            return Ok(employee);
        }

        [HttpPost]
        public async Task<IActionResult> Create(EmployeeDto dto)
        {
            try
            {
                var employee = await _service.CreateAsync(dto);

                return Ok(employee);
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    message = "Could not create employee. Check whether the email already exists."
                });
            }
        }

        [HttpPut("{uid:guid}")]
        public async Task<IActionResult> Update(Guid uid, EmployeeDto dto)
        {
            try
            {
                var employee = await _service.UpdateAsync(uid, dto);

                if (employee is null)
                    return NotFound(new { message = "Employee not found." });

                return Ok(employee);
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    message = "Could not update employee. Check whether the email already exists."
                });
            }
        }

        [HttpDelete("{uid:guid}")]
        public async Task<IActionResult> Delete(Guid uId)
        {
            var deleted = await _service.DeleteAsync(uId);

            if (!deleted)
                return NotFound(new { message = "Employee not found." });

            return NoContent();
        }
    }
}
