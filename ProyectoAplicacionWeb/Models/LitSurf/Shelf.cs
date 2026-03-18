using System;
using System.Collections.Generic;

namespace ProyectoAplicacionWeb.Models.LitSurf;

public partial class Shelf
{
    public int ShelfId { get; set; }

    public string ShelfName { get; set; } = null!;

    public int UserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<ShelfBook> ShelfBooks { get; set; } = new List<ShelfBook>();

    public virtual User User { get; set; } = null!;
}
