using System;
using System.Collections.Generic;

namespace ProyectoAplicacionWeb.Models.LitSurf;

public partial class Activity
{
    public int ActivityId { get; set; }

    public int UserId { get; set; }

    public int BookId { get; set; }

    public string ActionType { get; set; } = null!;

    public DateTime ActionDate { get; set; }

    public virtual Book Book { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
