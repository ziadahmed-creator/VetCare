using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCare.Data;
using VetCare.Models;

namespace VetCare.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ClinicSettingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClinicSettingsController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.ClinicSettings
                .OrderBy(c => c.DayOfWeek)
                .ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            var settings = await _context.ClinicSettings
                .FirstOrDefaultAsync(c => c.Id == id);

            if (settings == null)
                return NotFound();

            return View(settings);
        }

        public IActionResult Create()
        {
            return View(new ClinicSettings());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("DayOfWeek,OpeningTime,ClosingTime,IsClosed")]
            ClinicSettings settings)
        {
            await ValidateSchedule(settings);

            if (ModelState.IsValid)
            {
                _context.ClinicSettings.Add(settings);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(settings);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            var settings =
                await _context.ClinicSettings.FindAsync(id);

            if (settings == null)
                return NotFound();

            return View(settings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,DayOfWeek,OpeningTime,ClosingTime,IsClosed")]
            ClinicSettings settings)
        {
            if (id != settings.Id)
                return NotFound();

            if (!await _context.ClinicSettings
                .AnyAsync(c => c.Id == id))
                return NotFound();

            await ValidateSchedule(settings);

            if (ModelState.IsValid)
            {
                _context.Update(settings);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(settings);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            var settings =
                await _context.ClinicSettings.FindAsync(id);

            if (settings == null)
                return NotFound();

            return View(settings);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var settings =
                await _context.ClinicSettings.FindAsync(id);

            if (settings == null)
                return NotFound();

            _context.ClinicSettings.Remove(settings);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private async Task ValidateSchedule(ClinicSettings settings)
        {
            if (await _context.ClinicSettings.AnyAsync(c =>
                c.DayOfWeek == settings.DayOfWeek &&
                c.Id != settings.Id))
            {
                ModelState.AddModelError("DayOfWeek",
                    "Working hours already exist for this day.");
            }
        }
    }
}