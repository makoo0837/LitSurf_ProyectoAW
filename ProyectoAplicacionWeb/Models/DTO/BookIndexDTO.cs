namespace ProyectoAplicacionWeb.Models.DTO
{
    public class BookIndexDto
    {
        public int BookId { get; set; }
        public string BookName { get; set; } = "";
        public string AuthorName { get; set; } = "";
        public string GenreName { get; set; } = "";
        public string EditorialName { get; set; } = "";
        public string LanguageName { get; set; } = "";
        public string? Cover { get; set; }
        public string? Isbn { get; set; }
        public int? Pages { get; set; }
        public string? Description { get; set; }
        public DateOnly? PublishingDate { get; set; }
        public string? Edition { get; set; }
    }
}
