using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalApi.Models
{
    [Table("Rooms")]
    public class Room
    {
        [Key]
        [MaxLength(4)]
        public string Id { get; set; } = string.Empty;

        public int WardId { get; set; }

        [ForeignKey(nameof(WardId))]
        public Ward Ward { get; set; } = null!;

        public bool HasTv { get; set; }

        public ICollection<Bed> Beds { get; set; } = new List<Bed>();
    }
}
