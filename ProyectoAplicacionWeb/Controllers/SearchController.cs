using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;

namespace ProyectoAplicacionWeb.Controllers
{
    public class SearchController : Controller
    {
        private readonly LitSurfContext _context;

        public SearchController(LitSurfContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
            {
                ViewBag.Query = "";
                return View(new List<BookIndexDto>());
            }

            var resultados = await _context.Books
                .Where(b =>
                    b.BookName.Contains(q) ||
                    b.Author.AuthorName.Contains(q) ||
                    b.Genre.GenreName.Contains(q))
                .Select(b => new BookIndexDto
                {
                    BookId = b.BookId,
                    BookName = b.BookName,
                    AuthorName = b.Author.AuthorName,
                    GenreName = b.Genre.GenreName,
                    EditorialName = b.Editorial != null
                                    ? b.Editorial.EditorialName
                                    : "Sin editorial",
                    LanguageName = b.Language != null
                                    ? b.Language.LangName
                                    : "Sin idioma",
                    Cover = b.Cover,
                    Isbn = b.Isbn,
                    Pages = b.Pages
                })
                .ToListAsync();

            ViewBag.Query = q;
            return View(resultados);
        }
    }
}