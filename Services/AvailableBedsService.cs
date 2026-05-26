using HospitalApi.Data;
using HospitalApi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace HospitalApi.Services
{
    public class AvailableBedsService : IAvailableBedsService
    {
        private readonly HospitalDbContext _db;

        public AvailableBedsService(HospitalDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<AvailableBedResultDto>> FindAvailableBedsAsync(AvailableBedsQueryDto query)
        {
            var wardNameLower = query.Ward.Trim().ToLower();
            var bedTypeNameLower = query.BedType.Trim().ToLower();

            var candidates = await _db.Beds
                .Include(b => b.BedType)
                .Include(b => b.Room)
                    .ThenInclude(r => r.Ward)
                .Include(b => b.BedAssignments)
                .AsNoTracking()
                .Where(b =>
                    b.BedType.Name.ToLower() == bedTypeNameLower &&
                    b.Room.Ward.Name.ToLower() == wardNameLower)
                .ToListAsync();

            var available = new List<AvailableBedResultDto>();

            foreach (var bed in candidates)
            {

                bool occupied = bed.BedAssignments.Any(a =>
                {
                    bool assignmentStartsBeforeQueryEnds =
                        query.To == null || a.From < query.To.Value;

                    bool assignmentEndsAfterQueryStarts =
                        a.To == null || a.To.Value > query.From;

                    return assignmentStartsBeforeQueryEnds && assignmentEndsAfterQueryStarts;
                });

                if (!occupied)
                {
                    available.Add(new AvailableBedResultDto
                    {
                        BedId = bed.Id,
                        RoomId = bed.Room.Id,
                        HasTv = bed.Room.HasTv,
                        WardName = bed.Room.Ward.Name,
                        BedTypeName = bed.BedType.Name
                    });
                }
            }

            return available;
        }
    }
}
