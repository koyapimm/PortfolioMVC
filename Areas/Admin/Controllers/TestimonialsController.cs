using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioMVC.Models;

namespace PortfolioMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TestimonialsController : Controller
    {
        private readonly PortfolioContext _context;
        public TestimonialsController(PortfolioContext context) => _context = context;

        public async Task<IActionResult> Index() => View(await _context.TestimonialsTables.ToListAsync());
        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TestimonialsTable model)
        {
            if (ModelState.IsValid)
            {
                var person = await _context.PersonsTables.FirstOrDefaultAsync();
                if (person != null) model.PersonId = person.PersonId;
                _context.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Referans eklendi!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.TestimonialsTables.FindAsync(id);
            return item == null ? NotFound() : View(item);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TestimonialsTable model)
        {
            if (id != model.TestimonialId) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Referans güncellendi!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.TestimonialsTables.FindAsync(id);
            if (item != null) { _context.Remove(item); await _context.SaveChangesAsync(); TempData["Success"] = "Silindi!"; }
            return RedirectToAction(nameof(Index));
        }
    }
}
