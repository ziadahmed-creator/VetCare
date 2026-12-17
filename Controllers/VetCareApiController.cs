using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using VetCare.Data;
using VetCare.Services;

namespace VetCare.Controllers
{
    public record VeterinarianDto(
        int Id, string FullName, string Specialization);

    public record ServiceDto(
        int Id, string Name, int DurationMinutes, decimal Price);

    [ApiController]
    [Route("api/vetcare")]
    [Authorize(Roles = "Admin,Veteriner,Üye")]
    public class VetCareApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly BookingService _booking;
        private readonly PatientRecordsService _records;

        public VetCareApiController(
            ApplicationDbContext context,
            BookingService booking,
            PatientRecordsService records)
        {
            _context = context;
            _booking = booking;
            _records = records;
        }

        [HttpGet("services")]
        public async Task<IActionResult> Services()
        {
            return Ok(await _context.ClinicServices
                .Select(s => new ServiceDto(
                    s.Id, s.Name, s.DurationMinutes, s.Price))
                .ToListAsync());
        }

        [HttpGet("veterinarians")]
        public async Task<IActionResult> Veterinarians(int? serviceId)
        {
            var query = _context.Veterinarians.AsQueryable();

            if (serviceId.HasValue)
                query = query.Where(v =>
                    v.Services.Any(s => s.Id == serviceId.Value));

            return Ok(await query
                .Select(v => new VeterinarianDto(
                    v.Id, v.FullName, v.Specialization))
                .ToListAsync());
        }

        [HttpGet("availability")]
        public async Task<IActionResult> Availability(
            int serviceId, DateTime date)
        {
            if (serviceId <= 0 || date.Date < DateTime.Today ||
                date.Date > DateTime.Today.AddDays(365))
                return BadRequest("Enter a valid service and future date.");

            if (!await _context.ClinicServices
                .AnyAsync(s => s.Id == serviceId))
                return NotFound("Service not found.");

            return Ok(await _booking.GetAvailableSlotsAsync(
                serviceId, date));
        }

        [HttpGet("vaccinations/{petId:int}")]
        [Authorize(Roles = "Üye")]
        public async Task<IActionResult> Vaccinations(int petId)
        {
            var userId =
                User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            if (!await _context.Pets.AnyAsync(p =>
                p.Id == petId && p.OwnerId == userId))
                return NotFound();

            return Ok(await _records.GetOwnedVaccinationsAsync(
                userId, petId));
        }
    }
}
