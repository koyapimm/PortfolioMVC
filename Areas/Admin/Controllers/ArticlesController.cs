using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioMVC.Models;

namespace PortfolioMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ArticlesController : Controller
    {
        private readonly PortfolioContext _context;
        public ArticlesController(PortfolioContext context) => _context = context;

        public async Task<IActionResult> Index() => View(await _context.ArticlesTables.ToListAsync());
        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ArticlesTable model)
        {
            if (ModelState.IsValid)
            {
                var person = await _context.PersonsTables.FirstOrDefaultAsync();
                if (person != null) model.PersonId = person.PersonId;
                model.Date = DateOnly.FromDateTime(DateTime.Now);
                _context.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Makale eklendi!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.ArticlesTables.FindAsync(id);
            return item == null ? NotFound() : View(item);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ArticlesTable model)
        {
            if (id != model.ArticleId) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Makale güncellendi!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.ArticlesTables.FindAsync(id);
            if (item != null) { _context.Remove(item); await _context.SaveChangesAsync(); TempData["Success"] = "Silindi!"; }
            return RedirectToAction(nameof(Index));
        }
    }
}
