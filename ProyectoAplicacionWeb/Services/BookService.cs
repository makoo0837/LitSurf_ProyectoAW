using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;
using ProyectoAplicacionWeb.Repositories.Interfaces;
using ProyectoAplicacionWeb.Services.Interfaces;

namespace ProyectoAplicacionWeb.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<IEnumerable<BookIndexDto>> GetAllBooksAsync()
        {
            return await _bookRepository.GetAllAsync();
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _bookRepository.GetByIdAsync(id);
        }

        public async Task<(bool success, string? error)> CreateBookAsync(BooksCreateDTO dto)
        {
            if (!string.IsNullOrWhiteSpace(dto.Isbn))
            {
                var isbnDuplicado = await _bookRepository.IsbnExistsAsync(dto.Isbn);
                if (isbnDuplicado)
                    return (false, "Ya existe un libro con este ISBN en el catálogo.");
            }

            var book = new Book
            {
                BookName = dto.BookName,
                Description = dto.Description,
                Pages = dto.Pages,
                AuthorId = dto.AuthorId,
                GenreId = dto.GenreId,
                EditorialId = dto.EditorialId > 0 ? dto.EditorialId : null,
                LanguageId = dto.LanguageId > 0 ? dto.LanguageId : null,
                PublishingDate = dto.PublishingDate,
                Edition = dto.Edition,
                Isbn = dto.Isbn,
                Cover = dto.Cover
            };

            await _bookRepository.AddAsync(book);
            return (true, null);
        }

        public async Task<(bool success, string? error)> UpdateBookAsync(
            int id, BooksCreateDTO dto)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null)
                return (false, "El libro no existe.");

            if (!string.IsNullOrWhiteSpace(dto.Isbn))
            {
                var isbnDuplicado = await _bookRepository.IsbnExistsAsync(dto.Isbn, id);
                if (isbnDuplicado)
                    return (false, "Ya existe otro libro con este ISBN.");
            }

            book.BookName = dto.BookName;
            book.Description = dto.Description;
            book.Pages = dto.Pages;
            book.AuthorId = dto.AuthorId;
            book.GenreId = dto.GenreId;
            book.EditorialId = dto.EditorialId > 0 ? dto.EditorialId : null;
            book.LanguageId = dto.LanguageId > 0 ? dto.LanguageId : null;
            book.PublishingDate = dto.PublishingDate;
            book.Edition = dto.Edition;
            book.Isbn = dto.Isbn;
            book.Cover = dto.Cover;

            await _bookRepository.UpdateAsync(book);
            return (true, null);
        }

        public async Task DeleteBookAsync(int id)
        {
            await _bookRepository.DeleteAsync(id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _bookRepository.ExistsAsync(id);
        }
    }
}