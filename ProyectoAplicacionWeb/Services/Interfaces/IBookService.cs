using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;

namespace ProyectoAplicacionWeb.Services.Interfaces
{
    public interface IBookService
    {
        Task<IEnumerable<BookIndexDto>> GetAllBooksAsync();
        Task<Book?> GetByIdAsync(int id);
        Task<(bool success, string? error)> CreateBookAsync(BooksCreateDTO dto);
        Task<(bool success, string? error)> UpdateBookAsync(int id, BooksCreateDTO dto);
        Task DeleteBookAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}