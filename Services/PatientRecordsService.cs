using Microsoft.EntityFrameworkCore;
using VetCare.Data;
using VetCare.Models;

namespace VetCare.Services
{
    public record VaccinationDto(
        int Id, string PetName, string VaccineName,
        DateTime VaccinationDate, DateTime? NextDoseDate, string? Notes);

    public record PetSummaryDto(int Id, string Name);

    public class PatientRecordsService
    {
        private readonly ApplicationDbContext _context;

        public PatientRecordsService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<Pet> MedicalPets(
            string userId, bool isAdmin, bool isVet)
        {
            if (isAdmin)
                return _context.Pets;

            if (!isVet)
                return _context.Pets.Where(p => false);

            return _context.Pets.Where(p =>
                _context.Appointments.Any(a =>
                    a.PetId == p.Id &&
                    a.Veterinarian!.UserId == userId &&
                    (a.Status == AppointmentStatus.Approved ||
                     a.Status == AppointmentStatus.Completed)));
        }

        public IQueryable<VaccinationRecord> VisibleRecords(
            string userId, bool isAdmin, bool isVet)
        {
            var ids = MedicalPets(userId, isAdmin, isVet)
                .Select(p => p.Id);

            return _context.VaccinationRecords
                .Where(v => ids.Contains(v.PetId) ||
                    v.Pet!.OwnerId == userId);
        }

        public Task<List<VaccinationDto>> GetOwnedVaccinationsAsync(
            string userId, int petId)
        {
            return VisibleRecords(userId, false, false)
                .Where(v => v.PetId == petId)
                .OrderByDescending(v => v.VaccinationDate)
                .Select(v => new VaccinationDto(
                    v.Id, v.Pet!.Name, v.VaccineName,
                    v.VaccinationDate, v.NextDoseDate, v.Notes))
                .ToListAsync();
        }

        public Task<List<PetSummaryDto>> FindOwnedPetsAsync(
            string userId, string name)
        {
            var key = name.Trim().ToUpper();

            return _context.Pets
                .Where(p => p.OwnerId == userId &&
                            p.Name.ToUpper() == key)
                .Select(p => new PetSummaryDto(p.Id, p.Name))
                .ToListAsync();
        }
    }
}
