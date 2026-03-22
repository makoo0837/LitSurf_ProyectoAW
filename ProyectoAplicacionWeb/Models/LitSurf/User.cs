using System;
using System.Collections.Generic;

namespace ProyectoAplicacionWeb.Models.LitSurf;

public partial class User
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Lastname { get; set; } = null!;

    public DateOnly? Birthdate { get; set; }

    public string Email { get; set; } = null!;

    public string UserType { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public string PasswordHash { get; set; } = null!;

    public virtual ICollection<Activity> Activities { get; set; } = new List<Activity>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual ICollection<Shelf> Shelves { get; set; } = new List<Shelf>();

    public virtual ICollection<UserBook> UserBooks { get; set; } = new List<UserBook>();
}
