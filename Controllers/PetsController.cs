using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using VetCare.Data;
using VetCare.Models;

namespace VetCare.Controllers
{
    [Authorize(Roles = "Üye")]
    public class PetsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PetsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string OwnerId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public async Task<IActionResult> Index()
        {
            return View(await _context.Pets
                .Where(p => p.OwnerId == OwnerId)
                .ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var pet = await _context.Pets
                .FirstOrDefaultAsync(p =>
                    p.Id == id && p.OwnerId == OwnerId);

            return pet == null ? NotFound() : View(pet);
        }

        public IActionResult Create()
        {
            return View("Form", new Pet
            {
                BirthDate = DateTime.Today
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Name,Species,Breed,BirthDate,Weight")] Pet pet)
        {
            pet.OwnerId = OwnerId;
            ModelState.Remove(nameof(Pet.OwnerId));
            ValidatePet(pet);

            if (!ModelState.IsValid)
                return View("Form", pet);

            _context.Pets.Add(pet);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var pet = await _context.Pets
                .FirstOrDefaultAsync(p =>
                    p.Id == id && p.OwnerId == OwnerId);

            return pet == null
                ? NotFound()
                : View("Form", pet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("Name,Species,Breed,BirthDate,Weight")] Pet input)
        {
            var pet = await _context.Pets
                .FirstOrDefaultAsync(p =>
                    p.Id == id && p.OwnerId == OwnerId);

            if (pet == null)
                return NotFound();

            input.Id = id;
            ModelState.Remove(nameof(Pet.OwnerId));
            ValidatePet(input);

            if (!ModelState.IsValid)
                return View("Form", input);

            pet.Name = input.Name;
            pet.Species = input.Species;
            pet.Breed = input.Breed;
            pet.BirthDate = input.BirthDate;
            pet.Weight = input.Weight;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var pet = await _context.Pets
                .FirstOrDefaultAsync(p =>
                    p.Id == id && p.OwnerId == OwnerId);

            if (pet == null)
                return NotFound();

            if (await _context.Appointments.AnyAsync(a => a.PetId == id)
                || await _context.VaccinationRecords.AnyAsync(v => v.PetId == id))
            {
                TempData["Error"] =
                    "Cannot delete a pet with medical or appointment records.";

                return RedirectToAction(nameof(Index));
            }

            _context.Pets.Remove(pet);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private void ValidatePet(Pet pet)
        {
            if (pet.BirthDate == default ||
                pet.BirthDate.Date > DateTime.Today)
            {
                ModelState.AddModelError("BirthDate",
                    "Enter a valid birth date.");
            }
        }
    }
}
