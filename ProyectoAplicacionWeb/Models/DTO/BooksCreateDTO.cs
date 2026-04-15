using System.ComponentModel.DataAnnotations;

namespace ProyectoAplicacionWeb.Models.DTO
{
    public class BooksCreateDTO
    {
        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "El título debe tener entre 3 y 200 caracteres")]
        public string BookName { get; set; }

        [StringLength(1000)]
        public string Description { get; set; }

        [Range(1, 5000, ErrorMessage = "El número de páginas debe estar entre 1 y 5000")]
        public int Pages { get; set; }

        [Required(ErrorMessage = "Debes seleccionar un autor")]
        public int AuthorId { get; set; }

        [Required(ErrorMessage = "Debes seleccionar una editorial")]
        public int EditorialId { get; set; }

        [Required(ErrorMessage = "Debes seleccionar un género")]
        public int GenreId { get; set; }

        [Required(ErrorMessage = "Debes seleccionar un idioma")]
        public int LanguageId { get; set; }

        [RegularExpression(@"^\d{3}-?\d{1,5}-?\d{1,7}-?\d{1,7}-?\d{1}$",
            ErrorMessage = "El formato del ISBN es inválido")]
        public string Isbn { get; set; }

        [DataType(DataType.Date)]
        public DateTime? PublishingDate { get; set; }

        public string Edition { get; set; }
        public string Cover { get; set; }
    }
}
