namespace ProyectoAplicacionWeb.Models.DTO
{
    public class ShelfBooksDTO
    {
        public int ShelfBookId { get; set; }
        public string BookName { get; set; } = "";
        public string ShelfName { get; set; } = "";
        public DateTime AddedDate { get; set; }
    }
}
