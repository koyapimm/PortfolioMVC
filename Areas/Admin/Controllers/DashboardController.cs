using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioMVC.Models;

namespace PortfolioMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        private readonly PortfolioContext _context;

        public DashboardController(PortfolioContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalProjects = await _context.ProjectTables.CountAsync();
            ViewBag.TotalSkills = await _context.SkillsTables.CountAsync();
            ViewBag.UnreadMessages = await _context.MessagesTables.CountAsync(m => m.IsRead == false);
            ViewBag.TotalMessages = await _context.MessagesTables.CountAsync();
            
            var recentMessages = await _context.MessagesTables
                .OrderByDescending(m => m.CreatedAt)
                .Take(5)
                .ToListAsync();
                
            return View(recentMessages);
        }
    }
}
