using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;
using ProyectoAplicacionWeb.Repositories.Interfaces;

namespace ProyectoAplicacionWeb.Repositories
{
    public class ShelfBookRepository : IShelfBookRepository
    {
        private readonly LitSurfContext _context;

        public ShelfBookRepository(LitSurfContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ShelfBooksDTO>> GetAllAsync()
        {
            return await _context.ShelfBooks
                .Select(s => new ShelfBooksDTO
                {
                    ShelfBookId = s.ShelfBookId,
                    BookName = s.Book.BookName,
                    ShelfName = s.Shelf.ShelfName,
                    AddedDate = s.AddedDate
                })
                .ToListAsync();
        }

        public async Task<ShelfBook?> GetByIdAsync(int id)
        {
            return await _context.ShelfBooks
                .Include(s => s.Book)
                .Include(s => s.Shelf)
                .FirstOrDefaultAsync(s => s.ShelfBookId == id);
        }

        public async Task<bool> BookExistsInShelfAsync(int shelfId, int bookId)
        {
            return await _context.ShelfBooks
                .AnyAsync(s => s.ShelfId == shelfId && s.BookId == bookId);
        }

        public async Task AddAsync(ShelfBook shelfBook)
        {
            shelfBook.AddedDate = DateTime.Now;
            _context.ShelfBooks.Add(shelfBook);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ShelfBook shelfBook)
        {
            _context.ShelfBooks.Update(shelfBook);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var shelfBook = await _context.ShelfBooks.FindAsync(id);
            if (shelfBook != null)
            {
                _context.ShelfBooks.Remove(shelfBook);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.ShelfBooks.AnyAsync(s => s.ShelfBookId == id);
        }
    }
}