using dotnet_employee_management.Data;
using dotnet_employee_management.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_employee_management.Controllers
{
    // localhost:..../api/employee
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public EmployeeController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            var allEmployees = dbContext.Employees.ToList();
            return Ok(allEmployees);
        }

        [HttpGet]
        [Route("{id:guid}")]
        public IActionResult GetEmployeeById(Guid id)
        {
            var employee = dbContext.Employees.Find(id);
            if (employee == null)
            {
                return NotFound();
            }
            return Ok(employee);
        }

        [HttpPost]
        public IActionResult AddEmployee(AddEmployeeDto addEmployeeRequest)
        {
            var employee = new Models.Entities.Employee()
            {
                Id = Guid.NewGuid(),
                Name = addEmployeeRequest.Name,
                Email = addEmployeeRequest.Email,
                Phone = addEmployeeRequest.Phone,
                Salary = addEmployeeRequest.Salary
            };
            dbContext.Employees.Add(employee);
            dbContext.SaveChanges();
            return Ok(employee);
        }

        [HttpPut]
        public IActionResult UpdateEmployee(Guid id, UpdateEmployeeDto updateEmployeeRequest)
        {
            var existingEmployee = dbContext.Employees.Find(id);
            if (existingEmployee == null)
            {
                return NotFound();
            }
            existingEmployee.Name = updateEmployeeRequest.Name;
            existingEmployee.Email = updateEmployeeRequest.Email;
            existingEmployee.Phone = updateEmployeeRequest.Phone;
            existingEmployee.Salary = updateEmployeeRequest.Salary;
            dbContext.SaveChanges();
            return Ok(existingEmployee);
        }

        [HttpDelete]
        public IActionResult DeleteEmployee(Guid id)
        {
            var existingEmployee = dbContext.Employees.Find(id);
            if (existingEmployee == null)
            {
                return NotFound();
            }
            dbContext.Employees.Remove(existingEmployee);
            dbContext.SaveChanges();
            return Ok(existingEmployee);
        }
    }
}
