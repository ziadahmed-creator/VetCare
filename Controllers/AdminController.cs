using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCare.Data;
using VetCare.Models;

namespace VetCare.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalServices =
                await _context.ClinicServices.CountAsync();

            ViewBag.TotalVeterinarians =
                await _context.Veterinarians.CountAsync();

            ViewBag.TotalPets =
                await _context.Pets.CountAsync();

            ViewBag.TotalAppointments =
                await _context.Appointments.CountAsync();

            ViewBag.PendingAppointments =
                await _context.Appointments.CountAsync(
                    a => a.Status == AppointmentStatus.Pending);

            return View();
        }
    }
}