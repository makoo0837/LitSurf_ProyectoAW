using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;
using ProyectoAplicacionWeb.Repositories.Interfaces;

namespace ProyectoAplicacionWeb.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly LitSurfContext _context;

        public BookRepository(LitSurfContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BookIndexDto>> GetAllAsync()
        {
            return await _context.Books
                .Select(b => new BookIndexDto
                {
                    BookId = b.BookId,
                    BookName = b.BookName,
                    AuthorName = b.Author.AuthorName,
                    GenreName = b.Genre.GenreName,
                    EditorialName = b.Editorial != null
                                    ? b.Editorial.EditorialName
                                    : "Sin editorial",
                    LanguageName = b.Language != null
                                    ? b.Language.LangName
                                    : "Sin idioma",
                    Cover = b.Cover,
                    Isbn = b.Isbn,
                    Pages = b.Pages
                })
                .ToListAsync();
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Editorial)
                .Include(b => b.Genre)
                .Include(b => b.Language)
                .FirstOrDefaultAsync(b => b.BookId == id);
        }

        public async Task<bool> IsbnExistsAsync(string isbn, int? excludeId = null)
        {
            return await _context.Books
                .AnyAsync(b => b.Isbn == isbn && b.BookId != excludeId);
        }

        public async Task AddAsync(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Book book)
        {
            _context.Books.Update(book);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Books.AnyAsync(b => b.BookId == id);
        }
    }
}