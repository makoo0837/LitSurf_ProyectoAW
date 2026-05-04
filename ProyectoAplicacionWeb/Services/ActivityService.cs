using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;
using ProyectoAplicacionWeb.Repositories.Interfaces;
using ProyectoAplicacionWeb.Services.Interfaces;

namespace ProyectoAplicacionWeb.Services
{
    public class ActivityService : IActivityService
    {
        private readonly IActivityRepository _activityRepository;

        public ActivityService(IActivityRepository activityRepository)
        {
            _activityRepository = activityRepository;
        }

        public async Task<IEnumerable<ActivityDTO>> GetAllActivitiesAsync()
        {
            return await _activityRepository.GetAllAsync();
        }

        public async Task<Activity?> GetByIdAsync(int id)
        {
            return await _activityRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<ActivityDTO>> GetRecentByUserIdAsync(
            int userId, int cantidad = 10)
        {
            return await _activityRepository.GetRecentByUserIdAsync(userId, cantidad);
        }

        public async Task RegisterActivityAsync(Activity activity)
        {
            await _activityRepository.AddAsync(activity);
        }

        public async Task UpdateActivityAsync(Activity activity)
        {
            await _activityRepository.UpdateAsync(activity);
        }

        public async Task DeleteActivityAsync(int id)
        {
            await _activityRepository.DeleteAsync(id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _activityRepository.ExistsAsync(id);
        }
    }
}