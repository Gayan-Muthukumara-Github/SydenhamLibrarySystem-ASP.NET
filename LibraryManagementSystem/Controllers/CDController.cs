using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;


namespace LibraryManagementSystem.Controllers
{
    public class CDController : Controller
    {
        private readonly LibraryContext _context;

        public CDController(LibraryContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.CD.ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CD cd)
        {
            if (ModelState.IsValid)
            {
                _context.CD.Add(cd);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cd);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var cd = await _context.CD.FindAsync(id);
            if (cd == null) return NotFound();
            return View(cd);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(CD cd)
        {
            if (ModelState.IsValid)
            {
                _context.Update(cd);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cd);
        }

        public async Task<IActionResult> Details(int id)
        {
            var cd = await _context.CD.FirstOrDefaultAsync(c => c.CDID == id);
            if (cd == null) return NotFound();
            return View(cd);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var cd = await _context.CD.FirstOrDefaultAsync(c => c.CDID == id);
            if (cd == null) return NotFound();
            return View(cd);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cd = await _context.CD.FindAsync(id);
            if (cd != null)
            {
                _context.CD.Remove(cd);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }

}
