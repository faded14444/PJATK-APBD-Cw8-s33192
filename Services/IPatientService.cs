using HospitalApi.DTOs;

namespace HospitalApi.Services
{
    public interface IPatientService
    {
        Task<IEnumerable<PatientDto>> GetAllAsync(string? search = null);
        Task<PatientDto?> GetByPeselAsync(string pesel);
        Task<BedAssignmentCreationResultDto> CreateBedAssignmentAsync(string pesel, BedAssignmentCreateDto request);
    }
}
