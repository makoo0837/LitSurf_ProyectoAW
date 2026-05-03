using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;

namespace ProyectoAplicacionWeb.Repositories.Interfaces
{
    public interface IShelfBookRepository
    {
        Task<IEnumerable<ShelfBooksDTO>> GetAllAsync();
        Task<ShelfBook?> GetByIdAsync(int id);
        Task<bool> BookExistsInShelfAsync(int shelfId, int bookId);

        Task AddAsync(ShelfBook shelfBook);
        Task UpdateAsync(ShelfBook shelfBook);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}