using System.Security.Claims;
using HRMS.DbContexts;
using HRMS.Dtos.Vacation;
using HRMS.Exceptions;
using HRMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS.Controllers
{
  //  [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class VacationsController : ControllerBase
    {
        private readonly HRMSContext _dbContext;

        public VacationsController(HRMSContext dbContext)
        {
            _dbContext = dbContext;
        }

     //   [Authorize(Roles = "Admin,HR")]
        [HttpGet]
        public IActionResult GetByCriteria([FromQuery] VacationsFilterDto vacationsFilterDto)
        {
            //Extracted from token
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var data = from vac in _dbContext.Vacations
                       from emp in _dbContext.Employees.Where(x => x.Id == vac.EmployeeId).DefaultIfEmpty()
                       from lookup in _dbContext.Lookups.Where(x => x.Id == vac.TypeId).DefaultIfEmpty()
                       where (vacationsFilterDto.VacationTypeId == null || vac.TypeId == vacationsFilterDto.VacationTypeId) &&
                             (vacationsFilterDto.EmployeeId == null || vac.EmployeeId == vacationsFilterDto.EmployeeId)
                       orderby vac.Id descending
                       select new VacationDto
                       {
                           Id = vac.Id,
                           EmployeeId = vac.EmployeeId,
                           EmployeeName = emp.FirstName + " " + emp.LastName,
                           CreationDate = vac.CreationDate,
                           StartDate = vac.StartDate,
                           EndDate = vac.EndDate,
                           TypeId = vac.TypeId,
                           TypeName = lookup.Name,
                           Notes = vac.Notes
                       };

            if (role?.ToUpper() != "ADMIN" && role?.ToUpper() != "HR")
            {
                var employeeId = _dbContext.Employees
                    .Where(x => x.UserId == long.Parse(userId!))
                    .Select(x => x.Id)
                    .FirstOrDefault();

                data = data.Where(x => x.EmployeeId == employeeId);
            }

            return Ok(data);
        }

        [HttpGet("{id:long}")]
        public IActionResult GetById(long id)
        {
            var data = _dbContext.Vacations
                .Select(x => new VacationDto
                {
                    Id = x.Id,
                    EmployeeId = x.EmployeeId,
                    EmployeeName = x.Employee!.FirstName + " " + x.Employee!.LastName,
                    CreationDate = x.CreationDate,
                    StartDate = x.StartDate,
                    EndDate = x.EndDate,
                    TypeId = x.TypeId,
                    TypeName = x.Typed!.Name,
                    Notes = x.Notes
                }).FirstOrDefault(x => x.Id == id);

            if (data == null)
            {
                throw new NotFoundException("Vacation Not Found"); // 404
            }

            return Ok(data);
        }

   //     [Authorize(Roles = "Admin,HR")]
        [HttpPost]
        public IActionResult Create([FromBody] SaveVacationDto saveVacationDto)
        {
            if (saveVacationDto.EndDate < saveVacationDto.StartDate)
            {
                throw new BadRequestException("End Date cannot be earlier than Start Date");
            }

            var vacation = new Vacation
            {
                EmployeeId = saveVacationDto.EmployeeId,
                StartDate = saveVacationDto.StartDate,
                EndDate = saveVacationDto.EndDate,
                TypeId = saveVacationDto.TypeId,
                Notes = saveVacationDto.Notes
            };

            _dbContext.Vacations.Add(vacation);
            _dbContext.SaveChanges();

            return Ok(vacation.Id);
        }

  //      [Authorize(Roles = "Admin,HR")]
        [HttpPut("{id:long}")]
        public IActionResult Update(long id, [FromBody] SaveVacationDto saveVacationDto)
        {
            if (id != saveVacationDto.Id)
            {
                throw new BadRequestException("Id Mismatch");
            }

            var vacation = _dbContext.Vacations.FirstOrDefault(x => x.Id == saveVacationDto.Id);
            if (vacation == null)
            {
                throw new NotFoundException("Vacation Does Not Exist");
            }

            if (saveVacationDto.EndDate < saveVacationDto.StartDate)
            {
                throw new BadRequestException("End Date cannot be earlier than Start Date");
            }

            vacation.EmployeeId = saveVacationDto.EmployeeId;
            vacation.StartDate = saveVacationDto.StartDate;
            vacation.EndDate = saveVacationDto.EndDate;
            vacation.TypeId = saveVacationDto.TypeId;
            vacation.Notes = saveVacationDto.Notes;

            _dbContext.SaveChanges();
            return Ok();
        }

    //    [Authorize(Roles = "Admin,HR")]
        [HttpDelete("{id:long}")]
        public IActionResult Delete(long id)
        {
            var vacation = _dbContext.Vacations.FirstOrDefault(x => x.Id == id);
            if (vacation == null)
            {
                throw new NotFoundException("Vacation Does Not Exist");
            }

            _dbContext.Vacations.Remove(vacation);
            _dbContext.SaveChanges();

            return Ok();
        }
    }
}
