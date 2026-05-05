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
    public class ShelfBooksController : Controller
    {
        private readonly LitSurfContext _context;
        private readonly IShelfService _shelfService;

        public ShelfBooksController(IShelfService shelfService, LitSurfContext context)
        {
            _shelfService = shelfService;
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
            var shelfBooks = await _shelfService.GetAllShelfBooksAsync();
            return View(shelfBooks);
        }

        // GET: ShelfBooks/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var shelfBook = await _shelfService.GetShelfBookByIdAsync(id.Value);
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
        public async Task<IActionResult> Create([Bind("ShelfBookId,ShelfId,BookId")] ShelfBook shelfBook)
        {
            ModelState.Remove("Book");
            ModelState.Remove("Shelf");

            if (ModelState.IsValid)
            {
                var (success, error) = await _shelfService.AddBookToShelfAsync(shelfBook);

                if (!success)
                {
                    ModelState.AddModelError("", error!);
                    CargarSelectLists(shelfBook);
                    return View(shelfBook);
                }

                TempData["Success"] = "Libro agregado al librero exitosamente";
                return RedirectToAction(nameof(Index));
            }

            CargarSelectLists(shelfBook);
            return View(shelfBook);
        }

        // GET: ShelfBooks/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var shelfBook = await _shelfService.GetShelfBookByIdAsync(id.Value);
            if (shelfBook == null) return NotFound();

            CargarSelectLists(shelfBook);
            return View(shelfBook);
        }

        // POST: ShelfBooks/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ShelfBookId,ShelfId,BookId,AddedDate")] ShelfBook shelfBook)
        {
            if (id != shelfBook.ShelfBookId) return NotFound();

            ModelState.Remove("Book");
            ModelState.Remove("Shelf");

            if (ModelState.IsValid)
            {
                await _shelfService.UpdateShelfBookAsync(shelfBook);
                TempData["Success"] = "Registro actualizado exitosamente";
                return RedirectToAction(nameof(Index));
            }

            CargarSelectLists(shelfBook);
            return View(shelfBook);
        }

        // GET: ShelfBooks/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var shelfBook = await _shelfService.GetShelfBookByIdAsync(id.Value);
            if (shelfBook == null) return NotFound();

            return View(shelfBook);
        }

        // POST: ShelfBooks/Delete/5

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _shelfService.RemoveBookFromShelfAsync(id);
            TempData["Success"] = "Libro eliminado del librero exitosamente";
            return RedirectToAction(nameof(Index));
        }

    }
}
