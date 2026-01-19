using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioMVC.Models;

namespace PortfolioMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SkillsController : Controller
    {
        private readonly PortfolioContext _context;

        public SkillsController(PortfolioContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.SkillsTables.ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SkillsTable model)
        {
            if (ModelState.IsValid)
            {
                // Veritabanındaki ilk kişiyi al
                var person = await _context.PersonsTables.FirstOrDefaultAsync();
                if (person != null)
                {
                    model.PersonId = person.PersonId;
                }
                _context.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Yetenek başarıyla eklendi!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.SkillsTables.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SkillsTable model)
        {
            if (id != model.SkillId) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Yetenek başarıyla güncellendi!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.SkillsTables.FindAsync(id);
            if (item != null)
            {
                _context.SkillsTables.Remove(item);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Yetenek başarıyla silindi!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
