using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    public class MessageController : Controller
    {
        private readonly LibraryContext _context;

        public MessageController(LibraryContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var messages = await _context.Message.Include(m => m.Guest).ToListAsync();
            return View(messages);
        }
        public IActionResult Create()
        {
            if (HttpContext.Session.GetInt32("GuestID") == null)
            {
                TempData["ErrorMessage"] = "Please log in as a guest to leave a message.";
                return RedirectToAction("Login", "Guest");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Message message)
        {
            int? guestId = HttpContext.Session.GetInt32("GuestID");

            if (guestId == null)
            {
                TempData["ErrorMessage"] = "Guest login required.";
                return RedirectToAction("Login", "Guest");
            }

            message.GuestID = guestId.Value;
            message.DateTime = DateTime.Now;
            _context.Message.Add(message);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Message sent successfully!";
            return RedirectToAction("Create");
        }
    }
}
