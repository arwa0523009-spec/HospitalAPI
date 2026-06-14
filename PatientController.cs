using HospitalApiff.CustomRepos;
using HospitalApiff.DTO;
using HospitalApiff.GenaricRepos;
using HospitalApiff.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace HospitalApiff.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly IPatient _pat;
        private readonly IDoctor _doc;
        private readonly IGenaric<MedicalDevice> _med;

        public PatientController(IPatient pat, IDoctor doc, IGenaric<MedicalDevice> med)
        {
            _pat = pat;
            _doc = doc;
            _med = med;
        }
        [HttpPost]
        public async Task<IActionResult> CreatePatient(CreatepatientDTO dto)
        {
            if (dto == null)
            {
                return BadRequest();
            }
            var pat = new Patient
            {
                Email = dto.Email,
                Name = dto.Name,
            };
            if (dto.Doctors?.Any() == true)
            {
                var all = await _doc.GetAllasync();
                var sele = all.Where(x => dto.Doctors.Contains(x.Id)).ToList();

                if (sele.Count() != dto.Doctors.Count() || sele.IsNullOrEmpty())
                {
                    return BadRequest();
                }
                pat.Doctors = sele;

            }
            await _pat.AddAsync(pat);

            if (dto.medicalDevice != null)
            {
                var med = new MedicalDevice
                {
                    Model = dto.medicalDevice.Model,
                    PatientId=pat.Id,
                };
                await _med.AddAsync(med);

            }
            return Ok(dto);






        }

        [HttpGet]
        public async Task<IActionResult> GetPatients()
        {
            var all = await _pat.GetAllwith();
            var sele = all.Select(x => new GETpatientDTO
            {

                Email = x.Email,
                Name = x.Name,
                Doctors = x.Doctors != null ? x.Doctors.Select(x => x.Name).ToList() : [],
                medicalDevice = x.medicalDevice != null ? new MedicaldeviceDTO
                {
                    Model = x.medicalDevice.Model,
                } : null
            }).ToList();
            return Ok(sele);
        }



        [HttpPut("{id}")]
        public async Task<IActionResult> updatepatient(int id, CreatepatientDTO dto)
        {
            if (dto == null) { return BadRequest(); }
            var all = await _pat.Getidwith(id);
            if(all==null) { return BadRequest(); }

            all.Name=dto.Name;
            all.Email=dto.Email;

            if (dto.Doctors?.Any() == true)
            {
                var sum = await _doc.GetAllasync();
                var sele = sum.Where(x => dto.Doctors.Contains(x.Id)).ToList();
                if (sele.Count() != dto.Doctors.Count())
                {
                    return BadRequest();
                }
                all.Doctors = sele;
            }

            if (dto.medicalDevice != null)
            {
                all.medicalDevice.Model= dto.medicalDevice.Model;
            }
             _pat.UpdateAsync(all);
            return Ok(dto);
        }   
        [HttpDelete("{id}")]
        public async Task<IActionResult>DeletePatient(int id)
        {
            var all = await _pat.Deletewith(id);
            if (all == null)
            {
                return BadRequest();
            }
            await _pat.DeleteAsync(all);
            return Ok();
            
        }
    }
}
