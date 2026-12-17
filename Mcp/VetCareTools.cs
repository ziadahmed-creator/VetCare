using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using ModelContextProtocol.Server;
using VetCare.Models;
using VetCare.Services;

namespace VetCare.Mcp
{
    [McpServerToolType]
    public class VetCareTools
    {
        [McpServerTool(Name = "uygun_saatler")]
        [Description("Find available veterinarians and appointment times.")]
        public static async Task<string> AvailableTimes(
            [Description("Clinic service ID")] int hizmetId,
            [Description("Date in yyyy-MM-dd format")] string tarih,
            BookingService booking)
        {
            if (!DateTime.TryParseExact(tarih, "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var date))
                return "Invalid date. Use yyyy-MM-dd.";

            var slots = await booking
                .GetAvailableSlotsAsync(hizmetId, date);

            return JsonSerializer.Serialize(slots);
        }

        [McpServerTool(Name = "asi_takvimi")]
        [Description("Get vaccination records for one of your own pets.")]
        public static async Task<string> VaccinationHistory(
            [Description("Name of your pet")] string hayvanAdi,
            ClaimsPrincipal user,
            PatientRecordsService records)
        {
            var userId = GetMemberId(user);

            var pets = await records
                .FindOwnedPetsAsync(userId, hayvanAdi);

            if (pets.Count == 0)
                return "No pet with that name belongs to your account.";

            if (pets.Count > 1)
                return "More than one pet has this name. Use distinct pet names.";

            var vaccinations = await records
                .GetOwnedVaccinationsAsync(userId, pets[0].Id);

            return JsonSerializer.Serialize(vaccinations);
        }

        [McpServerTool(Name = "randevu_olustur")]
        [Description("Book an appointment for your own pet. Subject to approval.")]
        public static async Task<string> CreateAppointment(
            [Description("Your pet's name")] string hayvanAdi,
            [Description("Veterinarian ID")] int hekimId,
            [Description("Clinic service ID")] int hizmetId,
            [Description("Local appointment time yyyy-MM-dd HH:mm")]
            string tarihSaat,
            ClaimsPrincipal user,
            BookingService booking,
            PatientRecordsService records)
        {
            var userId = GetMemberId(user);

            if (!DateTime.TryParseExact(tarihSaat,
                "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var date))
                return "Invalid date or time. Use yyyy-MM-dd HH:mm.";

            var pets = await records
                .FindOwnedPetsAsync(userId, hayvanAdi);

            if (pets.Count != 1)
                return "Choose a uniquely named pet belonging to your account.";

            var result = await booking.SaveAsync(userId,
                new AppointmentForm
                {
                    PetId = pets[0].Id,
                    VeterinarianId = hekimId,
                    ClinicServiceId = hizmetId,
                    AppointmentDateTime = date
                });

            if (result.Error != null)
                return result.Error;

            return JsonSerializer.Serialize(new
            {
                appointmentId = result.AppointmentId,
                status = "Pending",
                message = "Appointment created successfully."
            });
        }

        private static string GetMemberId(ClaimsPrincipal user)
        {
            if (user.Identity?.IsAuthenticated != true ||
                !user.IsInRole("Üye"))
                throw new UnauthorizedAccessException();

            return user.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new UnauthorizedAccessException();
        }
    }
}

