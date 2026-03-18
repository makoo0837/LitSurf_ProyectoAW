using System;
using System.Collections.Generic;

namespace ProyectoAplicacionWeb.Models.LitSurf;

public partial class Editorial
{
    public int EditorialId { get; set; }

    public string EditorialName { get; set; } = null!;

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}
