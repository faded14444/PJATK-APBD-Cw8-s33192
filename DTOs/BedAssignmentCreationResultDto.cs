namespace HospitalApi.DTOs
{
    public class BedAssignmentCreationResultDto
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public BedAssignmentDto? BedAssignment { get; set; }
    }
}
