using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalApi.Models
{
    [Table("Beds")]
    public class Bed
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }

        [Required]
        [MaxLength(4)]
        public string RoomId { get; set; } = string.Empty;

        [ForeignKey(nameof(RoomId))]
        public Room Room { get; set; } = null!;

        public int BedTypeId { get; set; }

        [ForeignKey(nameof(BedTypeId))]
        public BedType BedType { get; set; } = null!;

        public ICollection<BedAssignment> BedAssignments { get; set; } = new List<BedAssignment>();
    }
}
