using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;
using ProyectoAplicacionWeb.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProyectoAplicacionWeb.Controllers
{
    public class BooksController : Controller
    {
        private readonly LitSurfContext _context;
        private readonly OpenLibraryService _openLibrary;

        public BooksController(LitSurfContext context, OpenLibraryService openLibrary)
        {
            _context = context;
            _openLibrary = openLibrary;
        }

        private void CargarSelectLists(Book? book = null)
        {
            ViewData["AuthorId"] = new SelectList(
                _context.Authors, "AuthorId", "AuthorName", book?.AuthorId);

            ViewData["EditorialId"] = new SelectList(
                _context.Editorials, "EditorialId", "EditorialName", book?.EditorialId);

            ViewData["GenreId"] = new SelectList(
                _context.Genres, "GenreId", "GenreName", book?.GenreId);

            ViewData["LanguageId"] = new SelectList(
                _context.Languages, "LanguageId", "LangName", book?.LanguageId);
        }


        // GET: Books
        public async Task<IActionResult> Index()
        {
            var books = await _context.Books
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

            return View(books);
        }

        // GET: Books/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var book = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Editorial)
                .Include(b => b.Genre)
                .Include(b => b.Language)
                .FirstOrDefaultAsync(m => m.BookId == id);

            if (book == null)
                return NotFound();

            return View(book);
        }

        // GET: Books/Create
        public IActionResult Create()
        {
            CargarSelectLists();
            return View();
        }

        // POST: Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("BookId,BookName,Description,Pages,GenreId,AuthorId," +
                  "EditorialId,PublishingDate,Edition,LanguageId,Cover,Isbn")]
            Book book)
        {
            if (ModelState.IsValid)
            {
                _context.Add(book);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            CargarSelectLists(book);
            return View(book);
        }

        // GET: Books/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var book = await _context.Books.FindAsync(id);

            if (book == null)
                return NotFound();

            CargarSelectLists(book);
            return View(book);
        }

        // POST: Books/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("BookId,BookName,Description,Pages,GenreId,AuthorId," +
                  "EditorialId,PublishingDate,Edition,LanguageId,Cover,Isbn")]
            Book book)
        {
            if (id != book.BookId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(book);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookExists(book.BookId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            CargarSelectLists(book);
            return View(book);
        }

        // GET: Books/Delete/
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var book = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Editorial)
                .Include(b => b.Genre)
                .Include(b => b.Language)
                .FirstOrDefaultAsync(m => m.BookId == id);

            if (book == null)
                return NotFound();

            return View(book);
        }

        // POST: Books/Delete/
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book != null)
                _context.Books.Remove(book);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BookExists(int id)
        {
            return _context.Books.Any(e => e.BookId == id);
        }

        // Open Library web service 
        public IActionResult BuscarIsbn()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ConsultarIsbn(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
            {
                ViewBag.Error = "Debes ingresar un ISBN.";
                return View("BuscarIsbn");
            }

            var resultado = await _openLibrary.GetBookByIsbnAsync(isbn);

            if (resultado == null)
            {
                ViewBag.Error = $"No se encontró información para el ISBN: {isbn}";
                return View("BuscarIsbn");
            }

            return View("ResultadoIsbn", resultado);
        }

        // GET: Books/AgregarDesdeIsbn
        public async Task<IActionResult> AgregarDesdeIsbn(
            string titulo, string autor, string editorial,
            int paginas, string portada, string isbn)
        {
            var autorExistente = await _context.Authors
                .FirstOrDefaultAsync(a => a.AuthorName == autor);

            if (autorExistente == null)
            {
                autorExistente = new Author { AuthorName = autor };
                _context.Authors.Add(autorExistente);
                await _context.SaveChangesAsync();
            }

            var editorialExistente = await _context.Editorials
                .FirstOrDefaultAsync(e => e.EditorialName == editorial);

            if (editorialExistente == null && !string.IsNullOrEmpty(editorial))
            {
                editorialExistente = new Editorial { EditorialName = editorial };
                _context.Editorials.Add(editorialExistente);
                await _context.SaveChangesAsync();
            }
            var book = new Book
            {
                BookName = titulo,
                Pages = paginas,
                Cover = portada,
                Isbn = isbn,
                AuthorId = autorExistente.AuthorId,
                EditorialId = editorialExistente?.EditorialId
            };

            CargarSelectLists(book);
            return View("Create", book);
        }
    }
}