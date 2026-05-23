using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Filters;
using ProyectoAplicacionWeb.Models;
using ProyectoAplicacionWeb.Models.LitSurf;
using ProyectoAplicacionWeb.Models.DTO;
using System.Diagnostics;
using Activity = ProyectoAplicacionWeb.Models.LitSurf.Activity;
using DiagActivity = System.Diagnostics.Activity;

namespace ProyectoAplicacionWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly LitSurfContext _context;


        public HomeController(ILogger<HomeController> logger, LitSurfContext context)
        {
            _logger = logger;
            _context = context;
        }

        // ── Index ──────────────────────────────────────────
        public async Task<IActionResult> Index()
        {
            var libros = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .OrderByDescending(b => b.BookId)
                .Take(6)
                .ToListAsync();

            var actividad = await _context.Activities
                .Include(a => a.User)
                .Include(a => a.Book)
                .OrderByDescending(a => a.ActionDate)
                .Take(8)
                .ToListAsync();

            List<UserBook> misLibros = new();
            HashSet<int> enLibrero = new();
            if (int.TryParse(HttpContext.Session.GetString("UserId"), out int uid))
            {
                misLibros = await _context.UserBooks
                    .Include(u => u.Book).ThenInclude(b => b.Author)
                    .Where(u => u.UserId == uid && u.Status == "Leyendo")
                    .OrderByDescending(u => u.LastUpdated)
                    .Take(4)
                    .ToListAsync();

                enLibrero = (await _context.UserBooks
                    .Where(u => u.UserId == uid)
                    .Select(u => u.BookId)
                    .ToListAsync())
                    .ToHashSet();
            }

            ViewBag.LibrosRecientes = libros;
            ViewBag.ActividadReciente = actividad;
            ViewBag.MisLibros = misLibros;
            ViewBag.EnLibrero = enLibrero;
            return View();
        }

        // ── Explorar ───────────────────────────────────────
        public async Task<IActionResult> Explorar()
        {
            var libros = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .OrderByDescending(b => b.BookId)
                .ToListAsync();

            // Para el usuario logueado: qué libros ya tiene en algún librero
            HashSet<int> enLibrero = new();
            if (int.TryParse(HttpContext.Session.GetString("UserId"), out int uid))
            {
                enLibrero = (await _context.UserBooks
                    .Where(u => u.UserId == uid)
                    .Select(u => u.BookId)
                    .ToListAsync())
                    .ToHashSet();
            }

            ViewBag.Libros = libros;
            ViewBag.EnLibrero = enLibrero;
            return View();
        }

        // ── Recomendaciones ────────────────────────────────
        public async Task<IActionResult> Recomendaciones()
        {
            // Géneros favoritos del usuario basado en sus UserBooks
            List<Book> recomendados;

            if (int.TryParse(HttpContext.Session.GetString("UserId"), out int uid))
            {
                // Géneros que más ha leído el usuario
                var generosFav = await _context.UserBooks
                    .Where(u => u.UserId == uid)
                    .Include(u => u.Book)
                    .GroupBy(u => u.Book.GenreId)
                    .OrderByDescending(g => g.Count())
                    .Select(g => g.Key)
                    .Take(3)
                    .ToListAsync();

                // Libros de esos géneros que el usuario NO tiene aún
                var librosUsuario = await _context.UserBooks
                    .Where(u => u.UserId == uid)
                    .Select(u => u.BookId)
                    .ToListAsync();

                if (generosFav.Any())
                {
                    recomendados = await _context.Books
                        .Include(b => b.Author)
                        .Include(b => b.Genre)
                        .Where(b => generosFav.Contains(b.GenreId)
                                 && !librosUsuario.Contains(b.BookId))
                        .OrderByDescending(b => b.BookId)
                        .ToListAsync();
                }
                else
                {
                    // Sin historial: mostrar todos
                    recomendados = await _context.Books
                        .Include(b => b.Author)
                        .Include(b => b.Genre)
                        .OrderByDescending(b => b.BookId)
                        .ToListAsync();
                }
            }
            else
            {
                // Visitante: mostrar todos
                recomendados = await _context.Books
                    .Include(b => b.Author)
                    .Include(b => b.Genre)
                    .OrderByDescending(b => b.BookId)
                    .ToListAsync();
            }

            HashSet<int> enLibreroRec = new();
            if (uid > 0)
            {
                enLibreroRec = (await _context.UserBooks
                    .Where(u => u.UserId == uid)
                    .Select(u => u.BookId)
                    .ToListAsync())
                    .ToHashSet();
            }

            var generos = await _context.Genres.OrderBy(g => g.GenreName).ToListAsync();

            ViewBag.Recomendados = recomendados;
            ViewBag.EnLibrero = enLibreroRec;
            ViewBag.Generos = generos;
            return View();
        }

        // ── Comunidad ──────────────────────────────────────
        public async Task<IActionResult> Comunidad()
        {
            var actividad = await _context.Activities
                .Include(a => a.User)
                .Include(a => a.Book)
                .OrderByDescending(a => a.ActionDate)
                .Take(30)
                .ToListAsync();

            ViewBag.Actividad = actividad;
            return View();
        }

        // ── Mis Libros ─────────────────────────────────────
        [RequireLogin]
        public async Task<IActionResult> MisLibros()
        {
            int.TryParse(HttpContext.Session.GetString("UserId"), out int uid);

            var userBooks = await _context.UserBooks
                .Include(u => u.Book).ThenInclude(b => b.Author)
                .Include(u => u.Book).ThenInclude(b => b.Genre)
                .Where(u => u.UserId == uid)
                .OrderByDescending(u => u.LastUpdated)
                .ToListAsync();

            var shelves = await _context.Shelves
                .Include(s => s.ShelfBooks).ThenInclude(sb => sb.Book).ThenInclude(b => b.Author)
                .Where(s => s.UserId == uid)
                .OrderBy(s => s.CreatedAt)
                .ToListAsync();

            var userReviews = await _context.Reviews
                .Where(r => r.UserId == uid)
                .ToListAsync();

            ViewBag.UserBooks    = userBooks;
            ViewBag.Shelves      = shelves;
            ViewBag.UserReviews  = userReviews.ToDictionary(r => r.BookId, r => r.Rating);
            return View();
        }

        // ── CreateShelf POST ───────────────────────────────
        [HttpPost]
        [RequireLogin]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateShelf(string shelfName)
        {
            if (!int.TryParse(HttpContext.Session.GetString("UserId"), out int uid))
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(shelfName))
            {
                TempData["Error"] = "El nombre del librero no puede estar vacío.";
                return RedirectToAction("MisLibros");
            }

            _context.Shelves.Add(new Shelf
            {
                UserId    = uid,
                ShelfName = shelfName.Trim(),
                CreatedAt = DateTime.Now,
            });

            await _context.SaveChangesAsync();
            TempData["Success"] = $"Librero \"{shelfName.Trim()}\" creado.";
            return RedirectToAction("MisLibros");
        }

        // ── DeleteShelf POST ───────────────────────────────
        [HttpPost]
        [RequireLogin]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteShelf(int id)
        {
            if (!int.TryParse(HttpContext.Session.GetString("UserId"), out int uid))
                return RedirectToAction("Login", "Account");

            var shelf = await _context.Shelves
                .FirstOrDefaultAsync(s => s.ShelfId == id && s.UserId == uid);

            if (shelf != null)
            {
                _context.Shelves.Remove(shelf);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Librero eliminado.";
            }

            return RedirectToAction("MisLibros");
        }

        // ── AddToShelf POST ────────────────────────────────
        [HttpPost]
        [RequireLogin]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToShelf(int shelfId, int bookId)
        {
            if (!int.TryParse(HttpContext.Session.GetString("UserId"), out int uid))
                return RedirectToAction("Login", "Account");

            var shelf = await _context.Shelves
                .FirstOrDefaultAsync(s => s.ShelfId == shelfId && s.UserId == uid);

            if (shelf == null) return NotFound();

            bool alreadyIn = await _context.ShelfBooks
                .AnyAsync(sb => sb.ShelfId == shelfId && sb.BookId == bookId);

            if (!alreadyIn)
            {
                _context.ShelfBooks.Add(new ShelfBook
                {
                    ShelfId   = shelfId,
                    BookId    = bookId,
                    AddedDate = DateTime.Now,
                });
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Libro añadido a \"{shelf.ShelfName}\".";
            }
            else
            {
                TempData["Error"] = "El libro ya está en ese librero.";
            }

            return RedirectToAction("MisLibros");
        }

        // ── RemoveFromShelf POST ───────────────────────────
        [HttpPost]
        [RequireLogin]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveFromShelf(int shelfBookId)
        {
            if (!int.TryParse(HttpContext.Session.GetString("UserId"), out int uid))
                return RedirectToAction("Login", "Account");

            var sb = await _context.ShelfBooks
                .Include(x => x.Shelf)
                .FirstOrDefaultAsync(x => x.ShelfBookId == shelfBookId && x.Shelf.UserId == uid);

            if (sb != null)
            {
                _context.ShelfBooks.Remove(sb);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("MisLibros");
        }
        // ── QuickAdd (Añadir / mover libro a librero fijo) ──────────────
        [HttpPost]
        [RequireLogin]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuickAdd(int bookId, string status = "PorLeer")
        {
            var validStatuses = new[] { "PorLeer", "Leyendo", "Leido" };
            if (!validStatuses.Contains(status)) status = "PorLeer";

            if (!int.TryParse(HttpContext.Session.GetString("UserId"), out int uid))
                return RedirectToAction("Login", "Account");

            var existing = await _context.UserBooks
                .FirstOrDefaultAsync(u => u.UserId == uid && u.BookId == bookId);

            if (existing == null)
            {
                _context.UserBooks.Add(new UserBook
                {
                    UserId      = uid,
                    BookId      = bookId,
                    Status      = status,
                    Progress    = status == "Leido" ? 100 : 0,
                    StartDate   = DateTime.Now,
                    LastUpdated = DateTime.Now,
                    FinishDate  = status == "Leido" ? DateTime.Now : null,
                });
                _context.Activities.Add(new Activity
                {
                    UserId     = uid,
                    BookId     = bookId,
                    ActionType = "agrego",
                    ActionDate = DateTime.Now,
                });
            }
            else
            {
                existing.Status      = status;
                existing.LastUpdated = DateTime.Now;
                if (status == "Leido")
                {
                    existing.Progress  = 100;
                    existing.FinishDate ??= DateTime.Now;
                }
            }

            await _context.SaveChangesAsync();

            var referer = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referer)
                && Uri.TryCreate(referer, UriKind.Absolute, out var uri)
                && string.Equals(uri.Host, Request.Host.Host, StringComparison.OrdinalIgnoreCase))
                return Redirect(referer);

            return RedirectToAction("Explorar");
        }
        // ── UpdateBook GET ─────────────────────────────────
        [RequireLogin]
        public async Task<IActionResult> UpdateBook(int id)
        {
            if (!int.TryParse(HttpContext.Session.GetString("UserId"), out int uid))
                return RedirectToAction("Login", "Account");

            var userBook = await _context.UserBooks
                .Include(u => u.Book).ThenInclude(b => b.Author)
                .FirstOrDefaultAsync(u => u.UserBookId == id && u.UserId == uid);

            if (userBook == null) return NotFound();

            return View(userBook);
        }

        // ── UpdateBook POST ────────────────────────────────
        [HttpPost]
        [RequireLogin]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateBook(int id, string status, int progress)
        {
            if (!int.TryParse(HttpContext.Session.GetString("UserId"), out int uid))
                return RedirectToAction("Login", "Account");

            var userBook = await _context.UserBooks
                .FirstOrDefaultAsync(u => u.UserBookId == id && u.UserId == uid);

            if (userBook == null) return NotFound();

            var prevStatus = userBook.Status;
            userBook.Status = status;
            userBook.Progress = progress;
            userBook.LastUpdated = DateTime.Now;

            if (status == "Leido")
            {
                userBook.Progress = 100;
                if (userBook.FinishDate == null) userBook.FinishDate = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            if (prevStatus != status)
            {
                string? actionType = status switch
                {
                    "Leyendo" => "empezo",
                    "Leido"   => "termino",
                    _ => null
                };

                if (actionType != null)
                {
                    _context.Activities.Add(new Activity
                    {
                        UserId     = uid,
                        BookId     = userBook.BookId,
                        ActionType = actionType,
                        ActionDate = DateTime.Now,
                    });
                    await _context.SaveChangesAsync();
                }
            }

            TempData["Success"] = "Libro actualizado.";
            return RedirectToAction("MisLibros");
        }

        // ── RemoveBook POST ────────────────────────────────
        [HttpPost]
        [RequireLogin]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveBook(int id)
        {
            if (!int.TryParse(HttpContext.Session.GetString("UserId"), out int uid))
                return RedirectToAction("Login", "Account");

            var userBook = await _context.UserBooks
                .FirstOrDefaultAsync(u => u.UserBookId == id && u.UserId == uid);

            if (userBook != null)
            {
                _context.UserBooks.Remove(userBook);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("MisLibros");
        }

        // ── BookReviews GET ────────────────────────────────
        public async Task<IActionResult> BookReviews(int id)
        {
            var book = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .Include(b => b.Editorial)
                .Include(b => b.Language)
                .FirstOrDefaultAsync(b => b.BookId == id);

            if (book == null) return NotFound();

            var reviews = await _context.Reviews
                .Include(r => r.User)
                .Where(r => r.BookId == id)
                .OrderByDescending(r => r.ReviewDate)
                .ToListAsync();

            bool yaReseno = false;
            if (int.TryParse(HttpContext.Session.GetString("UserId"), out int uid))
                yaReseno = reviews.Any(r => r.UserId == uid);

            double avgRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0;

            ViewBag.Book      = book;
            ViewBag.Reviews   = reviews;
            ViewBag.YaReseno  = yaReseno;
            ViewBag.AvgRating = avgRating;
            return View();
        }

        // ── WriteReview GET ────────────────────────────────
        [RequireLogin]
        public async Task<IActionResult> WriteReview(int bookId)
        {
            if (!int.TryParse(HttpContext.Session.GetString("UserId"), out int uid))
                return RedirectToAction("Login", "Account");

            var book = await _context.Books
                .Include(b => b.Author)
                .FirstOrDefaultAsync(b => b.BookId == bookId);

            if (book == null) return NotFound();

            var existing = await _context.Reviews
                .FirstOrDefaultAsync(r => r.UserId == uid && r.BookId == bookId);

            ViewBag.Book           = book;
            ViewBag.ExistingReview = existing;
            return View();
        }

        // ── WriteReview POST ───────────────────────────────
        [HttpPost]
        [RequireLogin]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> WriteReview(int bookId, string? reviewTitle, string? comment, int rating)
        {
            if (!int.TryParse(HttpContext.Session.GetString("UserId"), out int uid))
                return RedirectToAction("Login", "Account");

            if (rating < 1 || rating > 5)
            {
                TempData["Error"] = "La calificación debe ser entre 1 y 5.";
                return RedirectToAction("WriteReview", new { bookId });
            }

            var existing = await _context.Reviews
                .FirstOrDefaultAsync(r => r.UserId == uid && r.BookId == bookId);

            if (existing != null)
            {
                existing.ReviewTitle = reviewTitle;
                existing.Comment     = comment;
                existing.Rating      = rating;
                existing.ReviewDate  = DateTime.Now;
            }
            else
            {
                _context.Reviews.Add(new Review
                {
                    UserId      = uid,
                    BookId      = bookId,
                    ReviewTitle = reviewTitle,
                    Comment     = comment,
                    Rating      = rating,
                    ReviewDate  = DateTime.Now,
                });

                _context.Activities.Add(new Activity
                {
                    UserId     = uid,
                    BookId     = bookId,
                    ActionType = "resena",
                    ActionDate = DateTime.Now,
                });
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Reseña guardada.";
            return RedirectToAction("BookReviews", new { id = bookId });
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() =>
         View(new ErrorViewModel
         {
             // Antes decía: Activity.Current?.Id
             RequestId = DiagActivity.Current?.Id ?? HttpContext.TraceIdentifier
         });
    }
}
