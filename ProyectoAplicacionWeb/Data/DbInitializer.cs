using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Models.LitSurf;

namespace ProyectoAplicacionWeb.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(LitSurfContext context)
        {
            // Asegura que la DB existe
            await context.Database.EnsureCreatedAsync();

            // --- GÉNEROS ---
            if (!await context.Genres.AnyAsync())
            {
                context.Genres.AddRange(
                    new Genre { GenreName = "Fantasía" },
                    new Genre { GenreName = "Ciencia Ficción" },
                    new Genre { GenreName = "Literatura" },
                    new Genre { GenreName = "Misterio" },
                    new Genre { GenreName = "Historia" },
                    new Genre { GenreName = "No Ficción" },
                    new Genre { GenreName = "Romance" }
                );
                await context.SaveChangesAsync();
            }

            // --- IDIOMAS ---
            if (!await context.Languages.AnyAsync())
            {
                context.Languages.AddRange(
                    new Language { LangName = "Español" },
                    new Language { LangName = "Inglés" },
                    new Language { LangName = "Francés" },
                    new Language { LangName = "Portugués" }
                );
                await context.SaveChangesAsync();
            }

            // --- EDITORIALES ---
            if (!await context.Editorials.AnyAsync())
            {
                context.Editorials.AddRange(
                    new Editorial { EditorialName = "Penguin Random House" },
                    new Editorial { EditorialName = "HarperCollins" },
                    new Editorial { EditorialName = "Planeta" },
                    new Editorial { EditorialName = "Anagrama" },
                    new Editorial { EditorialName = "Tor Books" }
                );
                await context.SaveChangesAsync();
            }

            // --- AUTORES ---
            if (!await context.Authors.AnyAsync())
            {
                context.Authors.AddRange(
                    new Author { AuthorName = "Kazuo Ishiguro", Bio = "Premio Nobel de Literatura 2017." },
                    new Author { AuthorName = "Ursula K. Le Guin", Bio = "Maestra de la ciencia ficción y la fantasía." },
                    new Author { AuthorName = "Brandon Sanderson", Bio = "Autor de épica fantasía." },
                    new Author { AuthorName = "Susanna Clarke", Bio = "Autora de Jonathan Strange & Mr Norrell." },
                    new Author { AuthorName = "Becky Chambers", Bio = "Autora de la serie Monk & Robot." },
                    new Author { AuthorName = "Min Jin Lee", Bio = "Autora de Pachinko." },
                    new Author { AuthorName = "Percival Everett", Bio = "Autor de James, ganador del Pulitzer." }
                );
                await context.SaveChangesAsync();
            }

            // --- LIBROS ---
            if (!await context.Books.AnyAsync())
            {
                var fantasy = (await context.Genres.FirstAsync(g => g.GenreName == "Fantasía")).GenreId;
                var scifi = (await context.Genres.FirstAsync(g => g.GenreName == "Ciencia Ficción")).GenreId;
                var literary = (await context.Genres.FirstAsync(g => g.GenreName == "Literatura")).GenreId;
                var mystery = (await context.Genres.FirstAsync(g => g.GenreName == "Misterio")).GenreId;

                var ishiguro = (await context.Authors.FirstAsync(a => a.AuthorName == "Kazuo Ishiguro")).AuthorId;
                var leguin = (await context.Authors.FirstAsync(a => a.AuthorName == "Ursula K. Le Guin")).AuthorId;
                var sanderson = (await context.Authors.FirstAsync(a => a.AuthorName == "Brandon Sanderson")).AuthorId;
                var clarke = (await context.Authors.FirstAsync(a => a.AuthorName == "Susanna Clarke")).AuthorId;
                var chambers = (await context.Authors.FirstAsync(a => a.AuthorName == "Becky Chambers")).AuthorId;
                var minjin = (await context.Authors.FirstAsync(a => a.AuthorName == "Min Jin Lee")).AuthorId;
                var everett = (await context.Authors.FirstAsync(a => a.AuthorName == "Percival Everett")).AuthorId;

                var torBooks = (await context.Editorials.FirstAsync(e => e.EditorialName == "Tor Books")).EditorialId;
                var penguin = (await context.Editorials.FirstAsync(e => e.EditorialName == "Penguin Random House")).EditorialId;

                var english = (await context.Languages.FirstAsync(l => l.LangName == "Inglés")).LanguageId;

                context.Books.AddRange(
                    new Book
                    {
                        BookName = "Klara and the Sun",
                        Description = "Una IA observa el mundo desde una tienda de juguetes.",
                        Pages = 307,
                        AuthorId = ishiguro,
                        GenreId = scifi,
                        EditorialId = penguin,
                        LanguageId = english,
                        Isbn = "978-0-593-31817-1",
                        Cover = "https://covers.openlibrary.org/b/isbn/9780593318171-L.jpg"
                    },
                    new Book
                    {
                        BookName = "The Dispossessed",
                        Description = "Una utopía anarquista en mundos gemelos.",
                        Pages = 387,
                        AuthorId = leguin,
                        GenreId = scifi,
                        EditorialId = torBooks,
                        LanguageId = english,
                        Isbn = "978-0-06-051248-7",
                        Cover = "https://covers.openlibrary.org/b/isbn/9780060512484-L.jpg"
                    },
                    new Book
                    {
                        BookName = "The Way of Kings",
                        Description = "Primer libro de El Archivo de las Tormentas.",
                        Pages = 1007,
                        AuthorId = sanderson,
                        GenreId = fantasy,
                        EditorialId = torBooks,
                        LanguageId = english,
                        Isbn = "978-0-7653-2637-9",
                        Cover = "https://covers.openlibrary.org/b/isbn/9780765326379-L.jpg"
                    },
                    new Book
                    {
                        BookName = "Piranesi",
                        Description = "Un hombre vive en una casa con pasillos infinitos y mareas.",
                        Pages = 272,
                        AuthorId = clarke,
                        GenreId = mystery,
                        EditorialId = penguin,
                        LanguageId = english,
                        Isbn = "978-1-63557-563-3",
                        Cover = "https://covers.openlibrary.org/b/isbn/9781635575637-L.jpg"
                    },
                    new Book
                    {
                        BookName = "A Psalm for the Wild-Built",
                        Description = "Un monje y un robot reflexionan sobre el propósito.",
                        Pages = 160,
                        AuthorId = chambers,
                        GenreId = scifi,
                        EditorialId = torBooks,
                        LanguageId = english,
                        Isbn = "978-1-250-79891-4",
                        Cover = "https://covers.openlibrary.org/b/isbn/9781250798916-L.jpg"
                    },
                    new Book
                    {
                        BookName = "Pachinko",
                        Description = "Saga familiar de coreanos en Japón a lo largo del siglo XX.",
                        Pages = 485,
                        AuthorId = minjin,
                        GenreId = literary,
                        EditorialId = penguin,
                        LanguageId = english,
                        Isbn = "978-1-455-56380-0",
                        Cover = "https://covers.openlibrary.org/b/isbn/9781455563807-L.jpg"
                    },
                    new Book
                    {
                        BookName = "James",
                        Description = "Reimaginación de Huckleberry Finn desde la perspectiva de Jim.",
                        Pages = 303,
                        AuthorId = everett,
                        GenreId = literary,
                        EditorialId = penguin,
                        LanguageId = english,
                        Isbn = "978-0-385-55040-4",
                        Cover = "https://covers.openlibrary.org/b/isbn/9780385550406-L.jpg"
                    }
                );
                await context.SaveChangesAsync();
            }

            // --- USUARIOS (admin + usuario demo) ---
            if (!await context.Users.AnyAsync())
            {
                context.Users.AddRange(
                    new User
                    {
                        Username = "admin",
                        Name = "Administrador",
                        Lastname = "LitSurf",
                        Email = "admin@litsurf.com",
                        UserType = "Admin",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin1234!"),
                        CreatedAt = DateTime.Now
                    },
                    new User
                    {
                        Username = "sofia_m",
                        Name = "Sofía",
                        Lastname = "Martínez",
                        Email = "sofia@litsurf.com",
                        UserType = "User",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("User1234!"),
                        CreatedAt = DateTime.Now
                    },
                    new User
                    {
                        Username = "diego_r",
                        Name = "Diego",
                        Lastname = "Ramírez",
                        Email = "diego@litsurf.com",
                        UserType = "User",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("User1234!"),
                        CreatedAt = DateTime.Now
                    }
                );
                await context.SaveChangesAsync();
            }

            // --- LIBREROS ---
            if (!await context.Shelves.AnyAsync())
            {
                var sofia = (await context.Users.FirstAsync(u => u.Username == "sofia_m")).UserId;
                var diego = (await context.Users.FirstAsync(u => u.Username == "diego_r")).UserId;

                context.Shelves.AddRange(
                    new Shelf { ShelfName = "Leyendo ahora", UserId = sofia, CreatedAt = DateTime.Now },
                    new Shelf { ShelfName = "Leídos", UserId = sofia, CreatedAt = DateTime.Now },
                    new Shelf { ShelfName = "Por leer", UserId = sofia, CreatedAt = DateTime.Now },
                    new Shelf { ShelfName = "Favoritos", UserId = sofia, CreatedAt = DateTime.Now },
                    new Shelf { ShelfName = "Mi lista", UserId = diego, CreatedAt = DateTime.Now }
                );
                await context.SaveChangesAsync();
            }

            // --- LIBROS EN LIBREROS ---
            if (!await context.ShelfBooks.AnyAsync())
            {
                var klara = (await context.Books.FirstAsync(b => b.BookName == "Klara and the Sun")).BookId;
                var piranesi = (await context.Books.FirstAsync(b => b.BookName == "Piranesi")).BookId;
                var pachinko = (await context.Books.FirstAsync(b => b.BookName == "Pachinko")).BookId;
                var wayKings = (await context.Books.FirstAsync(b => b.BookName == "The Way of Kings")).BookId;

                var shelfLeyendo = (await context.Shelves.FirstAsync(s => s.ShelfName == "Leyendo ahora")).ShelfId;
                var shelfLeidos = (await context.Shelves.FirstAsync(s => s.ShelfName == "Leídos")).ShelfId;
                var shelfFav = (await context.Shelves.FirstAsync(s => s.ShelfName == "Favoritos")).ShelfId;

                context.ShelfBooks.AddRange(
                    new ShelfBook { ShelfId = shelfLeyendo, BookId = klara, AddedDate = DateTime.Now },
                    new ShelfBook { ShelfId = shelfLeidos, BookId = piranesi, AddedDate = DateTime.Now },
                    new ShelfBook { ShelfId = shelfLeidos, BookId = pachinko, AddedDate = DateTime.Now },
                    new ShelfBook { ShelfId = shelfFav, BookId = wayKings, AddedDate = DateTime.Now }
                );
                await context.SaveChangesAsync();
            }

            // --- RESEÑAS ---
            if (!await context.Reviews.AnyAsync())
            {
                var sofia = (await context.Users.FirstAsync(u => u.Username == "sofia_m")).UserId;
                var piranesi = (await context.Books.FirstAsync(b => b.BookName == "Piranesi")).BookId;
                var klara = (await context.Books.FirstAsync(b => b.BookName == "Klara and the Sun")).BookId;

                context.Reviews.AddRange(
                    new Review
                    {
                        UserId = sofia,
                        BookId = piranesi,
                        ReviewTitle = "Una novela que te envuelve completamente",
                        Comment = "La narrativa es única y el mundo que construye Clarke es fascinante. Imposible dejarla.",
                        Rating = 5,
                        ReviewDate = DateTime.Now.AddDays(-10)
                    },
                    new Review
                    {
                        UserId = sofia,
                        BookId = klara,
                        ReviewTitle = "Ishiguro lo hace de nuevo",
                        Comment = "Una historia sobre la humanidad contada desde afuera. Profunda y emotiva.",
                        Rating = 5,
                        ReviewDate = DateTime.Now.AddDays(-3)
                    }
                );
                await context.SaveChangesAsync();
            }

            // --- ACTIVIDADES ---
            if (!await context.Activities.AnyAsync())
            {
                var sofia = (await context.Users.FirstAsync(u => u.Username == "sofia_m")).UserId;
                var diego = (await context.Users.FirstAsync(u => u.Username == "diego_r")).UserId;
                var piranesi = (await context.Books.FirstAsync(b => b.BookName == "Piranesi")).BookId;
                var klara = (await context.Books.FirstAsync(b => b.BookName == "Klara and the Sun")).BookId;
                var wayKings = (await context.Books.FirstAsync(b => b.BookName == "The Way of Kings")).BookId;

                context.Activities.AddRange(
                    new Activity { UserId = sofia, BookId = piranesi, ActionType = "termino", ActionDate = DateTime.Now.AddDays(-10) },
                    new Activity { UserId = sofia, BookId = klara, ActionType = "empezo", ActionDate = DateTime.Now.AddDays(-5) },
                    new Activity { UserId = sofia, BookId = piranesi, ActionType = "resena", ActionDate = DateTime.Now.AddDays(-3) },
                    new Activity { UserId = diego, BookId = wayKings, ActionType = "agrego", ActionDate = DateTime.Now.AddDays(-2) }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}