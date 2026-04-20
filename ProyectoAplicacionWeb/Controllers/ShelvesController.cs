using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;
using ProyectoAplicacionWeb.Filters;

namespace ProyectoAplicacionWeb.Controllers
{
    [RequireAdmin]
    public class ShelvesController : Controller
    {
        private readonly LitSurfContext _context;

        public ShelvesController(LitSurfContext context)
        {
            _context = context;
        }
        private void CargarSelectLists(Shelf? shelf = null)
        {
            ViewData["UserId"] = new SelectList(
                _context.Users, "UserId", "Username", shelf?.UserId);
        }

        // GET: Shelves
        public async Task<IActionResult> Index()
        {
            var shelves = await _context.Shelves
                .Select(s => new ShelfDTO
                {
                    ShelfId = s.ShelfId,
                    ShelfName = s.ShelfName,
                    Username = s.User.Username,
                    CreatedAt = s.CreatedAt
                })
                .ToListAsync();
            return View(shelves);
        }

        // GET: Shelves/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var shelf = await _context.Shelves
                .Include(s => s.User)
                .FirstOrDefaultAsync(m => m.ShelfId == id);

            if (shelf == null) return NotFound();

            return View(shelf);
        }

        // GET: Shelves/Create
        public IActionResult Create()
        {
            CargarSelectLists();
            return View();
        }

        // POST: Shelves/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
             [Bind("ShelfId,ShelfName,UserId")]
            Shelf shelf)
        {
            ModelState.Remove("User");
            ModelState.Remove("ShelfBooks");

            if (ModelState.IsValid)
            {
                try
                {
                    shelf.CreatedAt = DateTime.Now;
                    _context.Add(shelf);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Librero creado exitosamente";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("",
                        $"Error al guardar: {ex.InnerException?.Message}");
                }
            }

            CargarSelectLists(shelf);
            return View(shelf);
        }

        // GET: Shelves/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var shelf = await _context.Shelves.FindAsync(id);
            if (shelf == null) return NotFound();

            CargarSelectLists(shelf);
            return View(shelf);
        }

        // POST: Shelves/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
              int id,
              [Bind("ShelfId,ShelfName,UserId,CreatedAt")]
            Shelf shelf)
        {
            if (id != shelf.ShelfId) return NotFound();

            ModelState.Remove("User");
            ModelState.Remove("ShelfBooks");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(shelf);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ShelfExists(shelf.ShelfId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            CargarSelectLists(shelf);
            return View(shelf);
        }

        // GET: Shelves/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var shelf = await _context.Shelves
                .Include(s => s.User)
                .FirstOrDefaultAsync(m => m.ShelfId == id);

            if (shelf == null) return NotFound();

            return View(shelf);
        }

        // POST: Shelves/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var shelf = await _context.Shelves.FindAsync(id);
            if (shelf != null)
                _context.Shelves.Remove(shelf);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ShelfExists(int id)
        {
            return _context.Shelves.Any(e => e.ShelfId == id);
        }
    }
}
