using HRMS.DbContexts;
using HRMS.Dtos.Departments;
using HRMS.Exceptions;
using HRMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS.Controllers
{
   // [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly HRMSContext _context;

        public DepartmentsController(HRMSContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetByCriteria([FromQuery] SearchDepartmentsDto departmentsDto)
        {
            var data = from dep in _context.Departments
                       where (departmentsDto.Name == null || dep.Name.ToUpper().Contains(departmentsDto.Name.ToUpper())) &&
                             (departmentsDto.FloorNumber == null || dep.FloorNumber == departmentsDto.FloorNumber)
                       orderby dep.Id descending
                       select new DepartmentDto
                       {
                           Id = dep.Id,
                           Name = dep.Name,
                           Description = dep.Description,
                           FloorNumber = dep.FloorNumber
                       };
            return Ok(data);
        }

        [HttpGet("{id:long}")]
        public IActionResult GetById(long id)
        {
            var data = _context.Departments
                .Select(x => new DepartmentDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description,
                    FloorNumber = x.FloorNumber

                }).FirstOrDefault(x => x.Id == id);

            if (data == null)
            {
                throw new NotFoundException("Department Not Found");
            }

            return Ok(data);
        }

      //  [Authorize(Roles = "Admin,HR")]
        [HttpPost]
        public IActionResult Create([FromBody] SaveDepartmentDto departmentDto)
        {
            var dep = new Department
            {
                Name = departmentDto.Name,
                Description = departmentDto.Description,
                FloorNumber = departmentDto.FloorNumber
            };

            _context.Departments.Add(dep);
            _context.SaveChanges();

            return Ok(dep.Id);
        }

      //  [Authorize(Roles = "Admin,HR")]
        [HttpPut("{id:long}")]
        public IActionResult Update(long id, SaveDepartmentDto departmentDto)
        {
            if (id != departmentDto.Id)
            {
                throw new BadRequestException("Id Mismatch"); // 400
            }

            var department = _context.Departments.FirstOrDefault(x => x.Id == departmentDto.Id);
            if (department is null)
            {
                throw new NotFoundException("Department not found");
            }

            department.Name = departmentDto.Name;
            department.Description = departmentDto.Description;
            department.FloorNumber = departmentDto.FloorNumber;

            _context.SaveChanges();

            return Ok();
        }

     //   [Authorize(Roles = "Admin,HR")]
        [HttpDelete("{id:long}")]
        public IActionResult Delete(long id)
        {
            var dep = _context.Departments.FirstOrDefault(x => x.Id == id);

            if (dep is null)
            {
                throw new NotFoundException("Department Does Not Exist");
            }

            _context.Departments.Remove(dep);
            _context.SaveChanges();

            return Ok();
        }
    }
}
