namespace ProyectoAplicacionWeb.Models.DTO
{
    public class BooksDTO
    {
        public int BookId { get; set; }
        public string BookName { get; set; }
        public string Description { get; set; }
        public int Pages { get; set; }
        public DateTime? PublishingDate { get; set; }
        public string Edition { get; set; }
        public string Cover { get; set; }
        public string Isbn { get; set; }
        public string AuthorName { get; set; }
        public string EditorialName { get; set; }
        public string GenreName { get; set; }
        public string LanguageName { get; set; }

        public string CoverImageUrl => string.IsNullOrEmpty(Cover)
            ? "/images/defaults/book-placeholder.png"
            : $"/images/covers/{Cover}";
    }
}
