using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    public class GuestController : Controller
    {
        private readonly LibraryContext _context;

        public GuestController(LibraryContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string email, string password)
        {
            var guest = _context.Guest.FirstOrDefault(g => g.Email == email && g.Password == password);
            if (guest != null)
            {
                HttpContext.Session.SetString("GuestName", guest.Name);
                HttpContext.Session.SetInt32("GuestID", guest.GuestID);
                HttpContext.Session.SetString("IsGuest", "true");
                HttpContext.Session.Remove("IsAdmin");
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Invalid credentials.";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }


}
