using HospitalApiff.GenaricRepos;
using HospitalApiff.Models;

namespace HospitalApiff.CustomRepos
{
    public interface IDoctor:IGenaric<Doctor>
    {
        public Task<Doctor> Getbyid(int id);
    }
}
