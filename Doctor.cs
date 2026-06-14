using System.ComponentModel.DataAnnotations;

namespace HospitalApiff.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public string? phone { get; set; }
        public List<Patient>? Patients { get; set; }
        public int? DepartmentId { get; set; }
        public Department? department { get; set; }
    }
}
