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

        public SearchController(ISearchService searchService)
        {
            _searchService = searchService;
        }

        public async Task<IActionResult> Index(string q)
        {
            var resultados = await _searchService.SearchBooksAsync(q);
            ViewBag.Query = q ?? "";
            return View(resultados);
        }
    }
}