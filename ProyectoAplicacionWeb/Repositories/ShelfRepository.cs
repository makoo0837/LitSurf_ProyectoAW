using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;
using ProyectoAplicacionWeb.Repositories.Interfaces;

namespace ProyectoAplicacionWeb.Repositories
{
    public class ShelfRepository : IShelfRepository
    {
        private readonly LitSurfContext _context;

        public ShelfRepository(LitSurfContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ShelfDTO>> GetAllAsync()
        {
            return await _context.Shelves
                .Select(s => new ShelfDTO
                {
                    ShelfId = s.ShelfId,
                    ShelfName = s.ShelfName,
                    Username = s.User.Username,
                    CreatedAt = s.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<Shelf?> GetByIdAsync(int id)
        {
            return await _context.Shelves
                .Include(s => s.User)
                .Include(s => s.ShelfBooks)
                    .ThenInclude(sb => sb.Book)
                .FirstOrDefaultAsync(s => s.ShelfId == id);
        }

        public async Task<IEnumerable<Shelf>> GetByUserIdAsync(int userId)
        {
            return await _context.Shelves
                .Where(s => s.UserId == userId)
                .Include(s => s.ShelfBooks)
                    .ThenInclude(sb => sb.Book)
                .ToListAsync();
        }

        public async Task AddAsync(Shelf shelf)
        {
            shelf.CreatedAt = DateTime.Now;
            _context.Shelves.Add(shelf);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Shelf shelf)
        {
            _context.Shelves.Update(shelf);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var shelf = await _context.Shelves.FindAsync(id);
            if (shelf != null)
            {
                _context.Shelves.Remove(shelf);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Shelves.AnyAsync(s => s.ShelfId == id);
        }
    }
}