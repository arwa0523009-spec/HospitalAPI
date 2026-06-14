using System.ComponentModel.DataAnnotations;

namespace HospitalApiff.Models
{
    public class Patient
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public List<Doctor>? Doctors { get; set; }
        public MedicalDevice? medicalDevice { get; set; }
    }
}
