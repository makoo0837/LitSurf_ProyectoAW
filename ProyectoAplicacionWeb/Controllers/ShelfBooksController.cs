using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;
using ProyectoAplicacionWeb.Filters;

namespace ProyectoAplicacionWeb.Controllers
{
    [RequireAdmin]
    public class ShelfBooksController : Controller
    {
        private readonly LitSurfContext _context;

        public ShelfBooksController(LitSurfContext context)
        {
            _context = context;
        }
        private void CargarSelectLists(ShelfBook? shelfBook = null)
        {
            ViewData["BookId"] = new SelectList(
                _context.Books, "BookId", "BookName", shelfBook?.BookId);
            ViewData["ShelfId"] = new SelectList(
                _context.Shelves, "ShelfId", "ShelfName", shelfBook?.ShelfId);
        }

        // GET: ShelfBooks
        public async Task<IActionResult> Index()
        {
            var shelfBooks = await _context.ShelfBooks
                .Select(s => new ShelfBooksDTO
                {
                    ShelfBookId = s.ShelfBookId,
                    BookName = s.Book.BookName,
                    ShelfName = s.Shelf.ShelfName,
                    AddedDate = s.AddedDate
                })
                .ToListAsync();
            return View(shelfBooks);
        }

        // GET: ShelfBooks/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var shelfBook = await _context.ShelfBooks
                .Include(s => s.Book)
                .Include(s => s.Shelf)
                .FirstOrDefaultAsync(m => m.ShelfBookId == id);

            if (shelfBook == null) return NotFound();

            return View(shelfBook);
        }

        // GET: ShelfBooks/Create
        public IActionResult Create()
        {
            CargarSelectLists();
            return View();
        }

        // POST: ShelfBooks/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("ShelfBookId,ShelfId,BookId")]
            ShelfBook shelfBook)
        {
            ModelState.Remove("Book");
            ModelState.Remove("Shelf");

            // Verificar duplicado
            if (await _context.ShelfBooks.AnyAsync(s =>
                s.ShelfId == shelfBook.ShelfId &&
                s.BookId == shelfBook.BookId))
            {
                ModelState.AddModelError("",
                    "Este libro ya está en ese librero.");
                CargarSelectLists(shelfBook);
                return View(shelfBook);
            }

            if (ModelState.IsValid)
            {
                try
                {
                    shelfBook.AddedDate = DateTime.Now;
                    _context.Add(shelfBook);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Libro agregado al librero exitosamente";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("",
                        $"Error al guardar: {ex.InnerException?.Message}");
                }
            }

            CargarSelectLists(shelfBook);
            return View(shelfBook);
        }

        // GET: ShelfBooks/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var shelfBook = await _context.ShelfBooks.FindAsync(id);
            if (shelfBook == null) return NotFound();

            CargarSelectLists(shelfBook);
            return View(shelfBook);
        }

        // POST: ShelfBooks/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
             int id,
             [Bind("ShelfBookId,ShelfId,BookId,AddedDate")]
            ShelfBook shelfBook)
        {
            if (id != shelfBook.ShelfBookId) return NotFound();

            ModelState.Remove("Book");
            ModelState.Remove("Shelf");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(shelfBook);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ShelfBookExists(shelfBook.ShelfBookId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            CargarSelectLists(shelfBook);
            return View(shelfBook);
        }

        // GET: ShelfBooks/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var shelfBook = await _context.ShelfBooks
                .Include(s => s.Book)
                .Include(s => s.Shelf)
                .FirstOrDefaultAsync(m => m.ShelfBookId == id);

            if (shelfBook == null) return NotFound();

            return View(shelfBook);
        }

        // POST: ShelfBooks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var shelfBook = await _context.ShelfBooks.FindAsync(id);
            if (shelfBook != null)
                _context.ShelfBooks.Remove(shelfBook);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ShelfBookExists(int id)
        {
            return _context.ShelfBooks.Any(e => e.ShelfBookId == id);
        }
    }
}
