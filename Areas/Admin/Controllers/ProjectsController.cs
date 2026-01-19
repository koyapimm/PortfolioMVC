using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PortfolioMVC.Models;

namespace PortfolioMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProjectsController : Controller
    {
        private readonly PortfolioContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProjectsController(PortfolioContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            var projects = await _context.ProjectTables
                .Include(p => p.Category)
                .ToListAsync();
            return View(projects);
        }

        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(_context.CategoryTables, "CategoryId", "CategoryName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProjectTable model, IFormFile? ImageFile)
        {
            if (ModelState.IsValid)
            {
                var person = await _context.PersonsTables.FirstOrDefaultAsync();
                if (person != null) model.PersonId = person.PersonId;

                // Dosya yükleme işlemi
                if (ImageFile != null && ImageFile.Length > 0)
                {
                    model.ImageUrl = await SaveImageAsync(ImageFile);
                }

                _context.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Proje başarıyla eklendi!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = new SelectList(_context.CategoryTables, "CategoryId", "CategoryName", model.CategoryId);
            return View(model);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.ProjectTables.FindAsync(id);
            if (item == null) return NotFound();
            ViewBag.Categories = new SelectList(_context.CategoryTables, "CategoryId", "CategoryName", item.CategoryId);
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProjectTable model, IFormFile? ImageFile)
        {
            if (id != model.ProjectId) return NotFound();
            if (ModelState.IsValid)
            {
                // Dosya yükleme işlemi
                if (ImageFile != null && ImageFile.Length > 0)
                {
                    // Eski dosyayı sil
                    if (!string.IsNullOrEmpty(model.ImageUrl) && model.ImageUrl.StartsWith("/uploads/"))
                    {
                        var oldPath = Path.Combine(_webHostEnvironment.WebRootPath, model.ImageUrl.TrimStart('/'));
                        if (System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }
                    }
                    model.ImageUrl = await SaveImageAsync(ImageFile);
                }

                _context.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Proje başarıyla güncellendi!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = new SelectList(_context.CategoryTables, "CategoryId", "CategoryName", model.CategoryId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.ProjectTables.FindAsync(id);
            if (item != null)
            {
                // Dosyayı sil
                if (!string.IsNullOrEmpty(item.ImageUrl) && item.ImageUrl.StartsWith("/uploads/"))
                {
                    var imagePath = Path.Combine(_webHostEnvironment.WebRootPath, item.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                _context.ProjectTables.Remove(item);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Proje başarıyla silindi!";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<string> SaveImageAsync(IFormFile imageFile)
        {
            // Uploads klasörünü oluştur
            var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "projects");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            // Benzersiz dosya adı oluştur
            var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(imageFile.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // Dosyayı kaydet
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            return "/uploads/projects/" + uniqueFileName;
        }
    }
}
