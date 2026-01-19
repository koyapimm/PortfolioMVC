using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioMVC.Models;

namespace PortfolioMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MessagesController : Controller
    {
        private readonly PortfolioContext _context;

        public MessagesController(PortfolioContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var messages = await _context.MessagesTables
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();
            return View(messages);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var message = await _context.MessagesTables.FindAsync(id);
            if (message == null) return NotFound();

            // Okundu olarak işaretle
            if (message.IsRead == false)
            {
                message.IsRead = true;
                await _context.SaveChangesAsync();
            }
            return View(message);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.MessagesTables.FindAsync(id);
            if (item != null)
            {
                _context.MessagesTables.Remove(item);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Mesaj başarıyla silindi!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
