using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Filters;
using ProyectoAplicacionWeb.Models.LitSurf;

namespace ProyectoAplicacionWeb.Controllers
{
    [RequireLogin]
    [RequireAdmin]
    public class AdminController : Controller
    {
        private readonly LitSurfContext _context;

        public AdminController(LitSurfContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalBooks = await _context.Books.CountAsync();
            ViewBag.TotalReviews = await _context.Reviews.CountAsync();
            ViewBag.TotalShelves = await _context.Shelves.CountAsync();
            return View();
        }
    }
}