using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetCare.Data;
using VetCare.Models;

namespace VetCare.Controllers
{
    [Authorize(Roles = "Admin")]
    public class VeterinarianAvailabilitiesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VeterinarianAvailabilitiesController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.VeterinarianAvailabilities
                .Include(v => v.Veterinarian)
                .OrderBy(v => v.VeterinarianId)
                .ThenBy(v => v.DayOfWeek)
                .ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            var availability = await _context.VeterinarianAvailabilities
                .Include(v => v.Veterinarian)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (availability == null)
                return NotFound();

            return View(availability);
        }

        public async Task<IActionResult> Create()
        {
            await LoadVeterinarians();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("VeterinarianId,DayOfWeek,StartTime,EndTime")]
            VeterinarianAvailability availability)
        {
            await ValidateAvailability(availability);

            if (ModelState.IsValid)
            {
                _context.VeterinarianAvailabilities.Add(availability);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await LoadVeterinarians(availability.VeterinarianId);
            return View(availability);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            var availability =
                await _context.VeterinarianAvailabilities.FindAsync(id);

            if (availability == null)
                return NotFound();

            await LoadVeterinarians(availability.VeterinarianId);

            return View(availability);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,VeterinarianId,DayOfWeek,StartTime,EndTime")]
            VeterinarianAvailability availability)
        {
            if (id != availability.Id)
                return NotFound();

            if (!await _context.VeterinarianAvailabilities
                .AnyAsync(v => v.Id == id))
                return NotFound();

            await ValidateAvailability(availability);

            if (ModelState.IsValid)
            {
                _context.Update(availability);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await LoadVeterinarians(availability.VeterinarianId);
            return View(availability);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            var availability = await _context.VeterinarianAvailabilities
                .Include(v => v.Veterinarian)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (availability == null)
                return NotFound();

            return View(availability);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var availability =
                await _context.VeterinarianAvailabilities.FindAsync(id);

            if (availability == null)
                return NotFound();

            _context.VeterinarianAvailabilities.Remove(availability);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadVeterinarians(int? selectedId = null)
        {
            ViewBag.VeterinarianId = new SelectList(
                await _context.Veterinarians.ToListAsync(),
                "Id", "FullName", selectedId);
        }

        private async Task ValidateAvailability(
            VeterinarianAvailability availability)
        {
            if (!await _context.Veterinarians
                .AnyAsync(v => v.Id == availability.VeterinarianId))
            {
                ModelState.AddModelError("VeterinarianId",
                    "Select a valid veterinarian.");
            }

            var schedules = await _context.VeterinarianAvailabilities
                .Where(v =>
                    v.VeterinarianId == availability.VeterinarianId &&
                    v.DayOfWeek == availability.DayOfWeek &&
                    v.Id != availability.Id)
                .ToListAsync();

            if (schedules.Any(v =>
                availability.StartTime < v.EndTime &&
                availability.EndTime > v.StartTime))
            {
                ModelState.AddModelError("StartTime",
                    "This schedule overlaps with an existing schedule.");
            }
        }
    }
}