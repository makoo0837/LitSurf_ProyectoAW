using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;

namespace ProyectoAplicacionWeb.Services.Interfaces
{
    public interface IActivityService
    {
        Task<IEnumerable<ActivityDTO>> GetAllActivitiesAsync();
        Task<Activity?> GetByIdAsync(int id);
        Task<IEnumerable<ActivityDTO>> GetRecentByUserIdAsync(int userId, int cantidad = 10);
        Task RegisterActivityAsync(Activity activity);
        Task UpdateActivityAsync(Activity activity);
        Task DeleteActivityAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}