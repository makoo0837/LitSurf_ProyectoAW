using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Filters;
using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;
using ProyectoAplicacionWeb.Services.Interfaces;

namespace ProyectoAplicacionWeb.Controllers
{
    [RequireAdmin]
    public class ShelvesController : Controller
    {
        private readonly LitSurfContext _context;
        private readonly IShelfService _shelfService;

        public ShelvesController(IShelfService shelfService, LitSurfContext context)
        {
            _shelfService = shelfService;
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
            var shelves = await _shelfService.GetAllShelvesAsync();
            return View(shelves);
        }

        // GET: Shelves/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var shelf = await _shelfService.GetByIdAsync(id.Value);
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
        public async Task<IActionResult> Create([Bind("ShelfId,ShelfName,UserId")] Shelf shelf)
        {
            ModelState.Remove("User");
            ModelState.Remove("ShelfBooks");

            if (ModelState.IsValid)
            {
                await _shelfService.CreateShelfAsync(shelf);
                TempData["Success"] = "Librero creado exitosamente";
                return RedirectToAction(nameof(Index));
            }

            CargarSelectLists(shelf);
            return View(shelf);
        }

        // GET: Shelves/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var shelf = await _shelfService.GetByIdAsync(id.Value);
            if (shelf == null) return NotFound();

            CargarSelectLists(shelf);
            return View(shelf);
        }

        // POST: Shelves/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ShelfId,ShelfName,UserId,CreatedAt")] Shelf shelf)
        {
            if (id != shelf.ShelfId) return NotFound();

            ModelState.Remove("User");
            ModelState.Remove("ShelfBooks");

            if (ModelState.IsValid)
            {
                await _shelfService.UpdateShelfAsync(shelf);
                TempData["Success"] = "Librero actualizado exitosamente";
                return RedirectToAction(nameof(Index));
            }

            CargarSelectLists(shelf);
            return View(shelf);
        }


        // GET: Shelves/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var shelf = await _shelfService.GetByIdAsync(id.Value);
            if (shelf == null) return NotFound();

            return View(shelf);
        }

        // POST: Shelves/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _shelfService.DeleteShelfAsync(id);
            TempData["Success"] = "Librero eliminado exitosamente";
            return RedirectToAction(nameof(Index));
        }

    }
}
