using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;

namespace ProyectoAplicacionWeb.Repositories.Interfaces
{
    public interface IShelfRepository
    {
        Task<IEnumerable<ShelfDTO>> GetAllAsync();
        Task<Shelf?> GetByIdAsync(int id);

        Task<IEnumerable<Shelf>> GetByUserIdAsync(int userId);

        Task AddAsync(Shelf shelf);
        Task UpdateAsync(Shelf shelf);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}