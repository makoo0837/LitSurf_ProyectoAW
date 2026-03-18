using System;
using System.Collections.Generic;

namespace ProyectoAplicacionWeb.Models.LitSurf;

public partial class Book
{
    public int BookId { get; set; }

    public string BookName { get; set; } = null!;

    public string? Description { get; set; }

    public int? Pages { get; set; }

    public int GenreId { get; set; }

    public int AuthorId { get; set; }

    public int? EditorialId { get; set; }

    public DateOnly? PublishingDate { get; set; }

    public string? Edition { get; set; }

    public int? LanguageId { get; set; }

    public string? Cover { get; set; }

    public string? Isbn { get; set; }

    public virtual ICollection<Activity> Activities { get; set; } = new List<Activity>();

    public virtual Author Author { get; set; } = null!;

    public virtual Editorial? Editorial { get; set; }

    public virtual Genre Genre { get; set; } = null!;

    public virtual Language? Language { get; set; }

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual ICollection<ShelfBook> ShelfBooks { get; set; } = new List<ShelfBook>();

    public virtual ICollection<UserBook> UserBooks { get; set; } = new List<UserBook>();
}
