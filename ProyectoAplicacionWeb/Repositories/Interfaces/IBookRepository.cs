using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;

namespace ProyectoAplicacionWeb.Repositories.Interfaces
{
    public interface IBookRepository
    {
        Task<IEnumerable<BookIndexDto>> GetAllAsync();
        Task<Book?> GetByIdAsync(int id);
        Task<bool> IsbnExistsAsync(string isbn, int? excludeId = null);
        Task AddAsync(Book book);
        Task UpdateAsync(Book book);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}