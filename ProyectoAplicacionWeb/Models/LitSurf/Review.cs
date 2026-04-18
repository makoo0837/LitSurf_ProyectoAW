using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProyectoAplicacionWeb.Models.LitSurf;

public partial class Review
{
    public int ReviewId { get; set; }

    public int UserId { get; set; }
    public int BookId { get; set; }

    [StringLength(200, ErrorMessage = "Máximo 200 caracteres")]
    [Display(Name = "Título de la reseña")]
    public string? ReviewTitle { get; set; }

    [Display(Name = "Comentario")]
    public string? Comment { get; set; }

    [Required(ErrorMessage = "La calificación es obligatoria")]
    [Range(1, 5, ErrorMessage = "La calificación debe ser entre 1 y 5")]
    [Display(Name = "Calificación")]
    public int Rating { get; set; }

    [Display(Name = "Fecha")]
    public DateTime ReviewDate { get; set; }

    public virtual Book Book { get; set; } = null!;
    public virtual User User { get; set; } = null!;
}
