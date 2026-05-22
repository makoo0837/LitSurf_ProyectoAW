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
            if (int.TryParse(HttpContext.Session.GetString("UserId"), out int uid))
            {
                misLibros = await _context.UserBooks
                    .Include(u => u.Book).ThenInclude(b => b.Author)
                    .Where(u => u.UserId == uid && u.Status == "Leyendo")
                    .OrderByDescending(u => u.LastUpdated)
                    .Take(4)
                    .ToListAsync();
            }

            ViewBag.LibrosRecientes = libros;
            ViewBag.ActividadReciente = actividad;
            ViewBag.MisLibros = misLibros;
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

            ViewBag.Recomendados = recomendados;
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

            // Libreros del usuario
            var shelves = await _context.Shelves
                .Where(s => s.UserId == uid)
                .ToListAsync();

            ViewBag.UserBooks = userBooks;
            ViewBag.Shelves = shelves;
            return View();
        }
        // ── QuickAdd (Añadir a mi lista desde Explorar) ──────────────────
        [HttpPost]
        [RequireLogin]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuickAdd(int bookId)
        {
            // 1. Validar sesión con el mismo estilo que ya usas
            if (!int.TryParse(HttpContext.Session.GetString("UserId"), out int uid))
            {
                return RedirectToAction("Login", "Account");
            }

            // 2. Verificar que no lo tenga ya registrado
            bool alreadyExists = await _context.UserBooks
                .AnyAsync(u => u.UserId == uid && u.BookId == bookId);

            if (!alreadyExists)
            {
                // 3. Crear el registro en UserBook
                var newUserBook = new UserBook
                {
                    UserId = uid,
                    BookId = bookId,
                    Status = "Por Leer", // Estado inicial
                    Progress = 0,
                    StartDate = DateTime.Now,
                    LastUpdated = DateTime.Now
                };

                _context.UserBooks.Add(newUserBook);

                // 4. BONUS: Crear la Actividad para la vista "Comunidad"
                var nuevaActividad = new Activity // Usa el alias que ya tienes definido arriba
                {
                    UserId = uid,
                    BookId = bookId,
                    ActionType = "Agregó",
                    ActionDate = DateTime.Now,
              
                };

                _context.Activities.Add(nuevaActividad);

                // 5. Guardar todo en la base de datos
                await _context.SaveChangesAsync();
            }

            // Regresamos a Explorar para que siga navegando
            return RedirectToAction("Explorar");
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
