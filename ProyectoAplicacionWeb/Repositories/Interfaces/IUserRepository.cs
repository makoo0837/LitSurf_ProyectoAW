using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;

namespace ProyectoAplicacionWeb.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<IEnumerable<UserDisplayDto>> GetAllAsync();
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByUsernameAsync(string username);
        Task<bool> EmailExistsAsync(string email, int? excludeId = null);
        Task<bool> UsernameExistsAsync(string username, int? excludeId = null);

        Task AddAsync(User user);
        Task UpdateAsync(User user);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}