using Microsoft.AspNetCore.Mvc;
using PortfolioMVC.Models;

namespace PortfolioMVC.ViewComponents
{
    public class AdminSidebarViewComponent : ViewComponent
    {
        private readonly PortfolioContext _context;

        public AdminSidebarViewComponent(PortfolioContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var unreadMessages = _context.MessagesTables?.Count(m => m.IsRead == false) ?? 0;
            ViewBag.UnreadMessages = unreadMessages;
            
            // Aktif menü için controller adını al
            ViewBag.CurrentController = ViewContext.RouteData.Values["controller"]?.ToString();
            
            return View();
        }
    }
}
