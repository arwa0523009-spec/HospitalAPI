using HospitalApiff.GenaricRepos;
using HospitalApiff.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalApiff.CustomRepos
{
    public class PatientRepo : GenaricRepo<Patient>, IPatient
    {
        public PatientRepo(AppDbContext context) : base(context)
        {
        }

        public async Task<Patient> Deletewith(int id)
        {
            return await _context.patients.Include(x => x.medicalDevice).FirstOrDefaultAsync(x=>x.Id==id);
        }

        public async Task<List<Patient>> GetAllwith()
        {
            return await _context.patients.Include(x=>x.Doctors).Include(x=>x.medicalDevice).ToListAsync();
        }

        public async Task<Patient> Getidwith(int id)
        {
            return await _context.patients.Include(x => x.Doctors).Include(x => x.medicalDevice).FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
