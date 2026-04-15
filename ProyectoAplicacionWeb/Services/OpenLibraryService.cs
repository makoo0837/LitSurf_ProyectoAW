using System.Text.Json;
using ProyectoAplicacionWeb.Models.DTO;

namespace ProyectoAplicacionWeb.Services
{
    public class OpenLibraryService
    {
        private readonly HttpClient _httpClient;

        // HttpClient se inyecta automáticamente
        public OpenLibraryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<BookInfoDTO?> GetBookByIsbnAsync(string isbn)
        {
            try
            {
                var url = $"https://openlibrary.org/api/books" +
                          $"?bibkeys=ISBN:{isbn}&format=json&jscmd=data";

                var response = await _httpClient.GetStringAsync(url);
                using var doc = JsonDocument.Parse(response);
                var root = doc.RootElement;

                var key = $"ISBN:{isbn}";

                if (!root.TryGetProperty(key, out var bookData))
                    return null;

                var dto = new BookInfoDTO { Isbn = isbn };

                if (bookData.TryGetProperty("title", out var title))
                    dto.Title = title.GetString() ?? "";

                if (bookData.TryGetProperty("authors", out var authors)
                    && authors.GetArrayLength() > 0)
                    dto.Author = authors[0]
                                 .GetProperty("name")
                                 .GetString() ?? "";

                if (bookData.TryGetProperty("publishers", out var pubs)
                    && pubs.GetArrayLength() > 0)
                    dto.Publisher = pubs[0]
                                    .GetProperty("name")
                                    .GetString() ?? "";

                if (bookData.TryGetProperty("number_of_pages", out var pages))
                    dto.Pages = pages.GetInt32();

                if (bookData.TryGetProperty("cover", out var cover)
                    && cover.TryGetProperty("large", out var large))
                    dto.CoverUrl = large.GetString() ?? "";

                return dto;
            }
            catch
            {
                return null;
            }
        }
    }
}
