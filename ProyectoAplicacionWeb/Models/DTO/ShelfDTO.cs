namespace ProyectoAplicacionWeb.Models.DTO
{
    public class ShelfDTO
    {
        public int ShelfId { get; set; }
        public string ShelfName { get; set; } = "";
        public string Username { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }
}