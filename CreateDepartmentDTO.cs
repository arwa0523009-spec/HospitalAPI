using System.ComponentModel.DataAnnotations;
using HospitalApiff.Models;

namespace HospitalApiff.DTO
{
    public class CreateDepartmentDTO
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        public string? Description { get; set; }
    }
    public class createDoctorDTO
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public string? phone { get; set; }
        public int DepartmentId { get; set; }
    }
    public class GetDoctorDTO
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public string? phone { get; set; }
        public string Departmentname { get; set; }
    }
    public class CreatepatientDTO
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public List<int>? Doctors { get; set; }
        public MedicaldeviceDTO? medicalDevice { get; set; }
    }
    public class MedicaldeviceDTO
    {
        [Required]
        [MaxLength(100)]
        public string Model { get; set; }
    }

    public class GETpatientDTO
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public List<String> Doctors { get; set; }
        public MedicaldeviceDTO medicalDevice { get; set; }
    }
}
