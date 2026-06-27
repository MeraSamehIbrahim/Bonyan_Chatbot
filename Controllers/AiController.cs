using BonyanChatbot.Models;
using BonyanChatbot.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BonyanChatbot.Controllers
{
    public class AiController : Controller
    {
        private readonly ChatDataService _chatDataService;
        private readonly GroqService _groqService;
        private readonly BonyanDbContext _context;

        public AiController(ChatDataService chatDataService, GroqService groqService, BonyanDbContext context)
        {
            _chatDataService = chatDataService;
            _groqService = groqService;
            _context = context;
        }

        // REMOVE WHEN MOVING TO MAIN PROJECT — replace with session reading
        [HttpGet]
        public async Task<IActionResult> Chat(int userId, int employeeId, string role)
        {
            // Store in session
            HttpContext.Session.SetInt32("UserId", userId);
            HttpContext.Session.SetInt32("EmployeeId", employeeId);
            HttpContext.Session.SetString("Role", role);

            // Get user name to display
            var user = await _context.Users
                .Include(u => u.Employee)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            var userName = user != null
                ? $"{user.Employee.FirstName} {user.Employee.LastName}"
                : "Unknown";

            ViewBag.UserName = userName;
            ViewBag.Role = role;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] ChatRequest request)
        {
            // REMOVE WHEN MOVING TO MAIN PROJECT — replace with session reading
            var role = HttpContext.Session.GetString("Role");
            var employeeId = HttpContext.Session.GetInt32("EmployeeId");
            var userId = HttpContext.Session.GetInt32("UserId");

            if (string.IsNullOrEmpty(role))
                return Json(new { success = false, message = "Session expired. Please go back and select a user." });

            // Get user name
            var user = await _context.Users
                .Include(u => u.Employee)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            var userName = user != null
                ? $"{user.Employee.FirstName} {user.Employee.LastName}"
                : "Unknown";

            // Get filtered data based on role
            var filteredData = await _chatDataService.GetFilteredDataAsync(role, employeeId);

            // Ask Groq
            var answer = await _groqService.AskAsync(filteredData, request.Message, role, userName);

            return Json(new { success = true, message = answer });
        }
    }

    public class ChatRequest
    {
        public string Message { get; set; } = string.Empty;
    }
}