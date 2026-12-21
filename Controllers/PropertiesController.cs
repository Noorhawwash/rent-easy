using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RentEasy.Data;
using RentEasy.Models;

namespace RentEasy.Controllers
{
    public class PropertiesController : Controller
    {
        private readonly DataContext _context;

        public PropertiesController(DataContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Set<Property>().ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var model = await _context.Set<Property>().FirstOrDefaultAsync(x => x.PropertyId == id);
            if (model == null) return NotFound();
            return View(model);
        }

        [Authorize(Roles = "Admin,Landlord")]
        public async Task<IActionResult> Create()
        {
            await LoadLists();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Landlord")]
        public async Task<IActionResult> Create([Bind("PropertyId,ListingCode,Title,Address,City,MonthlyRent,PropertyType")] Property model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(model);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(string.Empty, "Could not save this record. Check that its unique values and related records are valid.");
                }
            }
            await LoadLists(model);
            return View(model);
        }

        [Authorize(Roles = "Admin,Landlord")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var model = await _context.Set<Property>().FindAsync(id);
            if (model == null) return NotFound();
            await LoadLists(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Landlord")]
        public async Task<IActionResult> Edit(int id, [Bind("PropertyId,ListingCode,Title,Address,City,MonthlyRent,PropertyType")] Property model)
        {
            if (id != model.PropertyId) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(model);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.Set<Property>().AnyAsync(x => x.PropertyId == id)) return NotFound();
                    throw;
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(string.Empty, "Could not save this record. Check that its unique values and related records are valid.");
                }
            }
            await LoadLists(model);
            return View(model);
        }

        [Authorize(Roles = "Admin,Landlord")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var model = await _context.Set<Property>().FirstOrDefaultAsync(x => x.PropertyId == id);
            if (model == null) return NotFound();
            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Landlord")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var model = await _context.Set<Property>().FindAsync(id);
            if (model == null) return NotFound();
            try
            {
                _context.Remove(model);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "This record could not be deleted. Check related records first.");
                return View("Delete", await _context.Set<Property>().FirstAsync(x => x.PropertyId == id));
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadLists(Property? model = null)
        {
            await Task.CompletedTask;
        }
    }
}

