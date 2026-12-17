using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using VetCare.Data;
using VetCare.Models;
using VetCare.Services;

namespace VetCare.Controllers
{
    [Authorize(Roles = "Admin,Veteriner,Üye")]
    public class AppointmentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly BookingService _booking;

        public AppointmentsController(
            ApplicationDbContext context, BookingService booking)
        {
            _context = context;
            _booking = booking;
        }

        private string UserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public async Task<IActionResult> Index()
        {
            var userId = UserId;

            var query = _context.Appointments
                .Include(a => a.Pet)
                .Include(a => a.Veterinarian)
                .Include(a => a.ClinicService)
                .AsQueryable();

            if (!User.IsInRole("Admin"))
            {
                if (User.IsInRole("Veteriner"))
                    query = query.Where(a =>
                        a.Veterinarian!.UserId == userId ||
                        a.Pet!.OwnerId == userId);
                else
                    query = query.Where(a => a.Pet!.OwnerId == userId);
            }

            return View(await query
                .OrderByDescending(a => a.AppointmentDateTime)
                .ToListAsync());
        }

        [Authorize(Roles = "Üye")]
        public async Task<IActionResult> Create()
        {
            await LoadOptions();

            return View("Form", new AppointmentForm
            {
                AppointmentDateTime = DateTime.Today.AddDays(1).AddHours(10)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Üye")]
        public async Task<IActionResult> Create(AppointmentForm input)
        {
            input.Id = 0;
            return await Save(input);
        }

        [Authorize(Roles = "Üye")]
        public async Task<IActionResult> Edit(int id)
        {
            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a =>
                    a.Id == id &&
                    a.Pet!.OwnerId == UserId &&
                    a.Status == AppointmentStatus.Pending);

            if (appointment == null)
                return NotFound();

            await LoadOptions();

            return View("Form", new AppointmentForm
            {
                Id = appointment.Id,
                PetId = appointment.PetId,
                VeterinarianId = appointment.VeterinarianId,
                ClinicServiceId = appointment.ClinicServiceId,
                AppointmentDateTime = appointment.AppointmentDateTime
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Üye")]
        public async Task<IActionResult> Edit(int id, AppointmentForm input)
        {
            if (id <= 0)
                return NotFound();

            input.Id = id;
            return await Save(input);
        }

        private async Task<IActionResult> Save(AppointmentForm input)
        {
            if (ModelState.IsValid)
            {
                var result = await _booking.SaveAsync(UserId, input);

                if (result.Error == null)
                    return RedirectToAction(nameof(Index));

                ModelState.AddModelError(string.Empty, result.Error);
            }

            await LoadOptions();
            return View("Form", input);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Veteriner")]
        public async Task<IActionResult> ChangeStatus(
            int id, string operation, string? notes)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Veterinarian)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
                return NotFound();

            var assignedVet = User.IsInRole("Veteriner") &&
                appointment.Veterinarian?.UserId == UserId;

            if (!User.IsInRole("Admin") && !assignedVet)
                return Forbid();

            if (operation == "Approve" &&
                appointment.Status == AppointmentStatus.Pending)
                appointment.Status = AppointmentStatus.Approved;
            else if (operation == "Reject" &&
                appointment.Status == AppointmentStatus.Pending)
                appointment.Status = AppointmentStatus.Rejected;
            else if (operation == "Complete" && assignedVet &&
                (appointment.Status == AppointmentStatus.Approved ||
                 appointment.Status == AppointmentStatus.Completed))
            {
                if (string.IsNullOrWhiteSpace(notes) ||
                    notes.Length > 2000)
                {
                    TempData["Error"] =
                        "Enter examination notes (maximum 2000 characters).";
                    return RedirectToAction(nameof(Index));
                }

                appointment.ExaminationNotes = notes.Trim();
                appointment.Status = AppointmentStatus.Completed;
            }
            else
                return BadRequest("Invalid appointment status change.");

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Pet)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
                return NotFound();

            if (!User.IsInRole("Admin") &&
                appointment.Pet?.OwnerId != UserId)
                return NotFound();

            if (appointment.Status != AppointmentStatus.Pending &&
                appointment.Status != AppointmentStatus.Rejected)
            {
                TempData["Error"] =
                    "Only pending or rejected appointments can be deleted.";
                return RedirectToAction(nameof(Index));
            }

            _context.Appointments.Remove(appointment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadOptions()
        {
            ViewBag.PetId = new SelectList(
                await _context.Pets
                    .Where(p => p.OwnerId == UserId).ToListAsync(),
                "Id", "Name");

            ViewBag.VeterinarianId = new SelectList(
                await _context.Veterinarians.ToListAsync(),
                "Id", "FullName");

            ViewBag.ClinicServiceId = new SelectList(
                await _context.ClinicServices.ToListAsync(),
                "Id", "Name");
        }
    }
}
