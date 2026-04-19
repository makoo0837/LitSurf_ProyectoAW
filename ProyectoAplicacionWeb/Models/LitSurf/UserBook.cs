using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace ProyectoAplicacionWeb.Models.LitSurf;

public partial class UserBook
{
    public int UserBookId { get; set; }

    public int UserId { get; set; }

    public int BookId { get; set; }

    public string Status { get; set; } = null!;

    public int Progress { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? FinishDate { get; set; }

    public DateTime LastUpdated { get; set; }

    [BindNever] 
    public virtual Book Book { get; set; } = null!;

    [BindNever] 
    public virtual User User { get; set; } = null!;
}
