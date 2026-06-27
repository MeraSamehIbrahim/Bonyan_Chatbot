using BonyanChatbot.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BonyanChatbot.Controllers
{
    public class HomeController : Controller
    {
        private readonly BonyanDbContext _context;

        public HomeController(BonyanDbContext context)
        {
            _context = context;
        }

        // REMOVE WHEN MOVING TO MAIN PROJECT
        public async Task<IActionResult> Index()
        {
            var users = await _context.Users
                .Include(u => u.Employee)
                .ToListAsync();
            return View(users);
        }
    }
}