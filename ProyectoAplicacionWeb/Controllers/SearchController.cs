using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;
using ProyectoAplicacionWeb.Services.Interfaces;

namespace ProyectoAplicacionWeb.Controllers
{
    public class SearchController : Controller
    {
        private readonly ISearchService _searchService;
        private readonly LitSurfContext _context;

        public SearchController(ISearchService searchService, LitSurfContext context)
        {
            _searchService = searchService;
            _context       = context;
        }

        public async Task<IActionResult> Index(string q)
        {
            var resultados = await _searchService.SearchBooksAsync(q);
            ViewBag.Query = q ?? "";

            HashSet<int> enLibrero = new();
            if (int.TryParse(HttpContext.Session.GetString("UserId"), out int uid))
            {
                enLibrero = (await _context.UserBooks
                    .Where(u => u.UserId == uid)
                    .Select(u => u.BookId)
                    .ToListAsync())
                    .ToHashSet();
            }
            ViewBag.EnLibrero  = enLibrero;
            ViewBag.IsLoggedIn = uid > 0;

            return View(resultados);
        }
    }
}