using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;
using ProyectoAplicacionWeb.Services.Interfaces;

namespace ProyectoAplicacionWeb.Services
{
    public class SearchService : ISearchService
    {
        private readonly LitSurfContext _context;

        public SearchService(LitSurfContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BookIndexDto>> SearchBooksAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return new List<BookIndexDto>();

            return await _context.Books
                .Where(b =>
                    b.BookName.Contains(query) ||
                    b.Author.AuthorName.Contains(query) ||
                    b.Genre.GenreName.Contains(query))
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
                    Pages = b.Pages,
                    Description = b.Description,
                    PublishingDate = b.PublishingDate,
                    Edition = b.Edition
                })
                .ToListAsync();
        }
    }
}