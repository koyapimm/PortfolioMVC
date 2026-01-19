using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioMVC.Models;

namespace PortfolioMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly PortfolioContext _context;

        public HomeController(PortfolioContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var person = await _context.PersonsTables
                .Include(p => p.SkillsTables)
                .Include(p => p.EducationTables)
                .Include(p => p.ExperienceTables)
                .Include(p => p.ServicesTables)
                .Include(p => p.ProjectTables)
                    .ThenInclude(pr => pr.Category)
                .Include(p => p.CertificateTables)
                .Include(p => p.AwardsTables)
                .Include(p => p.ArticlesTables)
                .Include(p => p.TestimonialsTables)
                .Include(p => p.SocialLinksTables)
                .Include(p => p.PhoneNumbersTables)
                .FirstOrDefaultAsync();

            return View(person);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(MessagesTable model)
        {
            if (ModelState.IsValid)
            {
                model.CreatedAt = DateTime.Now;
                model.IsRead = false;
                _context.Add(model);
                await _context.SaveChangesAsync();
                TempData["ContactSuccess"] = "Mesajınız başarıyla gönderildi! En kısa sürede size dönüş yapacağız.";
                return RedirectToAction(nameof(Index));
            }
            TempData["ContactError"] = "Mesaj gönderilemedi. Lütfen tüm alanları doldurun.";
            return RedirectToAction(nameof(Index));
        }
    }
}
