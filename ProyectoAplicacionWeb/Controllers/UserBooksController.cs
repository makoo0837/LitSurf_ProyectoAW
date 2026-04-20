using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.DTOs;
using ProyectoAplicacionWeb.Models.LitSurf;
using ProyectoAplicacionWeb.Filters;

namespace ProyectoAplicacionWeb.Controllers
{
    [RequireAdmin]
    public class UserBooksController : Controller
    {
        private readonly LitSurfContext _context;

        public UserBooksController(LitSurfContext context)
        {
            _context = context;
        }
        private void CargarSelectLists(UserBook? userBook = null)
        {
            ViewData["BookId"] = new SelectList(
                _context.Books, "BookId", "BookName", userBook?.BookId);
            ViewData["UserId"] = new SelectList(
                _context.Users, "UserId", "Username", userBook?.UserId);
        }
        // GET: UserBooks
        public async Task<IActionResult> Index()
        {
            var userBooks = await _context.UserBooks
                .Select(u => new UserBookDto
                {
                    UserBookId = u.UserBookId,
                    BookName = u.Book.BookName,   
                    Username = u.User.Username,   
                    Status = u.Status,
                    Progress = u.Progress,
                    StartDate = u.StartDate,
                    FinishDate = u.FinishDate,
                    LastUpdated = u.LastUpdated
                })
                .ToListAsync();
            return View(userBooks);  
        }

        // GET: UserBooks/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var userBook = await _context.UserBooks
                .Include(u => u.Book)
                .Include(u => u.User)
                .FirstOrDefaultAsync(m => m.UserBookId == id);

            if (userBook == null) return NotFound();

            return View(userBook);
        }


        // GET: UserBooks/Create
        public IActionResult Create()
        {
            CargarSelectLists();
            return View();
        }

        // POST: UserBooks/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create(
        //    [Bind("UserBookId,UserId,BookId,Status,Progress,StartDate,FinishDate,LastUpdated")]
        //    UserBook userBook)
        //{
        //    if (await _context.UserBooks.AnyAsync(u =>
        //        u.UserId == userBook.UserId && u.BookId == userBook.BookId))
        //    {
        //        ModelState.AddModelError("",
        //            "Este usuario ya tiene registrado ese libro.");
        //        CargarSelectLists(userBook);
        //        return View(userBook);
        //    }

        //    if (ModelState.IsValid)
        //    {
        //        userBook.LastUpdated = DateTime.Now;
        //        _context.Add(userBook);
        //        await _context.SaveChangesAsync();
        //        return RedirectToAction(nameof(Index));
        //    }

        //    CargarSelectLists(userBook);
        //    return View(userBook);
        //}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("UserId,BookId,Status,Progress,StartDate,FinishDate")] UserBook userBook)
        {
            // 👇 ESTO DEBE IR PRIMERO: Limpiar errores de navegación
            ModelState.Remove("User");
            ModelState.Remove("Book");
            // Opcional: Si por alguna razón se validan los IDs como requeridos pero están vacíos
            // ModelState.Remove("UserId"); 
            // ModelState.Remove("BookId");

            // Validación manual de duplicados
            if (await _context.UserBooks.AnyAsync(u =>
                u.UserId == userBook.UserId && u.BookId == userBook.BookId))
            {
                ModelState.AddModelError("", "Este usuario ya tiene registrado ese libro.");
                CargarSelectLists(userBook);
                return View(userBook);
            }

            // 👇 AHORA SÍ verificamos si es válido
            if (ModelState.IsValid)
            {
                try
                {
                    userBook.LastUpdated = DateTime.Now;
                    _context.Add(userBook);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Registro creado exitosamente";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    // Manejo de errores de base de datos
                    ModelState.AddModelError("", $"Error al guardar: {ex.InnerException?.Message}");
                }
            }

            // Si llegamos aquí, hubo un error, volvemos a cargar los dropdowns
            CargarSelectLists(userBook);
            return View(userBook);
        }
        // GET: UserBooks/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var userBook = await _context.UserBooks.FindAsync(id);
            if (userBook == null) return NotFound();

            CargarSelectLists(userBook);
            return View(userBook);
        }


        // POST: UserBooks/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
           [Bind("UserBookId,UserId,BookId,Status,Progress,StartDate,FinishDate,LastUpdated")]
            UserBook userBook)
        {
            if (id != userBook.UserBookId) return NotFound();

            ModelState.Remove("User");
            ModelState.Remove("Book");

            if (ModelState.IsValid)
            {
                try
                {
                    userBook.LastUpdated = DateTime.Now;
                    _context.Update(userBook);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UserBookExists(userBook.UserBookId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            CargarSelectLists(userBook);
            return View(userBook);
        }

        // GET: UserBooks/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var userBook = await _context.UserBooks
                .Include(u => u.Book)
                .Include(u => u.User)
                .FirstOrDefaultAsync(m => m.UserBookId == id);

            if (userBook == null) return NotFound();

            return View(userBook);
        }


        // POST: UserBooks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userBook = await _context.UserBooks.FindAsync(id);
            if (userBook != null)
                _context.UserBooks.Remove(userBook);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UserBookExists(int id)
        {
            return _context.UserBooks.Any(e => e.UserBookId == id);
        }
    }
}
