using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RentEasy.Data;
using RentEasy.Models;

namespace RentEasy.Controllers
{
    public class PropertyDetailsController : Controller
    {
        private readonly DataContext _context;

        public PropertyDetailsController(DataContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Set<PropertyDetails>().Include(x => x.Property).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var model = await _context.Set<PropertyDetails>().Include(x => x.Property).FirstOrDefaultAsync(x => x.PropertyDetailsId == id);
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
        public async Task<IActionResult> Create([Bind("PropertyDetailsId,PropertyId,Bedrooms,Bathrooms,AreaSqm,IsFurnished,Description")] PropertyDetails model)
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
            var model = await _context.Set<PropertyDetails>().FindAsync(id);
            if (model == null) return NotFound();
            await LoadLists(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Landlord")]
        public async Task<IActionResult> Edit(int id, [Bind("PropertyDetailsId,PropertyId,Bedrooms,Bathrooms,AreaSqm,IsFurnished,Description")] PropertyDetails model)
        {
            if (id != model.PropertyDetailsId) return NotFound();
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
                    if (!await _context.Set<PropertyDetails>().AnyAsync(x => x.PropertyDetailsId == id)) return NotFound();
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
            var model = await _context.Set<PropertyDetails>().Include(x => x.Property).FirstOrDefaultAsync(x => x.PropertyDetailsId == id);
            if (model == null) return NotFound();
            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Landlord")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var model = await _context.Set<PropertyDetails>().FindAsync(id);
            if (model == null) return NotFound();
            try
            {
                _context.Remove(model);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "This record could not be deleted. Check related records first.");
                return View("Delete", await _context.Set<PropertyDetails>().Include(x => x.Property).FirstAsync(x => x.PropertyDetailsId == id));
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadLists(PropertyDetails? model = null)
        {
        ViewData["PropertyId"] = new SelectList(await _context.Set<Property>().ToListAsync(), "PropertyId", "Title", model?.PropertyId);
        }
    }
}

