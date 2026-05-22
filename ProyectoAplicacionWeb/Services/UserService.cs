using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;
using ProyectoAplicacionWeb.Repositories.Interfaces;
using ProyectoAplicacionWeb.Services.Interfaces;

namespace ProyectoAplicacionWeb.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<UserDisplayDto>> GetAllUsersAsync()
        {
            return await _userRepository.GetAllAsync();
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _userRepository.GetByIdAsync(id);
        }

        public async Task<User?> LoginAsync(string username, string password)
        {
            var user = await _userRepository.GetByUsernameAsync(username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                return null;

            return user;
        }

        public async Task<(bool success, string? error)> CreateUserAsync(UserCreateDto dto)
        {
            if (await _userRepository.EmailExistsAsync(dto.Email))
                return (false, "Este correo electrónico ya está registrado.");

            if (await _userRepository.UsernameExistsAsync(dto.Username))
                return (false, "Este nombre de usuario ya está en uso.");

            var user = new User
            {
                Username = dto.Username,
                Name = dto.Name,
                Lastname = dto.Lastname,
                Birthdate = dto.Birthdate,
                Email = dto.Email,
                UserType = dto.UserType,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                CreatedAt = DateTime.Now
            };

            await _userRepository.AddAsync(user);
            return (true, null);
        }

        public async Task<(bool success, string? error)> UpdateUserAsync(
            int id, UserEditDTO dto)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return (false, "El usuario no existe.");

            if (await _userRepository.EmailExistsAsync(dto.Email, id))
                return (false, "Este correo electrónico ya está registrado.");

            if (await _userRepository.UsernameExistsAsync(dto.Username, id))
                return (false, "Este nombre de usuario ya está en uso.");

            user.Username = dto.Username;
            user.Name = dto.Name;
            user.Lastname = dto.Lastname;
            user.Birthdate = dto.Birthdate;
            user.Email = dto.Email;
            user.UserType = dto.UserType;

            if (!string.IsNullOrEmpty(dto.NewPassword))
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

            await _userRepository.UpdateAsync(user);
            return (true, null);
        }
        public async Task<bool> EmailExistsAsync(string email)
            => await _userRepository.EmailExistsAsync(email);

        public async Task<bool> UsernameExistsAsync(string username)
            => await _userRepository.UsernameExistsAsync(username);
        public async Task DeleteUserAsync(int id)
        {
            await _userRepository.DeleteAsync(id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _userRepository.ExistsAsync(id);
        }
    }
}