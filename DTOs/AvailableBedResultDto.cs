namespace HospitalApi.DTOs
{
    public class AvailableBedResultDto
    {
        public int BedId { get; set; }
        public string RoomId { get; set; } = string.Empty;
        public bool HasTv { get; set; }
        public string WardName { get; set; } = string.Empty;
        public string BedTypeName { get; set; } = string.Empty;
    }
}
