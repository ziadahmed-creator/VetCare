using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCare.Models;
using VetCare.Data;

namespace VetCare.Controllers
{
    [Authorize(Roles = "Admin")]
    public class VeterinariansController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public VeterinariansController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Veterinarians
                .Include(v => v.Services)
                .ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            var veterinarian = await _context.Veterinarians
                .Include(v => v.Services)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (veterinarian == null)
                return NotFound();

            return View(veterinarian);
        }

        public async Task<IActionResult> Create()
        {
            await LoadServices();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("FullName,Specialization,Email,PhoneNumber")]
            Veterinarian veterinarian,
            int[]? serviceIds)
        {
            serviceIds ??= Array.Empty<int>();

            var user = string.IsNullOrWhiteSpace(veterinarian.Email)
                ? null
                : await _userManager.FindByEmailAsync(veterinarian.Email);

            if (user == null)
            {
                ModelState.AddModelError("Email",
                    "Register a user account with this email first.");
            }
            else
            {
                if (await _userManager.IsInRoleAsync(user, "Admin"))
                    ModelState.AddModelError("Email",
                        "An administrator cannot be assigned as a veterinarian.");

                if (await _context.Veterinarians
                    .AnyAsync(v => v.UserId == user.Id))
                    ModelState.AddModelError("Email",
                        "This account is already assigned.");
            }

            var services = await _context.ClinicServices
                .Where(s => serviceIds.Contains(s.Id))
                .ToListAsync();

            if (services.Count == 0 ||
                services.Count != serviceIds.Distinct().Count())
                ModelState.AddModelError(string.Empty,
                    "Select at least one valid clinic service.");

            if (ModelState.IsValid && user != null)
            {
                using var transaction =
                    await _context.Database.BeginTransactionAsync();

                if (!await _userManager.IsInRoleAsync(user, "Veteriner"))
                {
                    var result = await _userManager
                        .AddToRoleAsync(user, "Veteriner");

                    if (!result.Succeeded)
                    {
                        foreach (var error in result.Errors)
                            ModelState.AddModelError(
                                string.Empty, error.Description);

                        await LoadServices(serviceIds);
                        return View(veterinarian);
                    }
                }

                veterinarian.UserId = user.Id;
                veterinarian.Email = user.Email;
                veterinarian.Services = services;

                _context.Veterinarians.Add(veterinarian);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return RedirectToAction(nameof(Index));
            }

            await LoadServices(serviceIds);
            return View(veterinarian);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            var veterinarian = await _context.Veterinarians
                .Include(v => v.Services)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (veterinarian == null)
                return NotFound();

            await LoadServices(
                veterinarian.Services.Select(s => s.Id).ToArray());

            return View(veterinarian);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,FullName,Specialization,Email,PhoneNumber")]
            Veterinarian input,
            int[]? serviceIds)
        {
            if (id != input.Id)
                return NotFound();

            var veterinarian = await _context.Veterinarians
                .Include(v => v.Services)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (veterinarian == null)
                return NotFound();

            serviceIds ??= Array.Empty<int>();

            if (!string.Equals(input.Email, veterinarian.Email,
                StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("Email",
                    "The linked account email cannot be changed here.");
            }

            var services = await _context.ClinicServices
                .Where(s => serviceIds.Contains(s.Id))
                .ToListAsync();

            if (services.Count == 0 ||
                services.Count != serviceIds.Distinct().Count())
                ModelState.AddModelError(string.Empty,
                    "Select at least one valid clinic service.");

            if (ModelState.IsValid)
            {
                veterinarian.FullName = input.FullName;
                veterinarian.Specialization = input.Specialization;
                veterinarian.PhoneNumber = input.PhoneNumber;
                veterinarian.Services = services;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await LoadServices(serviceIds);
            return View(input);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            var veterinarian = await _context.Veterinarians
                .Include(v => v.Services)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (veterinarian == null)
                return NotFound();

            return View(veterinarian);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var veterinarian =
                await _context.Veterinarians.FindAsync(id);

            if (veterinarian == null)
                return NotFound();

            if (await _context.Appointments
                .AnyAsync(a => a.VeterinarianId == id))
            {
                return BadRequest(
                    "Cannot delete a veterinarian with appointment records.");
            }

            using var transaction =
                await _context.Database.BeginTransactionAsync();

            if (veterinarian.UserId != null)
            {
                var user = await _userManager
                    .FindByIdAsync(veterinarian.UserId);

                if (user != null &&
                    await _userManager.IsInRoleAsync(user, "Veteriner"))
                {
                    var result = await _userManager
                        .RemoveFromRoleAsync(user, "Veteriner");

                    if (!result.Succeeded)
                        return BadRequest(
                            "Could not remove veterinarian role.");

                    await _userManager.UpdateSecurityStampAsync(user);
                }
            }

            _context.Veterinarians.Remove(veterinarian);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadServices(int[]? selectedIds = null)
        {
            ViewBag.Services = await _context.ClinicServices
                .OrderBy(s => s.Name)
                .ToListAsync();

            ViewBag.SelectedServiceIds =
                selectedIds ?? Array.Empty<int>();
        }
    }
}