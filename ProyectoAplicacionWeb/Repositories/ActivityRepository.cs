using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;
using ProyectoAplicacionWeb.Repositories.Interfaces;

namespace ProyectoAplicacionWeb.Repositories
{
    public class ActivityRepository : IActivityRepository
    {
        private readonly LitSurfContext _context;

        public ActivityRepository(LitSurfContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ActivityDTO>> GetAllAsync()
        {
            return await _context.Activities
                .Select(a => new ActivityDTO
                {
                    ActivityId = a.ActivityId,
                    BookName = a.Book.BookName,
                    Username = a.User.Username,
                    ActionType = a.ActionType,
                    ActionDate = a.ActionDate
                })
                .ToListAsync();
        }

        public async Task<Activity?> GetByIdAsync(int id)
        {
            return await _context.Activities
                .Include(a => a.Book)
                .Include(a => a.User)
                .FirstOrDefaultAsync(a => a.ActivityId == id);
        }

        public async Task<IEnumerable<ActivityDTO>> GetRecentByUserIdAsync(int userId, int cantidad = 10)
        {

            return await _context.Activities
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.ActionDate)
                .Take(cantidad)
                .Select(a => new ActivityDTO
                {
                    ActivityId = a.ActivityId,
                    BookName = a.Book.BookName,
                    Username = a.User.Username,
                    ActionType = a.ActionType,
                    ActionDate = a.ActionDate
                })
                .ToListAsync();
        }

        public async Task AddAsync(Activity activity)
        {
            activity.ActionDate = DateTime.Now;
            _context.Activities.Add(activity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Activity activity)
        {
            _context.Activities.Update(activity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var activity = await _context.Activities.FindAsync(id);
            if (activity != null)
            {
                _context.Activities.Remove(activity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Activities.AnyAsync(a => a.ActivityId == id);
        }
    }
}