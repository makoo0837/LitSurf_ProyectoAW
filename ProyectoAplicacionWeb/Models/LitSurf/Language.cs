using System;
using System.Collections.Generic;

namespace ProyectoAplicacionWeb.Models.LitSurf;

public partial class Language
{
    public int LanguageId { get; set; }

    public string LangName { get; set; } = null!;

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}
