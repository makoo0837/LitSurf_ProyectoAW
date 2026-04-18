namespace ProyectoAplicacionWeb.Models.DTO
{
    public class UserDisplayDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = "";
        public string Name { get; set; } = "";
        public string Lastname { get; set; } = "";
        public string Email { get; set; } = "";
        public string UserType { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }
}
