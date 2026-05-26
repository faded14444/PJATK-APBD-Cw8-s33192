using HospitalApi.Data;
using HospitalApi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace HospitalApi.Services
{
    public class PatientService : IPatientService
    {
        private readonly HospitalDbContext _db;

        public PatientService(HospitalDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<PatientDto>> GetAllAsync(string? search = null)
        {
            var patients = await BuildPatientQuery(search).ToListAsync();

            return patients.Select(MapToDto);
        }

        public async Task<PatientDto?> GetByPeselAsync(string pesel)
        {
            var patient = await BuildPatientQuery().FirstOrDefaultAsync(p => p.Pesel == pesel);

            return patient is null ? null : MapToDto(patient);
        }

        public async Task<BedAssignmentCreationResultDto> CreateBedAssignmentAsync(string pesel, BedAssignmentCreateDto request)
        {
            if (request.From == default)
            {
                return new BedAssignmentCreationResultDto
                {
                    StatusCode = 400,
                    Message = "The 'from' field is required."
                };
            }

            if (request.To.HasValue && request.To.Value <= request.From)
            {
                return new BedAssignmentCreationResultDto
                {
                    StatusCode = 400,
                    Message = "The 'to' field must be later than 'from'."
                };
            }

            var patient = await _db.Patients.FirstOrDefaultAsync(p => p.Pesel == pesel);
            if (patient is null)
            {
                return new BedAssignmentCreationResultDto
                {
                    StatusCode = 404,
                    Message = $"Patient with PESEL '{pesel}' was not found."
                };
            }

            var wardName = request.Ward.Trim();
            var bedTypeName = request.BedType.Trim();
            var wardExists = await _db.Wards.AnyAsync(w => w.Name.ToLower() == wardName.ToLower());
            if (!wardExists)
            {
                return new BedAssignmentCreationResultDto
                {
                    StatusCode = 404,
                    Message = $"Ward '{request.Ward}' was not found."
                };
            }

            var bedTypeExists = await _db.BedTypes.AnyAsync(bt => bt.Name.ToLower() == bedTypeName.ToLower());
            if (!bedTypeExists)
            {
                return new BedAssignmentCreationResultDto
                {
                    StatusCode = 404,
                    Message = $"Bed type '{request.BedType}' was not found."
                };
            }

            var candidates = await _db.Beds
                .Include(b => b.BedType)
                .Include(b => b.Room)
                    .ThenInclude(r => r.Ward)
                .Include(b => b.BedAssignments)
                .AsNoTracking()
                .Where(b => b.BedType.Name.ToLower() == bedTypeName.ToLower() && b.Room.Ward.Name.ToLower() == wardName.ToLower())
                .ToListAsync();

            var bed = candidates.FirstOrDefault(IsBedFreeForPeriod(request.From, request.To));
            if (bed is null)
            {
                return new BedAssignmentCreationResultDto
                {
                    StatusCode = 404,
                    Message = $"No available bed was found for ward '{request.Ward}' and bed type '{request.BedType}' in the requested period."
                };
            }

            var assignment = new Models.BedAssignment
            {
                PatientPesel = patient.Pesel,
                BedId = bed.Id,
                From = request.From,
                To = request.To
            };

            _db.BedAssignments.Add(assignment);
            await _db.SaveChangesAsync();

            var createdAssignment = await _db.BedAssignments
                .Include(a => a.Bed)
                    .ThenInclude(b => b.BedType)
                .Include(a => a.Bed)
                    .ThenInclude(b => b.Room)
                        .ThenInclude(r => r.Ward)
                .AsNoTracking()
                .FirstAsync(a => a.Id == assignment.Id);

            return new BedAssignmentCreationResultDto
            {
                StatusCode = 201,
                Message = "Bed assignment created successfully.",
                BedAssignment = MapBedAssignmentDto(createdAssignment)
            };
        }

        private IQueryable<Models.Patient> BuildPatientQuery(string? search = null)
        {
            var query = _db.Patients
                .Include(p => p.Admissions)
                    .ThenInclude(a => a.Ward)
                .Include(p => p.BedAssignments)
                    .ThenInclude(ba => ba.Bed)
                        .ThenInclude(b => b.BedType)
                .Include(p => p.BedAssignments)
                    .ThenInclude(ba => ba.Bed)
                        .ThenInclude(b => b.Room)
                            .ThenInclude(r => r.Ward)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var pattern = $"%{search.Trim()}%";
                query = query.Where(p =>
                    EF.Functions.Like(p.FirstName, pattern) ||
                    EF.Functions.Like(p.LastName, pattern));
            }

            return query;
        }

        private static Func<Models.Bed, bool> IsBedFreeForPeriod(DateTime from, DateTime? to)
        {
            return bed => !bed.BedAssignments.Any(assignment => IsOverlap(assignment, from, to));
        }

        private static bool IsOverlap(Models.BedAssignment assignment, DateTime from, DateTime? to)
        {
            var assignmentStartsBeforeQueryEnds = to == null || assignment.From < to.Value;
            var assignmentEndsAfterQueryStarts = assignment.To == null || assignment.To.Value > from;
            return assignmentStartsBeforeQueryEnds && assignmentEndsAfterQueryStarts;
        }

        private static BedAssignmentDto MapBedAssignmentDto(Models.BedAssignment ba)
        {
            return new BedAssignmentDto
            {
                Id = ba.Id,
                From = ba.From,
                To = ba.To,
                Bed = MapBedDto(ba.Bed)
            };
        }

        private static BedDto MapBedDto(Models.Bed bed)
        {
            return new BedDto
            {
                Id = bed.Id,
                BedType = new BedTypeDto
                {
                    Id = bed.BedType.Id,
                    Name = bed.BedType.Name,
                    Description = bed.BedType.Description
                },
                Room = new RoomDto
                {
                    Id = bed.Room.Id,
                    HasTv = bed.Room.HasTv,
                    Ward = new WardDto
                    {
                        Id = bed.Room.Ward.Id,
                        Name = bed.Room.Ward.Name,
                        Description = bed.Room.Ward.Description
                    }
                }
            };
        }

        private static PatientDto MapToDto(Models.Patient p)
        {
            return new PatientDto
            {
                Pesel = p.Pesel.Trim(),
                FirstName = p.FirstName,
                LastName = p.LastName,
                Age = p.Age,
                Sex = p.Sex ? "Male" : "Female",
                Admissions = p.Admissions.Select(a => new AdmissionDto
                {
                    Id = a.Id,
                    AdmissionDate = a.AdmissionDate,
                    DischargeDate = a.DischargeDate,
                    Ward = new WardDto
                    {
                        Id = a.Ward.Id,
                        Name = a.Ward.Name,
                        Description = a.Ward.Description
                    }
                }).ToList(),
                BedAssignments = p.BedAssignments.Select(ba => new BedAssignmentDto
                {
                    Id = ba.Id,
                    From = ba.From,
                    To = ba.To,
                    Bed = new BedDto
                    {
                        Id = ba.Bed.Id,
                        BedType = new BedTypeDto
                        {
                            Id = ba.Bed.BedType.Id,
                            Name = ba.Bed.BedType.Name,
                            Description = ba.Bed.BedType.Description
                        },
                        Room = new RoomDto
                        {
                            Id = ba.Bed.Room.Id,
                            HasTv = ba.Bed.Room.HasTv,
                            Ward = new WardDto
                            {
                                Id = ba.Bed.Room.Ward.Id,
                                Name = ba.Bed.Room.Ward.Name,
                                Description = ba.Bed.Room.Ward.Description
                            }
                        }
                    }
                }).ToList()
            };
        }
    }
}
