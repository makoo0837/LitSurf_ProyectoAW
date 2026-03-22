using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Models.LitSurf;

namespace ProyectoAplicacionWeb.Controllers
{
    public class ShelfBooksController : Controller
    {
        private readonly LitSurfContext _context;

        public ShelfBooksController(LitSurfContext context)
        {
            _context = context;
        }

        // GET: ShelfBooks
        public async Task<IActionResult> Index()
        {
            var litSurfContext = _context.ShelfBooks.Include(s => s.Book).Include(s => s.Shelf);
            return View(await litSurfContext.ToListAsync());
        }

        // GET: ShelfBooks/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var shelfBook = await _context.ShelfBooks
                .Include(s => s.Book)
                .Include(s => s.Shelf)
                .FirstOrDefaultAsync(m => m.ShelfBookId == id);
            if (shelfBook == null)
            {
                return NotFound();
            }

            return View(shelfBook);
        }

        // GET: ShelfBooks/Create
        public IActionResult Create()
        {
            ViewData["BookId"] = new SelectList(_context.Books, "BookId", "BookId");
            ViewData["ShelfId"] = new SelectList(_context.Shelves, "ShelfId", "ShelfId");
            return View();
        }

        // POST: ShelfBooks/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ShelfBookId,ShelfId,BookId,AddedDate")] ShelfBook shelfBook)
        {
            if (ModelState.IsValid)
            {
                _context.Add(shelfBook);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BookId"] = new SelectList(_context.Books, "BookId", "BookId", shelfBook.BookId);
            ViewData["ShelfId"] = new SelectList(_context.Shelves, "ShelfId", "ShelfId", shelfBook.ShelfId);
            return View(shelfBook);
        }

        // GET: ShelfBooks/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var shelfBook = await _context.ShelfBooks.FindAsync(id);
            if (shelfBook == null)
            {
                return NotFound();
            }
            ViewData["BookId"] = new SelectList(_context.Books, "BookId", "BookId", shelfBook.BookId);
            ViewData["ShelfId"] = new SelectList(_context.Shelves, "ShelfId", "ShelfId", shelfBook.ShelfId);
            return View(shelfBook);
        }

        // POST: ShelfBooks/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ShelfBookId,ShelfId,BookId,AddedDate")] ShelfBook shelfBook)
        {
            if (id != shelfBook.ShelfBookId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(shelfBook);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ShelfBookExists(shelfBook.ShelfBookId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["BookId"] = new SelectList(_context.Books, "BookId", "BookId", shelfBook.BookId);
            ViewData["ShelfId"] = new SelectList(_context.Shelves, "ShelfId", "ShelfId", shelfBook.ShelfId);
            return View(shelfBook);
        }

        // GET: ShelfBooks/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var shelfBook = await _context.ShelfBooks
                .Include(s => s.Book)
                .Include(s => s.Shelf)
                .FirstOrDefaultAsync(m => m.ShelfBookId == id);
            if (shelfBook == null)
            {
                return NotFound();
            }

            return View(shelfBook);
        }

        // POST: ShelfBooks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var shelfBook = await _context.ShelfBooks.FindAsync(id);
            if (shelfBook != null)
            {
                _context.ShelfBooks.Remove(shelfBook);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ShelfBookExists(int id)
        {
            return _context.ShelfBooks.Any(e => e.ShelfBookId == id);
        }
    }
}
