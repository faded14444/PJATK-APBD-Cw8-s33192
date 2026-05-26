using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalApi.Models
{
    [Table("Admissions")]
    public class Admission
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public DateTime AdmissionDate { get; set; }

        public DateTime? DischargeDate { get; set; }

        [Required]
        [MaxLength(11)]
        [Column(TypeName = "char(11)")]
        public string PatientPesel { get; set; } = string.Empty;

        [ForeignKey(nameof(PatientPesel))]
        public Patient Patient { get; set; } = null!;

        public int WardId { get; set; }

        [ForeignKey(nameof(WardId))]
        public Ward Ward { get; set; } = null!;
    }
}
