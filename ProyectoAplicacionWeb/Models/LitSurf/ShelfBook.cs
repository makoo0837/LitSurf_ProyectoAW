using System;
using System.Collections.Generic;

namespace ProyectoAplicacionWeb.Models.LitSurf;

public partial class ShelfBook
{
    public int ShelfBookId { get; set; }

    public int ShelfId { get; set; }

    public int BookId { get; set; }

    public DateTime AddedDate { get; set; }

    public virtual Book Book { get; set; } = null!;

    public virtual Shelf Shelf { get; set; } = null!;
}
