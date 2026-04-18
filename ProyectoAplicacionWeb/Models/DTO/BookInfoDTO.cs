namespace ProyectoAplicacionWeb.Models.DTO
{
    public class BookInfoDTO
    {
        // uso para web service
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public string Publisher { get; set; } = "";
        public int Pages { get; set; }
        public string CoverUrl { get; set; } = "";
        public string Isbn { get; set; } = "";
    }
}
