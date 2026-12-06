using System.Security.Claims;
using HRMS.DbContexts;
using HRMS.Dtos.Employee;
using HRMS.Exceptions;
using HRMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS.Controllers
{
   // [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly HRMSContext _dbContext;

        public EmployeesController(HRMSContext dbContext)
        {
            _dbContext = dbContext;
        }

        //[Authorize(Roles = "Admin,HR")]
        [HttpGet]
        public IActionResult GetByCriteria([FromQuery] SearchEmployeeDto searchEmployeeDto)
        {
            //Extracted from token
            //var role = User.FindFirst(ClaimTypes.Role)?.Value;

            // var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var data = from emp in _dbContext.Employees
                       from dep in _dbContext.Departments.Where(x => x.Id == emp.DepartmentId).DefaultIfEmpty()
                       from man in _dbContext.Employees.Where(x => x.Id == emp.ManagerId).DefaultIfEmpty()
                       from lookup in _dbContext.Lookups.Where(x => x.Id == emp.PositionId).DefaultIfEmpty()
                       where (searchEmployeeDto.PositionId == null || emp.PositionId == searchEmployeeDto.PositionId) &&
                             (searchEmployeeDto.Name == null || emp.FirstName.ToUpper().Contains(searchEmployeeDto.Name.ToUpper())) &&
                             (searchEmployeeDto.IsActive == null || emp.IsActive == searchEmployeeDto.IsActive)
                       orderby emp.Id descending
                       select new EmployeeDto
                       {
                           Id = emp.Id,
                           FullName = emp.FirstName + " " + emp.LastName,
                           FirstName = emp.FirstName,
                           LastName = emp.LastName,
                           PositionId = emp.PositionId,
                           PositionName = lookup.Name,
                           BirthDate = emp.BirthDate,
                           StartDate = emp.StartDate,
                           EndDate = emp.EndDate,
                           Salary = emp.Salary,
                           DepartmentId = emp.DepartmentId,
                           DepartmentName = dep.Name,
                           ManagerId = man.Id,
                           ManagerName = man.FirstName + " " + man.LastName,
                           UserId = emp.UserId,
                           Email = emp.Email,
                           PhoneNumber = emp.PhoneNumber,
                           IsActive = emp.IsActive

                       };

            //if (role?.ToUpper() != "ADMIN" && role?.ToUpper() != "HR")
            //{
            //    data = data.Where(x => x.UserId == long.Parse(userId!));
            //}

            return Ok(data);
        }

        [HttpGet("{id:long}")]
        public IActionResult GetById(long id)
        {
            var data = _dbContext.Employees.Select(x => new EmployeeDto
            {
                Id = x.Id,
                FullName = x.FirstName + " " + x.LastName,
                PositionId = x.PositionId,
                PositionName = x.Lookups!.Name,
                BirthDate = x.BirthDate,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                Salary = x.Salary,
                DepartmentId = x.DepartmentId,
                DepartmentName = x.Department!.Name,
                ManagerId = x.Id,
                ManagerName = x.Manager!.FirstName + " " + x.Manager!.LastName
            }).FirstOrDefault(x => x.Id == id);

            if (data == null)
            {
                throw new NotFoundException("Employee Not Found"); // 404
            }

            return Ok(data);
        }

       // [Authorize(Roles = "Admin,HR")]
        [HttpPost]
        public IActionResult Create([FromBody] SaveEmployeeDto employeeDto)
        {
            if (employeeDto.EndDate != null && employeeDto.EndDate < employeeDto.StartDate)
            {
                throw new BadRequestException("End Date cannot be earlier than Start Date");
            }

            var user = new User()
            {
                Id = 0,
                Username = $"{employeeDto.FirstName}_{employeeDto.LastName}_HRMS",
                HashedPassword = BCrypt.Net.BCrypt.HashPassword($"{employeeDto.FirstName}@123"),
                IsAdmin = false
            };

            var existUser = _dbContext.Users.Any(u => u.Username.ToUpper() == user.Username.ToUpper());

            if (existUser)
            {
                throw new BadRequestException("Cannot Add Employee: Username already Exists");
            }

            _dbContext.Users.Add(user);

            var employee = new Employee
            {
                /// Id = 0    // (employees.LastOrDefault()?.Id ?? 0) + 1,
                FirstName = employeeDto.FirstName,
                LastName = employeeDto.LastName,
                PositionId = employeeDto.PositionId,
                BirthDate = employeeDto.BirthDate ?? throw new BadRequestException("Birth Date is Required"),
                StartDate = employeeDto.StartDate ?? throw new BadRequestException("Start Date is Required"),
                EndDate = employeeDto.EndDate,
                Email = employeeDto.Email,
                IsActive = employeeDto.IsActive,
                PhoneNumber = employeeDto.PhoneNumber,
                Salary = employeeDto.Salary,
                DepartmentId = employeeDto.DepartmentId,
                ManagerId = employeeDto.ManagerId,
                User = user

            };

            _dbContext.Employees.Add(employee);
            _dbContext.SaveChanges();

            return Ok(employee.Id);
        }

      //  [Authorize(Roles = "Admin,HR")]
        [HttpPut("{id:long}")]
        public IActionResult Update(long id, SaveEmployeeDto employeeDto)
        {
            if (id != employeeDto.Id)
            {
                throw new BadRequestException("Id Mismatch");
            }

            var employee = _dbContext.Employees.FirstOrDefault(x => x.Id == employeeDto.Id);
            if (employee == null)
            {
                throw new NotFoundException("Employee Does Not Exist");
            }

            if (employeeDto.EndDate != null && employeeDto.EndDate < employeeDto.StartDate)
            {
                throw new BadRequestException("End Date cannot be earlier than Start Date");
            }

            employee.FirstName = employeeDto.FirstName;
            employee.LastName = employeeDto.LastName;
            employee.PositionId = employeeDto.PositionId;
            employee.BirthDate = employeeDto.BirthDate ?? throw new BadRequestException("Birth Date is Required");
            employee.StartDate = employeeDto.StartDate ?? throw new BadRequestException("Start Date is Required");
            employee.EndDate = employeeDto.EndDate;
            employee.Email = employeeDto.Email;
            employee.IsActive = employeeDto.IsActive;
            employee.Salary = employeeDto.Salary;
            employee.PhoneNumber = employeeDto.PhoneNumber;
            employee.DepartmentId = employeeDto.DepartmentId;
            employee.ManagerId = employeeDto.ManagerId;

            _dbContext.SaveChanges();
            return Ok();
        }

      //  [Authorize(Roles = "Admin,HR")]
        [HttpDelete("{id:long}")]
        public IActionResult Delete(long id)
        {
            var employee = _dbContext.Employees.FirstOrDefault(x => x.Id == id);
            if (employee == null)
            {
                throw new NotFoundException("Employee Does Not Exist");
            }

            _dbContext.Employees.Remove(employee);
            _dbContext.SaveChanges();

            return Ok();
        }
    }
}
