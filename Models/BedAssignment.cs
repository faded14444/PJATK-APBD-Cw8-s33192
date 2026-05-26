using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalApi.Models
{
    [Table("BedAssignments")]
    public class BedAssignment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(11)]
        [Column(TypeName = "char(11)")]
        public string PatientPesel { get; set; } = string.Empty;

        [ForeignKey(nameof(PatientPesel))]
        public Patient Patient { get; set; } = null!;

        public int BedId { get; set; }

        [ForeignKey(nameof(BedId))]
        public Bed Bed { get; set; } = null!;

        [Column("From")]
        public DateTime From { get; set; }

        [Column("To")]
        public DateTime? To { get; set; }
    }
}
