using HospitalApiff.GenaricRepos;
using HospitalApiff.Models;

namespace HospitalApiff.CustomRepos
{
    public interface IPatient:IGenaric<Patient>
    {
        public Task<List<Patient>> GetAllwith();
        public Task<Patient> Getidwith(int id);
        public Task<Patient>Deletewith(int id );
    }
}
