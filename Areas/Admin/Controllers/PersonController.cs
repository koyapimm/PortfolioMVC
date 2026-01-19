using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioMVC.Models;

namespace PortfolioMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PersonController : Controller
    {
        private readonly PortfolioContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public PersonController(PortfolioContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            var person = await _context.PersonsTables.FirstOrDefaultAsync();
            if (person == null)
            {
                // Eğer kişi yoksa yeni oluştur
                person = new PersonsTable { NameSurname = "Yeni Kullanıcı" };
                _context.Add(person);
                await _context.SaveChangesAsync();
            }
            return View(person);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(PersonsTable model)
        {
            if (ModelState.IsValid)
            {
                _context.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Profil güncellendi!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadPhoto(IFormFile photo)
        {
            var person = await _context.PersonsTables.FirstOrDefaultAsync();
            if (person == null)
            {
                TempData["Error"] = "Kişi bulunamadı!";
                return RedirectToAction(nameof(Index));
            }

            if (photo == null || photo.Length == 0)
            {
                TempData["Error"] = "Lütfen bir fotoğraf seçin!";
                return RedirectToAction(nameof(Index));
            }

            // Dosya uzantısı kontrolü
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var extension = Path.GetExtension(photo.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
            {
                TempData["Error"] = "Sadece resim dosyaları yükleyebilirsiniz! (jpg, jpeg, png, gif, webp)";
                return RedirectToAction(nameof(Index));
            }

            // Dosya boyutu kontrolü (5MB max)
            if (photo.Length > 5 * 1024 * 1024)
            {
                TempData["Error"] = "Dosya boyutu 5MB'dan küçük olmalıdır!";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                // Eski fotoğrafı sil (varsa)
                if (!string.IsNullOrEmpty(person.PhotoUrl) && person.PhotoUrl.StartsWith("/uploads/"))
                {
                    var oldFilePath = Path.Combine(_webHostEnvironment.WebRootPath, person.PhotoUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                // Yeni dosya adı oluştur
                var fileName = $"profile_{person.PersonId}_{DateTime.Now:yyyyMMddHHmmss}{extension}";
                var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "photos");
                
                // Klasör yoksa oluştur
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var filePath = Path.Combine(uploadsFolder, fileName);

                // Dosyayı kaydet
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await photo.CopyToAsync(stream);
                }

                // Veritabanını güncelle
                person.PhotoUrl = $"/uploads/photos/{fileName}";
                _context.Update(person);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Profil fotoğrafı başarıyla yüklendi!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Fotoğraf yüklenirken bir hata oluştu: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
