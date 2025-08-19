using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    public class ReservationController : Controller
    {
        private readonly LibraryContext _context;
        public ReservationController(LibraryContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var reservations = _context.Reservation
                .Include(r => r.Book)
                .Include(r => r.Guest);
            return View(await reservations.ToListAsync());
        }

        public IActionResult Create()
        {
            if (HttpContext.Session.GetInt32("GuestID") == null)
            {
                TempData["ErrorMessage"] = "Please login as Guest to reserve a book.";
                return RedirectToAction("Login", "Guest");
            }

            ViewBag.Books = _context.Book.ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Reservation reservation)
        {
            if (HttpContext.Session.GetInt32("GuestID") == null)
            {
                TempData["ErrorMessage"] = "Please login as Guest to reserve a book.";
                return RedirectToAction("Login", "Guest");
            }

            reservation.GuestID = HttpContext.Session.GetInt32("GuestID").Value;
            reservation.ReservationDate = DateTime.Now;

            _context.Reservation.Add(reservation);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var reservation = await _context.Reservation.FindAsync(id);
            if (reservation != null)
            {
                _context.Reservation.Remove(reservation);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
