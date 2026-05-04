using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;

namespace ProyectoAplicacionWeb.Services.Interfaces
{
    public interface IShelfService
    {
        Task<IEnumerable<ShelfDTO>> GetAllShelvesAsync();
        Task<Shelf?> GetByIdAsync(int id);
        Task<IEnumerable<Shelf>> GetByUserIdAsync(int userId);
        Task CreateShelfAsync(Shelf shelf);
        Task UpdateShelfAsync(Shelf shelf);
        Task DeleteShelfAsync(int id);
        Task<bool> ExistsAsync(int id);

        Task<IEnumerable<ShelfBooksDTO>> GetAllShelfBooksAsync();
        Task<ShelfBook?> GetShelfBookByIdAsync(int id);
        Task<(bool success, string? error)> AddBookToShelfAsync(ShelfBook shelfBook);
        Task UpdateShelfBookAsync(ShelfBook shelfBook);
        Task RemoveBookFromShelfAsync(int id);
    }
}