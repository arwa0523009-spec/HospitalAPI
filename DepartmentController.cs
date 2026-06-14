using HospitalApiff.DTO;
using HospitalApiff.GenaricRepos;
using HospitalApiff.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApiff.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IGenaric<Department> _dep;

        public DepartmentController(IGenaric<Department> dep)
        {
            _dep = dep;
        }
        [HttpPost]
        public async Task<IActionResult> createdepartment(CreateDepartmentDTO dto)
        {
            if (dto == null)
            {
                return BadRequest();

            }
            var newdep = new Department
            {
                Description = dto.Description,
                Name = dto.Name,
            };
            await _dep.AddAsync(newdep);
            return Ok(dto);
        }
    }
}
