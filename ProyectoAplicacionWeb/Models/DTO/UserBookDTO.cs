namespace ProyectoAplicacionWeb.DTOs
{
    public class UserBookDto
    {
        public int UserBookId { get; set; }
        public string BookName { get; set; } = ""; 
        public string Username { get; set; } = ""; 
        public string Status { get; set; } = "";
        public int Progress { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? FinishDate { get; set; }
        public DateTime LastUpdated { get; set; }
    }
}