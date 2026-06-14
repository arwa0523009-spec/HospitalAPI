using System.ComponentModel.DataAnnotations;

namespace HospitalApiff.Models
{
    public class MedicalDevice
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Model { get; set; }
        public int PatientId { get; set; }
        public Patient? patient { get; set; }
    }
}
