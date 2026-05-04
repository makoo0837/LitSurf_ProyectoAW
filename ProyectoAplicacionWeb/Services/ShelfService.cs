using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;
using ProyectoAplicacionWeb.Repositories.Interfaces;
using ProyectoAplicacionWeb.Services.Interfaces;

namespace ProyectoAplicacionWeb.Services
{
    public class ShelfService : IShelfService
    {
        private readonly IShelfRepository _shelfRepository;
        private readonly IShelfBookRepository _shelfBookRepository;

        public ShelfService(
            IShelfRepository shelfRepository,
            IShelfBookRepository shelfBookRepository)
        {
            _shelfRepository = shelfRepository;
            _shelfBookRepository = shelfBookRepository;
        }

        public async Task<IEnumerable<ShelfDTO>> GetAllShelvesAsync()
        {
            return await _shelfRepository.GetAllAsync();
        }

        public async Task<Shelf?> GetByIdAsync(int id)
        {
            return await _shelfRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Shelf>> GetByUserIdAsync(int userId)
        {
            return await _shelfRepository.GetByUserIdAsync(userId);
        }

        public async Task CreateShelfAsync(Shelf shelf)
        {
            await _shelfRepository.AddAsync(shelf);
        }

        public async Task UpdateShelfAsync(Shelf shelf)
        {
            await _shelfRepository.UpdateAsync(shelf);
        }

        public async Task DeleteShelfAsync(int id)
        {
            await _shelfRepository.DeleteAsync(id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _shelfRepository.ExistsAsync(id);
        }

        public async Task<IEnumerable<ShelfBooksDTO>> GetAllShelfBooksAsync()
        {
            return await _shelfBookRepository.GetAllAsync();
        }

        public async Task<ShelfBook?> GetShelfBookByIdAsync(int id)
        {
            return await _shelfBookRepository.GetByIdAsync(id);
        }

        public async Task<(bool success, string? error)> AddBookToShelfAsync(
            ShelfBook shelfBook)
        {
            var duplicado = await _shelfBookRepository
                .BookExistsInShelfAsync(shelfBook.ShelfId, shelfBook.BookId);

            if (duplicado)
                return (false, "Este libro ya está en ese librero.");

            await _shelfBookRepository.AddAsync(shelfBook);
            return (true, null);
        }

        public async Task UpdateShelfBookAsync(ShelfBook shelfBook)
        {
            await _shelfBookRepository.UpdateAsync(shelfBook);
        }

        public async Task RemoveBookFromShelfAsync(int id)
        {
            await _shelfBookRepository.DeleteAsync(id);
        }
    }
}