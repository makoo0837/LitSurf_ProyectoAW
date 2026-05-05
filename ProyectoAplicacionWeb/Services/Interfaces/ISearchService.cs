using ProyectoAplicacionWeb.Models.DTO;

namespace ProyectoAplicacionWeb.Services.Interfaces
{
    public interface ISearchService
    {
        Task<IEnumerable<BookIndexDto>> SearchBooksAsync(string query);
    }
}