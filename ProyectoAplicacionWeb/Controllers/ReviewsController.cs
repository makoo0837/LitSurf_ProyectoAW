using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Models.LitSurf;
using ProyectoAplicacionWeb.Models.DTO;

namespace ProyectoAplicacionWeb.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly LitSurfContext _context;

        public ReviewsController(LitSurfContext context)
        {
            _context = context;
        }
        private void CargarSelectLists(Review? review = null)
        {
            ViewData["BookId"] = new SelectList(
                _context.Books, "BookId", "BookName", review?.BookId);

            ViewData["UserId"] = new SelectList(
                _context.Users, "UserId", "Username", review?.UserId);
        }
        public async Task<IActionResult> Index()
        {
            var reviews = await _context.Reviews
                .Select(r => new ReviewDTO
                {
                    ReviewId = r.ReviewId,
                    BookName = r.Book.BookName,
                    Username = r.User.Username,
                    ReviewTitle = r.ReviewTitle,
                    Comment = r.Comment,
                    Rating = r.Rating,
                    ReviewDate = r.ReviewDate
                })
                .ToListAsync();

            return View(reviews);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var review = await _context.Reviews
                .Include(r => r.Book)
                .Include(r => r.User)
                .FirstOrDefaultAsync(m => m.ReviewId == id);

            if (review == null) return NotFound();

            return View(review);
        }

        public IActionResult Create()
        {
            CargarSelectLists();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("ReviewId,UserId,BookId,ReviewTitle,Comment,Rating,ReviewDate")]
        Review review)
        {
            if (ModelState.IsValid)
            {
                review.ReviewDate = DateTime.Now;
                _context.Add(review);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            CargarSelectLists(review);
            return View(review);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var review = await _context.Reviews.FindAsync(id);
            if (review == null) return NotFound();

            CargarSelectLists(review);
            return View(review);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("ReviewId,UserId,BookId,ReviewTitle,Comment,Rating,ReviewDate")]
        Review review)
        {
            if (id != review.ReviewId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(review);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReviewExists(review.ReviewId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            CargarSelectLists(review);
            return View(review);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var review = await _context.Reviews
                .Include(r => r.Book)
                .Include(r => r.User)
                .FirstOrDefaultAsync(m => m.ReviewId == id);

            if (review == null) return NotFound();

            return View(review);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review != null)
                _context.Reviews.Remove(review);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ReviewExists(int id)
        {
            return _context.Reviews.Any(e => e.ReviewId == id);
        }
    }
}
