namespace ProyectoAplicacionWeb.Models.DTO
{
    public class ActivityDTO
    {
        public int ActivityId { get; set; }
        public string BookName { get; set; } = "";
        public string Username { get; set; } = "";
        public string ActionType { get; set; } = "";
        public DateTime ActionDate { get; set; }
    }
}
