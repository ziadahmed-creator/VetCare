using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCare.Models;
using VetCare.Data;
[Authorize(Roles = "Admin")]
public class ClinicServicesController : Controller
{
    private readonly ApplicationDbContext _context;

    public ClinicServicesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: CLINICSERVICES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.ClinicServices.ToListAsync());
    }

    // GET: CLINICSERVICES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var clinicservice = await _context.ClinicServices
            .FirstOrDefaultAsync(m => m.Id == id);
        if (clinicservice == null)
        {
            return NotFound();
        }

        return View(clinicservice);
    }

    // GET: CLINICSERVICES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CLINICSERVICES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,Description,DurationMinutes,Price")] ClinicService clinicservice)
    {
        if (ModelState.IsValid)
        {
            _context.Add(clinicservice);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(clinicservice);
    }

    // GET: CLINICSERVICES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var clinicservice = await _context.ClinicServices.FindAsync(id);
        if (clinicservice == null)
        {
            return NotFound();
        }
        return View(clinicservice);
    }

    // POST: CLINICSERVICES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Name,Description,DurationMinutes,Price")] ClinicService clinicservice)
    {
        if (id != clinicservice.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(clinicservice);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClinicServiceExists(clinicservice.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(clinicservice);
    }

    // GET: CLINICSERVICES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var clinicservice = await _context.ClinicServices
            .FirstOrDefaultAsync(m => m.Id == id);
        if (clinicservice == null)
        {
            return NotFound();
        }

        return View(clinicservice);
    }

    // POST: CLINICSERVICES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var clinicservice = await _context.ClinicServices.FindAsync(id);
        if (clinicservice != null)
        {
            _context.ClinicServices.Remove(clinicservice);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ClinicServiceExists(int? id)
    {
        return _context.ClinicServices.Any(e => e.Id == id);
    }
}
