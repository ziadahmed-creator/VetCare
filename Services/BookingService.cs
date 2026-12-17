using Microsoft.EntityFrameworkCore;
using VetCare.Data;
using VetCare.Models;

namespace VetCare.Services
{
    public record BookingResult(int? AppointmentId, string? Error);

    public record AvailableSlot(
        int VeterinarianId, string VeterinarianName,
        DateTime Start, int DurationMinutes, decimal Price);

    public class BookingService
    {
        private readonly ApplicationDbContext _context;

        public BookingService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<BookingResult> SaveAsync(
            string ownerId, AppointmentForm input)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            Appointment? appointment = null;

            if (input.Id != 0)
            {
                appointment = await _context.Appointments
                    .FirstOrDefaultAsync(a =>
                        a.Id == input.Id &&
                        a.Pet!.OwnerId == ownerId &&
                        a.Status == AppointmentStatus.Pending);

                if (appointment == null)
                    return new(null, "Appointment cannot be edited.");
            }

            if (!await _context.Pets.AnyAsync(p =>
                p.Id == input.PetId && p.OwnerId == ownerId))
                return new(null, "Select one of your own pets.");

            var service = await _context.ClinicServices
                .FindAsync(input.ClinicServiceId);

            if (service == null)
                return new(null, "Select a valid clinic service.");

            var vetAvailable = await _context.Veterinarians
                .AnyAsync(v => v.Id == input.VeterinarianId &&
                    v.Services.Any(s => s.Id == service.Id));

            if (!vetAvailable)
                return new(null,
                    "This veterinarian does not provide the selected service.");

            var start = input.AppointmentDateTime;

            if (start <= DateTime.Now ||
                start > DateTime.Today.AddDays(365))
                return new(null,
                    "Choose a future appointment within one year.");

            var day = start.Date;
            var endOfDay = day.AddDays(1);

            var clinic = await _context.ClinicSettings
                .FirstOrDefaultAsync(c => c.DayOfWeek == day.DayOfWeek);

            var schedules = await _context.VeterinarianAvailabilities
                .Where(v => v.VeterinarianId == input.VeterinarianId &&
                            v.DayOfWeek == day.DayOfWeek)
                .ToListAsync();

            var bookings = await _context.Appointments
                .Where(a => a.Status != AppointmentStatus.Rejected &&
                            a.Id != input.Id &&
                            a.AppointmentDateTime >= day &&
                            a.AppointmentDateTime < endOfDay)
                .ToListAsync();

            var error = SlotError(start, service.DurationMinutes,
                input.VeterinarianId, input.PetId,
                clinic, schedules, bookings);

            if (error != null)
                return new(null, error);

            if (appointment == null)
            {
                appointment = new Appointment
                {
                    Status = AppointmentStatus.Pending
                };

                _context.Appointments.Add(appointment);
            }

            appointment.PetId = input.PetId;
            appointment.ClinicServiceId = service.Id;
            appointment.VeterinarianId = input.VeterinarianId;
            appointment.AppointmentDateTime = start;
            appointment.DurationMinutes = service.DurationMinutes;
            appointment.Price = service.Price;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return new(appointment.Id, null);
        }

        public async Task<List<AvailableSlot>> GetAvailableSlotsAsync(
            int serviceId, DateTime date)
        {
            var result = new List<AvailableSlot>();
            var day = date.Date;

            if (day < DateTime.Today ||
                day > DateTime.Today.AddDays(365))
                return result;

            var service = await _context.ClinicServices.FindAsync(serviceId);

            var clinic = await _context.ClinicSettings
                .FirstOrDefaultAsync(c => c.DayOfWeek == day.DayOfWeek);

            if (service == null || clinic == null || clinic.IsClosed)
                return result;

            var vets = await _context.Veterinarians
                .Where(v => v.Services.Any(s => s.Id == serviceId))
                .ToListAsync();

            var schedules = await _context.VeterinarianAvailabilities
                .Where(v => v.DayOfWeek == day.DayOfWeek)
                .ToListAsync();

            var endOfDay = day.AddDays(1);

            var bookings = await _context.Appointments
                .Where(a => a.Status != AppointmentStatus.Rejected &&
                            a.AppointmentDateTime >= day &&
                            a.AppointmentDateTime < endOfDay)
                .ToListAsync();

            foreach (var vet in vets)
            {
                var shifts = schedules
                    .Where(s => s.VeterinarianId == vet.Id)
                    .ToList();

                for (var start = day.Add(clinic.OpeningTime.ToTimeSpan());
                     start.AddMinutes(service.DurationMinutes) <=
                     day.Add(clinic.ClosingTime.ToTimeSpan());
                     start = start.AddMinutes(15))
                {
                    if (start > DateTime.Now &&
                        SlotError(start, service.DurationMinutes,
                            vet.Id, null, clinic, shifts, bookings) == null)
                    {
                        result.Add(new AvailableSlot(vet.Id,
                            vet.FullName, start,
                            service.DurationMinutes, service.Price));
                    }
                }
            }

            return result.OrderBy(s => s.Start).ToList();
        }

        private static string? SlotError(
            DateTime start, int duration, int vetId, int? petId,
            ClinicSettings? clinic,
            List<VeterinarianAvailability> schedules,
            List<Appointment> bookings)
        {
            var end = start.AddMinutes(duration);
            var from = TimeOnly.FromDateTime(start);
            var to = TimeOnly.FromDateTime(end);

            if (clinic == null || clinic.IsClosed ||
                start.Date != end.Date ||
                from < clinic.OpeningTime || to > clinic.ClosingTime)
                return "The clinic is closed during this time.";

            if (!schedules.Any(s =>
                s.VeterinarianId == vetId &&
                from >= s.StartTime && to <= s.EndTime))
                return "The veterinarian is unavailable during this time.";

            if (bookings.Any(a =>
                (a.VeterinarianId == vetId ||
                 (petId.HasValue && a.PetId == petId.Value)) &&
                start < a.AppointmentDateTime.AddMinutes(a.DurationMinutes) &&
                end > a.AppointmentDateTime))
                return "This appointment overlaps with an existing booking.";

            return null;
        }
    }
}
