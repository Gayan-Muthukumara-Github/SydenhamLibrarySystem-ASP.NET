using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly LibraryContext _context;

        public AdminController(LibraryContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var admin = _context.Admin.FirstOrDefault(a => a.AdminUserName == username && a.Password == password);
            if (admin != null)
            {
                HttpContext.Session.SetString("IsAdmin", "true");
                return RedirectToAction("AdminDashboard");
            }

            ViewBag.Error = "Invalid login.";
            return View();
        }

        public IActionResult AdminDashboard()
        {
            if (HttpContext.Session.GetString("IsAdmin") == "true")
            {
                return View();
            }
            return RedirectToAction("Login");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }


}




