using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers
{
    public class IssueReturnController : Controller
    {
        private readonly LibraryContext _context;

        public IssueReturnController(LibraryContext context)
        {
            _context = context;
        }

        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("IsAdmin") != "true")
            {
                return RedirectToAction("Login", "Admin");
            }

            ViewBag.BookList = _context.Book
                .Select(b => new SelectListItem
                {
                    Value = b.BookID.ToString(),
                    Text = b.Title
                }).ToList();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(IssueReturn issueReturn)
        {
            if (HttpContext.Session.GetString("IsAdmin") != "true")
            {
                return RedirectToAction("Login", "Admin");
            }

            issueReturn.IssueDate = DateTime.Now;
            _context.IssueReturn.Add(issueReturn);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("IsAdmin") != "true")
            {
                return RedirectToAction("Login", "Admin");
            }

            var issues = _context.IssueReturn.Include(ir => ir.Book).ToList();
            return View(issues);
        }

        [HttpGet, ActionName("Return")]
        public IActionResult Return(int id)
        {
            if (HttpContext.Session.GetString("IsAdmin") != "true")
            {
                return RedirectToAction("Login", "Admin");
            }

            var issue = _context.IssueReturn.FirstOrDefault(i => i.IssueReturnID == id);
            if (issue != null)
            {
                issue.ReturnDate = DateTime.Now;
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }

}
