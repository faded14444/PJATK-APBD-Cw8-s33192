using HospitalApi.DTOs;

namespace HospitalApi.Services
{
    public interface IAvailableBedsService
    {
        Task<IEnumerable<AvailableBedResultDto>> FindAvailableBedsAsync(AvailableBedsQueryDto query);
    }
}
