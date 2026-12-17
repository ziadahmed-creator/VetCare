using VetCare.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using VetCare.Data;
using VetCare.Models;

namespace VetCare.Controllers
{
    [Authorize(Roles = "Admin,Veteriner,Üye")]
    public class VaccinationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PatientRecordsService _records;

        public VaccinationsController(ApplicationDbContext context, PatientRecordsService records)
        {
            _context = context;
            _records = records;
        }

        private string UserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        private IQueryable<Pet> MedicalPets()
        {
            return _records.MedicalPets(UserId,
                User.IsInRole("Admin"),
                User.IsInRole("Veteriner"));
        }

        public async Task<IActionResult> Index()
        {
            var userId = UserId;
            var medicalIds = MedicalPets().Select(p => p.Id);

            ViewBag.ManageablePetIds =
                (await medicalIds.ToListAsync()).ToHashSet();

            return View(await _records.VisibleRecords(userId, User.IsInRole("Admin"), User.IsInRole("Veteriner")).Include(v => v.Pet).OrderByDescending(v => v.VaccinationDate).ToListAsync());
        }

        [Authorize(Roles = "Admin,Veteriner")]
        public async Task<IActionResult> Create()
        {
            await LoadPets();

            return View("Form", new VaccinationRecord
            {
                VaccinationDate = DateTime.Today
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Veteriner")]
        public async Task<IActionResult> Create(
            [Bind("PetId,VaccineName,VaccinationDate,NextDoseDate,Notes")]
            VaccinationRecord record)
        {
            await ValidateRecord(record);

            if (!ModelState.IsValid)
            {
                await LoadPets(record.PetId);
                return View("Form", record);
            }

            _context.VaccinationRecords.Add(record);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin,Veteriner")]
        public async Task<IActionResult> Edit(int id)
        {
            var record = await FindRecord(id);

            if (record == null)
                return NotFound();

            await LoadPets(record.PetId);
            return View("Form", record);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Veteriner")]
        public async Task<IActionResult> Edit(int id,
            [Bind("PetId,VaccineName,VaccinationDate,NextDoseDate,Notes")]
            VaccinationRecord input)
        {
            var record = await FindRecord(id);

            if (record == null)
                return NotFound();

            input.Id = id;
            await ValidateRecord(input);

            if (!ModelState.IsValid)
            {
                await LoadPets(input.PetId);
                return View("Form", input);
            }

            record.PetId = input.PetId;
            record.VaccineName = input.VaccineName;
            record.VaccinationDate = input.VaccinationDate;
            record.NextDoseDate = input.NextDoseDate;
            record.Notes = input.Notes;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Veteriner")]
        public async Task<IActionResult> Delete(int id)
        {
            var record = await FindRecord(id);

            if (record == null)
                return NotFound();

            _context.VaccinationRecords.Remove(record);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private Task<VaccinationRecord?> FindRecord(int id)
        {
            var petIds = MedicalPets().Select(p => p.Id);

            return _context.VaccinationRecords
                .FirstOrDefaultAsync(v =>
                    v.Id == id && petIds.Contains(v.PetId));
        }

        private async Task LoadPets(int? selected = null)
        {
            ViewBag.PetId = new SelectList(
                await MedicalPets().ToListAsync(),
                "Id", "Name", selected);
        }

        private async Task ValidateRecord(VaccinationRecord record)
        {
            if (!await MedicalPets().AnyAsync(p => p.Id == record.PetId))
            {
                ModelState.AddModelError("PetId",
                    "Select an authorized patient.");
            }

            if (record.VaccinationDate == default ||
                record.VaccinationDate.Date > DateTime.Today)
            {
                ModelState.AddModelError("VaccinationDate",
                    "Enter a valid vaccination date.");
            }
        }
    }
}

