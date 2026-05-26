using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalApi.Models
{
    [Table("Patients")]
    public class Patient
    {
        [Key]
        [MaxLength(11)]
        [Column(TypeName = "char(11)")]
        public string Pesel { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        public int Age { get; set; }

        public bool Sex { get; set; }

        public ICollection<Admission> Admissions { get; set; } = new List<Admission>();
        public ICollection<BedAssignment> BedAssignments { get; set; } = new List<BedAssignment>();
    }
}
