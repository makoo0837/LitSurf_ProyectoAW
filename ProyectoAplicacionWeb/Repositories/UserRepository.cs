using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;
using ProyectoAplicacionWeb.Repositories.Interfaces;

namespace ProyectoAplicacionWeb.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly LitSurfContext _context;

        public UserRepository(LitSurfContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UserDisplayDto>> GetAllAsync()
        {
            return await _context.Users
                .Select(u => new UserDisplayDto
                {
                    UserId = u.UserId,
                    Username = u.Username,
                    Name = u.Name,
                    Lastname = u.Lastname,
                    Email = u.Email,
                    UserType = u.UserType,
                    CreatedAt = u.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.UserId == id);
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
        {
            return await _context.Users
                .AnyAsync(u => u.Email == email && u.UserId != excludeId);
        }

        public async Task<bool> UsernameExistsAsync(string username, int? excludeId = null)
        {
            return await _context.Users
                .AnyAsync(u => u.Username == username && u.UserId != excludeId);
        }

        public async Task AddAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Users.AnyAsync(u => u.UserId == id);
        }
    }
}