using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PerfectEmployeeCRUDDotnet.Data;
using PerfectEmployeeCRUDDotnet.Models;
using PerfectEmployeeCRUDDotnet.Models.Enums;

namespace PerfectEmployeeCRUDDotnet.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<EmployeeController> _logger;

        public EmployeeController(AppDbContext context, ILogger<EmployeeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        #region Read Operations

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("Start: GetAll employees process");
            
            var employees = await _context.Employees.ToListAsync();
            
            _logger.LogInformation("End: GetAll employees process. Count: {Count}", employees.Count);
            return Ok(ApiResponse<List<Employee>>.Success(employees, "Employees retrieved successfully"));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            _logger.LogInformation("Start: GetById employee process for ID: {Id}", id);
            
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
            {
                _logger.LogWarning("End: GetById employee process - ID: {Id} not found", id);
                return NotFound(ApiResponse<Employee>.Error(AppStatusCode.NotFound, "Employee not found"));
            }

            _logger.LogInformation("End: GetById employee process - ID: {Id} found", id);
            return Ok(ApiResponse<Employee>.Success(employee, "Employee retrieved successfully"));
        }

        #endregion

        #region Write Operations

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Employee employee)
        {
            _logger.LogInformation("Start: Create employee process for {FirstName} {LastName}", employee.FirstName, employee.LastName);
            
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            _logger.LogInformation("End: Create employee process. New ID: {Id}", employee.Id);
            return CreatedAtAction(nameof(GetById), new { id = employee.Id }, 
                ApiResponse<Employee>.Success(employee, "Employee created successfully"));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Employee employee)
        {
            _logger.LogInformation("Start: Update employee process for ID: {Id}", id);

            if (id != employee.Id)
            {
                _logger.LogWarning("End: Update employee process - ID mismatch");
                return BadRequest(ApiResponse<Employee>.Error(AppStatusCode.BadRequest, "ID mismatch"));
            }

            _context.Entry(employee).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmployeeExists(id))
                {
                    _logger.LogWarning("End: Update employee process - ID: {Id} not found", id);
                    return NotFound(ApiResponse<Employee>.Error(AppStatusCode.NotFound, "Employee not found"));
                }
                throw;
            }

            _logger.LogInformation("End: Update employee process - ID: {Id} success", id);
            return Ok(ApiResponse<Employee>.Success(employee, "Employee updated successfully"));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogInformation("Start: Delete employee process for ID: {Id}", id);
            
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                _logger.LogWarning("End: Delete employee process - ID: {Id} not found", id);
                return NotFound(ApiResponse<Employee>.Error(AppStatusCode.NotFound, "Employee not found"));
            }

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            _logger.LogInformation("End: Delete employee process - ID: {Id} success", id);
            return Ok(ApiResponse<object>.Success(null!, "Employee deleted successfully"));
        }

        #endregion

        #region Private Helper Methods

        private bool EmployeeExists(int id)
        {
            return _context.Employees.Any(e => e.Id == id);
        }

        #endregion
    }
}
