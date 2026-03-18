using System;
using System.Collections.Generic;

namespace ProyectoAplicacionWeb.Models.LitSurf;

public partial class Genre
{
    public int GenreId { get; set; }

    public string GenreName { get; set; } = null!;

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}
