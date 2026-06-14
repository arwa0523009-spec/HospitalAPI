using HospitalApiff.CustomRepos;
using HospitalApiff.DTO;
using HospitalApiff.GenaricRepos;
using HospitalApiff.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApiff.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController : ControllerBase
    {
        private readonly IDoctor _doc;
        private readonly IGenaric<Department> _dep;
        public DoctorController(IDoctor doc, IGenaric<Department> dep)
        {
            _doc = doc;
            _dep = dep;
        }
        [HttpPost]
        public async Task<IActionResult> CreateDoctors(createDoctorDTO dto)
        {
            if (dto == null)
            {
                return BadRequest();
            }
            var sele=await _dep.GetbyIdAsync(dto.DepartmentId);
            if (sele == null) {
                return NotFound();
            }
            var newdoc = new Doctor
            {
                DepartmentId = dto.DepartmentId,
                Email = dto.Email,
                Name = dto.Name,
                phone = dto.phone

            };
            await _doc.AddAsync(newdoc);
            return Ok(dto);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDoctorone(int id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var all = await _doc.Getbyid(id);
            if (all == null)
            {
                return BadRequest();

            }
            var sele = new GetDoctorDTO
            {
                Email = all.Email,
                Name = all.Name,
                phone = all.phone,
                Departmentname = all.department.Name

            };
            return Ok(sele);
        }
    }
}
