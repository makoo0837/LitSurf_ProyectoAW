using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;

namespace ProyectoAplicacionWeb.Repositories.Interfaces
{
    public interface IActivityRepository
    {
        Task<IEnumerable<ActivityDTO>> GetAllAsync();
        Task<Activity?> GetByIdAsync(int id);
        Task<IEnumerable<ActivityDTO>> GetRecentByUserIdAsync(int userId, int cantidad = 10);

        Task AddAsync(Activity activity);
        Task UpdateAsync(Activity activity);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}