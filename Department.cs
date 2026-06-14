using System.ComponentModel.DataAnnotations;

namespace HospitalApiff.Models
{
    public class Department
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        public string? Description { get; set; }
        public List<Doctor>?Doctors { get; set; }
    }
}
