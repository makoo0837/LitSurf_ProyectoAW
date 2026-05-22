using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;

namespace ProyectoAplicacionWeb.Services.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserDisplayDto>> GetAllUsersAsync();
        Task<User?> GetByIdAsync(int id);
        Task<User?> LoginAsync(string username, string password);

        Task<(bool success, string? error)> CreateUserAsync(UserCreateDto dto);
        Task<(bool success, string? error)> UpdateUserAsync(int id, UserEditDTO dto);
        Task DeleteUserAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> EmailExistsAsync(string email);
        Task<bool> UsernameExistsAsync(string username);
    }
}