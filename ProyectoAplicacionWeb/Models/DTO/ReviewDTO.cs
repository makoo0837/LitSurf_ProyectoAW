namespace ProyectoAplicacionWeb.Models.DTO
{
    public class ReviewDTO
    {
        public int ReviewId { get; set; }
        public string BookName { get; set; } = "";
        public string Username { get; set; } = "";
        public string? ReviewTitle { get; set; }
        public string? Comment { get; set; }
        public int Rating { get; set; }
        public DateTime ReviewDate { get; set; }
    }
}
