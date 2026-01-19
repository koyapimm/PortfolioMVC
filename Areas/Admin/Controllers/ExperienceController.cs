using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioMVC.Models;

namespace PortfolioMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ExperienceController : Controller
    {
        private readonly PortfolioContext _context;
        public ExperienceController(PortfolioContext context) => _context = context;

        public async Task<IActionResult> Index() => View(await _context.ExperienceTables.ToListAsync());
        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ExperienceTable model)
        {
            if (ModelState.IsValid)
            {
                var person = await _context.PersonsTables.FirstOrDefaultAsync();
                if (person != null) model.PersonId = person.PersonId;
                _context.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Deneyim eklendi!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.ExperienceTables.FindAsync(id);
            return item == null ? NotFound() : View(item);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ExperienceTable model)
        {
            if (id != model.ExperienceId) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Deneyim güncellendi!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.ExperienceTables.FindAsync(id);
            if (item != null) { _context.Remove(item); await _context.SaveChangesAsync(); TempData["Success"] = "Silindi!"; }
            return RedirectToAction(nameof(Index));
        }
    }
}
