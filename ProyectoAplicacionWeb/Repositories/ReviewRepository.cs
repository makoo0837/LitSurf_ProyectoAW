using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;
using ProyectoAplicacionWeb.Repositories.Interfaces;

namespace ProyectoAplicacionWeb.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly LitSurfContext _context;

        public ReviewRepository(LitSurfContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ReviewDTO>> GetAllAsync()
        {
            return await _context.Reviews
                .Select(r => new ReviewDTO
                {
                    ReviewId = r.ReviewId,
                    BookName = r.Book.BookName,
                    Username = r.User.Username,
                    ReviewTitle = r.ReviewTitle,
                    Comment = r.Comment,
                    Rating = r.Rating,
                    ReviewDate = r.ReviewDate
                })
                .ToListAsync();
        }

        public async Task<Review?> GetByIdAsync(int id)
        {
            return await _context.Reviews
                .Include(r => r.Book)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.ReviewId == id);
        }

        public async Task AddAsync(Review review)
        {
            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Review review)
        {
            _context.Reviews.Update(review);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review != null)
            {
                _context.Reviews.Remove(review);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Reviews.AnyAsync(r => r.ReviewId == id);
        }
    }
}