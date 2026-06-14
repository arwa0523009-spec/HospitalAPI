using HospitalApiff.GenaricRepos;
using HospitalApiff.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalApiff.CustomRepos
{
    public class DoctorRepo : GenaricRepo<Doctor>, IDoctor
    {
        public DoctorRepo(AppDbContext context) : base(context)
        {
        }

        public async Task<Doctor> Getbyid(int id)
        {
            return await _context.Doctors.Include(x => x.department).FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
