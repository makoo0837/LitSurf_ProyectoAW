using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Models.LitSurf;

namespace ProyectoAplicacionWeb.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(LitSurfContext context)
        {
            await context.Database.EnsureCreatedAsync();

            // ── GÉNEROS ────────────────────────────────────────────────────────────
            var genreNames = new[]
            {
                "Fantasía", "Ciencia Ficción", "Literatura", "Misterio", "Historia",
                "No Ficción", "Romance", "Thriller", "Horror", "Aventura"
            };
            var existingGenres = (await context.Genres.Select(g => g.GenreName).ToListAsync()).ToHashSet();
            foreach (var n in genreNames.Where(n => !existingGenres.Contains(n)))
                context.Genres.Add(new Genre { GenreName = n });
            await context.SaveChangesAsync();
            var genres = await context.Genres.ToDictionaryAsync(g => g.GenreName, g => g.GenreId);

            // ── IDIOMAS ────────────────────────────────────────────────────────────
            var langNames = new[] { "Español", "Inglés", "Francés", "Portugués", "Alemán", "Italiano", "Japonés" };
            var existingLangs = (await context.Languages.Select(l => l.LangName).ToListAsync()).ToHashSet();
            foreach (var n in langNames.Where(n => !existingLangs.Contains(n)))
                context.Languages.Add(new Language { LangName = n });
            await context.SaveChangesAsync();
            var langs = await context.Languages.ToDictionaryAsync(l => l.LangName, l => l.LanguageId);

            // ── EDITORIALES ────────────────────────────────────────────────────────
            var editorialNames = new[]
            {
                "Penguin Random House", "HarperCollins", "Planeta", "Anagrama", "Tor Books",
                "Alfaguara", "Seix Barral", "Salamandra", "Simon & Schuster",
                "Bloomsbury", "Del Rey", "Vintage", "Orbit"
            };
            var existingEds = (await context.Editorials.Select(e => e.EditorialName).ToListAsync()).ToHashSet();
            foreach (var n in editorialNames.Where(n => !existingEds.Contains(n)))
                context.Editorials.Add(new Editorial { EditorialName = n });
            await context.SaveChangesAsync();
            var eds = await context.Editorials.ToDictionaryAsync(e => e.EditorialName, e => e.EditorialId);

            // ── AUTORES ────────────────────────────────────────────────────────────
            var authorData = new (string Name, string Bio)[]
            {
                ("Kazuo Ishiguro",          "Premio Nobel de Literatura 2017."),
                ("Ursula K. Le Guin",       "Maestra de la ciencia ficción y la fantasía."),
                ("Brandon Sanderson",       "Autor de épica fantasía; creador del Cosmere."),
                ("Susanna Clarke",          "Autora de Jonathan Strange & Mr Norrell."),
                ("Becky Chambers",          "Autora de la serie Monk & Robot."),
                ("Min Jin Lee",             "Autora de Pachinko."),
                ("Percival Everett",        "Ganador del Pulitzer por James."),
                ("Gabriel García Márquez",  "Premio Nobel colombiano; padre del realismo mágico."),
                ("Isabel Allende",          "Escritora chilena; autora de La casa de los espíritus."),
                ("Jorge Luis Borges",       "Maestro del cuento fantástico argentino."),
                ("Mario Vargas Llosa",      "Premio Nobel peruano de Literatura 2010."),
                ("Julio Cortázar",          "Innovador del cuento latinoamericano."),
                ("Haruki Murakami",         "Novelista japonés de fama mundial."),
                ("Toni Morrison",           "Premio Nobel estadounidense de Literatura 1993."),
                ("Colson Whitehead",        "Autor de The Underground Railroad, ganador del Pulitzer."),
                ("Zadie Smith",             "Novelista y ensayista británica."),
                ("Chimamanda Ngozi Adichie","Escritora nigeriana; autora de Americanah."),
                ("N.K. Jemisin",            "Primera autora en ganar el Hugo tres años consecutivos."),
                ("Patrick Rothfuss",        "Autor de la Crónica del Asesino de Reyes."),
                ("George R.R. Martin",      "Creador de las Crónicas de Hielo y Fuego."),
                ("Neil Gaiman",             "Autor de fantasía y ficción especulativa."),
                ("Agatha Christie",         "Reina del crimen; autora más vendida de la historia."),
                ("Arthur Conan Doyle",      "Creador de Sherlock Holmes."),
                ("Ken Follett",             "Autor de thrillers históricos de gran escala."),
                ("Donna Tartt",             "Autora de El jilguero, ganadora del Pulitzer."),
                ("Frank Herbert",           "Creador de la saga Dune."),
                ("Cormac McCarthy",         "Autor de La carretera y No Country for Old Men."),
                ("Aldous Huxley",           "Autor de Un mundo feliz."),
                ("Andy Weir",               "Autor de The Martian y Project Hail Mary."),
                ("Yuval Noah Harari",       "Historiador y autor de Sapiens.")
            };
            var existingAuthors = (await context.Authors.Select(a => a.AuthorName).ToListAsync()).ToHashSet();
            foreach (var (name, bio) in authorData.Where(a => !existingAuthors.Contains(a.Name)))
                context.Authors.Add(new Author { AuthorName = name, Bio = bio });
            await context.SaveChangesAsync();
            var authors = await context.Authors.ToDictionaryAsync(a => a.AuthorName, a => a.AuthorId);

            // ── LIBROS ─────────────────────────────────────────────────────────────
            // (isbn, title, description, pages, authorName, genreName, editorialName, langName, publishYear)
            var bookData = new (string Isbn, string Title, string Desc, int Pages, string Author, string Genre, string Ed, string Lang, int Year)[]
            {
                // Existing books (safe to skip if already present)
                ("9780593318171",  "Klara and the Sun",
                 "Una inteligencia artificial observa el mundo desde la vitrina de una tienda mientras espera ser elegida.",
                 307, "Kazuo Ishiguro", "Ciencia Ficción", "Penguin Random House", "Inglés", 2021),

                ("9780060512484",  "The Dispossessed",
                 "Un físico viaja entre dos mundos gemelos —uno capitalista, uno anarquista— en busca de la verdad.",
                 387, "Ursula K. Le Guin", "Ciencia Ficción", "Tor Books", "Inglés", 1974),

                ("9780765326379",  "The Way of Kings",
                 "En un mundo azotado por tormentas, un esclavo, un guerrero y una académica descubren que una guerra antigua está a punto de regresar.",
                 1007, "Brandon Sanderson", "Fantasía", "Tor Books", "Inglés", 2010),

                ("9781635575637",  "Piranesi",
                 "Un hombre vive en una casa con pasillos infinitos, estatuas y mareas misteriosas, sin saber quién es realmente.",
                 272, "Susanna Clarke", "Misterio", "Penguin Random House", "Inglés", 2020),

                ("9781250798916",  "A Psalm for the Wild-Built",
                 "Un monje y un robot viajan juntos reflexionando sobre el propósito humano.",
                 160, "Becky Chambers", "Ciencia Ficción", "Tor Books", "Inglés", 2021),

                ("9781455563807",  "Pachinko",
                 "Saga épica de cuatro generaciones de una familia coreana que emigra a Japón a lo largo del siglo XX.",
                 485, "Min Jin Lee", "Literatura", "Penguin Random House", "Inglés", 2017),

                ("9780385550406",  "James",
                 "Reimaginación radical de Huckleberry Finn narrada desde la perspectiva del esclavo Jim.",
                 303, "Percival Everett", "Literatura", "Penguin Random House", "Inglés", 2024),

                // García Márquez
                ("9780060883287",  "Cien años de soledad",
                 "La saga de la familia Buendía a lo largo de cien años en el pueblo mítico de Macondo, obra cumbre del realismo mágico.",
                 417, "Gabriel García Márquez", "Literatura", "Alfaguara", "Español", 1967),

                ("9780140157239",  "El amor en los tiempos del cólera",
                 "Una historia de amor que dura más de cincuenta años, ambientada en el Caribe colombiano.",
                 348, "Gabriel García Márquez", "Romance", "Alfaguara", "Español", 1985),

                // Allende
                ("9780553383805",  "La casa de los espíritus",
                 "Cuatro generaciones de la familia Trueba en Chile, narradas con magia, política y amor.",
                 432, "Isabel Allende", "Literatura", "Seix Barral", "Español", 1982),

                // Borges
                ("9780802130303",  "Ficciones",
                 "Colección de cuentos que exploran laberintos, bibliotecas infinitas y mundos paralelos.",
                 192, "Jorge Luis Borges", "Literatura", "Anagrama", "Español", 1944),

                ("9789500804684",  "El Aleph",
                 "Un punto del espacio que contiene todos los puntos; cuentos sobre el infinito y la identidad.",
                 224, "Jorge Luis Borges", "Literatura", "Anagrama", "Español", 1949),

                // Vargas Llosa
                ("9786070738128",  "La ciudad y los perros",
                 "La vida brutal y jerárquica en un colegio militar de Lima revela las contradicciones de la sociedad peruana.",
                 384, "Mario Vargas Llosa", "Literatura", "Alfaguara", "Español", 1963),

                // Cortázar
                ("9788437604572",  "Rayuela",
                 "Una novela que puede leerse en varios órdenes, siguiendo a Horacio Oliveira en París y Buenos Aires.",
                 560, "Julio Cortázar", "Literatura", "Anagrama", "Español", 1963),

                // Murakami
                ("9780375704024",  "Norwegian Wood",
                 "Una historia de amor melancólica en el Tokio de los años 60, marcada por la pérdida y la nostalgia.",
                 296, "Haruki Murakami", "Romance", "Vintage", "Inglés", 1987),

                ("9781400079278",  "Kafka on the Shore",
                 "Dos historias paralelas se entrelazan: un adolescente que huye de casa y un anciano que puede hablar con gatos.",
                 467, "Haruki Murakami", "Literatura", "Vintage", "Inglés", 2002),

                ("9780525520047",  "Killing Commendatore",
                 "Un retratista se instala en la montaña y descubre un cuadro oculto que abre una grieta en la realidad.",
                 681, "Haruki Murakami", "Literatura", "Vintage", "Inglés", 2017),

                // Toni Morrison
                ("9781400033416",  "Beloved",
                 "Una mujer esclavizada es perseguida por el fantasma de su hija muerta en el Ohio de la posguerra civil.",
                 321, "Toni Morrison", "Literatura", "Vintage", "Inglés", 1987),

                ("9781400033423",  "Song of Solomon",
                 "Macon Dead III recorre el sur de los Estados Unidos en busca de sus raíces familiares y su propia identidad.",
                 337, "Toni Morrison", "Literatura", "Vintage", "Inglés", 1977),

                // Whitehead
                ("9780385537025",  "The Underground Railroad",
                 "Una joven esclava huye de Georgia usando un ferrocarril subterráneo literal en una América alternativa.",
                 306, "Colson Whitehead", "Historia", "Penguin Random House", "Inglés", 2016),

                // Zadie Smith
                ("9780375703867",  "White Teeth",
                 "Dos familias —una bangladesí y una inglesa— navegan la identidad, la historia y la modernidad en el Londres multicultural.",
                 448, "Zadie Smith", "Literatura", "Vintage", "Inglés", 2000),

                // Adichie
                ("9780307455925",  "Americanah",
                 "Una mujer nigeriana emigra a Estados Unidos y descubre la complejidad de la raza, la identidad y el amor.",
                 477, "Chimamanda Ngozi Adichie", "Literatura", "Vintage", "Inglés", 2013),

                // N.K. Jemisin
                ("9780316229296",  "The Fifth Season",
                 "En un continente devastado por catástrofes sísmicas, quienes pueden controlar la tierra son temidos y esclavizados.",
                 468, "N.K. Jemisin", "Ciencia Ficción", "Orbit", "Inglés", 2015),

                // Rothfuss
                ("9780756404741",  "The Name of the Wind",
                 "Kvothe, el mago más legendario de su tiempo, narra su propia historia en una posada al fin del mundo.",
                 662, "Patrick Rothfuss", "Fantasía", "Del Rey", "Inglés", 2007),

                // George R.R. Martin
                ("9780553573404",  "A Game of Thrones",
                 "Las grandes casas de Poniente compiten por el Trono de Hierro en una lucha que amenaza con destruirlo todo.",
                 835, "George R.R. Martin", "Fantasía", "Del Rey", "Inglés", 1996),

                ("9780553579901",  "A Storm of Swords",
                 "Las guerras del Trono de Hierro alcanzan su punto de mayor brutalidad con traiciones y batallas épicas.",
                 1177, "George R.R. Martin", "Fantasía", "Del Rey", "Inglés", 2000),

                // Neil Gaiman
                ("9780060558123",  "American Gods",
                 "Un ex convicto se une a un misterioso dios nórdico en un viaje por la América profunda donde los viejos dioses luchan contra los nuevos.",
                 541, "Neil Gaiman", "Fantasía", "HarperCollins", "Inglés", 2001),

                ("9780380789023",  "Good Omens",
                 "Un ángel y un demonio se alían para evitar el Apocalipsis porque ambos se han encariñado demasiado con la humanidad.",
                 383, "Neil Gaiman", "Fantasía", "HarperCollins", "Inglés", 1990),

                // Agatha Christie
                ("9780062693662",  "Murder on the Orient Express",
                 "Hércules Poirot queda atrapado en el Orient Express con un cadáver y doce sospechosos.",
                 256, "Agatha Christie", "Misterio", "HarperCollins", "Inglés", 1934),

                ("9780312330873",  "And Then There Were None",
                 "Diez desconocidos son invitados a una isla aislada donde comienzan a morir uno a uno.",
                 264, "Agatha Christie", "Misterio", "Simon & Schuster", "Inglés", 1939),

                // Conan Doyle
                ("9780307474278",  "The Hound of the Baskervilles",
                 "Sherlock Holmes investiga la maldición que acecha a la familia Baskerville en los páramos de Devonshire.",
                 248, "Arthur Conan Doyle", "Misterio", "Penguin Random House", "Inglés", 1902),

                // Ken Follett
                ("9780451166890",  "The Pillars of the Earth",
                 "La construcción de una catedral en la Inglaterra medieval sirve de telón de fondo para una saga de amor, poder y fe.",
                 973, "Ken Follett", "Historia", "Penguin Random House", "Inglés", 1989),

                // Donna Tartt
                ("9781400031702",  "The Secret History",
                 "Un grupo de estudiantes de clásicas en Vermont encubren un asesinato que ellos mismos cometieron.",
                 559, "Donna Tartt", "Misterio", "Vintage", "Inglés", 1992),

                ("9780316055437",  "The Goldfinch",
                 "Un niño sobrevive a un atentado en un museo de Nueva York y se lleva consigo un pequeño cuadro que marcará su vida.",
                 771, "Donna Tartt", "Literatura", "Little Brown", "Inglés", 2013),

                // Frank Herbert
                ("9780441013593",  "Dune",
                 "En el desértico planeta Arrakis, único origen de la especia más valiosa del universo, Paul Atreides descubre su destino.",
                 688, "Frank Herbert", "Ciencia Ficción", "Del Rey", "Inglés", 1965),

                ("9780441013597",  "Dune Messiah",
                 "Paul Atreides, convertido en emperador del universo, enfrenta las consecuencias de su propia leyenda.",
                 368, "Frank Herbert", "Ciencia Ficción", "Del Rey", "Inglés", 1969),

                // Cormac McCarthy
                ("9780307387899",  "The Road",
                 "Un padre y su hijo atraviesan una América devastada por el apocalipsis, buscando sobrevivir y preservar la bondad.",
                 287, "Cormac McCarthy", "Literatura", "Vintage", "Inglés", 2006),

                // Aldous Huxley
                ("9780060850524",  "Brave New World",
                 "Una distopía donde la humanidad ha sido condicionada para la felicidad perfecta al precio de la libertad y el arte.",
                 311, "Aldous Huxley", "Ciencia Ficción", "HarperCollins", "Inglés", 1932),

                // Sanderson extras
                ("9780765311788",  "Mistborn: The Final Empire",
                 "Una ladrona y un grupo de rebeldes planean derrocar al Lord Legislador inmortal usando magia que requiere ingerir metales.",
                 541, "Brandon Sanderson", "Fantasía", "Tor Books", "Inglés", 2006),

                ("9780765326362",  "Words of Radiance",
                 "Segundo volumen del Archivo de las Tormentas: los secretos de los Caballeros Radiantes empiezan a revelarse.",
                 1087, "Brandon Sanderson", "Fantasía", "Tor Books", "Inglés", 2014),

                // Ishiguro extras
                ("9780679731726",  "The Remains of the Day",
                 "Un mayordomo inglés recorre el país y reflexiona sobre el deber, la represión emocional y los errores del pasado.",
                 245, "Kazuo Ishiguro", "Literatura", "Vintage", "Inglés", 1989),

                ("9781400078776",  "Never Let Me Go",
                 "Tres amigos criados en un internado idílico descubren poco a poco la verdad oscura sobre su existencia.",
                 288, "Kazuo Ishiguro", "Ciencia Ficción", "Vintage", "Inglés", 2005),

                // Le Guin extras
                ("9780441478125",  "The Left Hand of Darkness",
                 "Un enviado humano llega a un planeta donde los habitantes no tienen género fijo, y debe entender una cultura radicalmente diferente.",
                 304, "Ursula K. Le Guin", "Ciencia Ficción", "Del Rey", "Inglés", 1969),

                ("9780553383041",  "A Wizard of Earthsea",
                 "Un joven mago comete un error que libera una sombra oscura en el mundo y debe perseguirla hasta los confines del mar.",
                 183, "Ursula K. Le Guin", "Fantasía", "Del Rey", "Inglés", 1968),

                // Clarke
                ("9781582344164",  "Jonathan Strange & Mr Norrell",
                 "Dos magos resucitan la magia en la Inglaterra del siglo XIX, pero sus métodos y ambiciones chocan irreconciliablemente.",
                 782, "Susanna Clarke", "Fantasía", "Bloomsbury", "Inglés", 2004),

                // Andy Weir
                ("9780553418026",  "The Martian",
                 "Un astronauta queda abandonado en Marte y debe usar la ciencia y el ingenio para sobrevivir hasta que llegue el rescate.",
                 369, "Andy Weir", "Ciencia Ficción", "Del Rey", "Inglés", 2011),

                ("9780593135204",  "Project Hail Mary",
                 "Un científico despierta solo en una nave espacial sin recordar su misión: salvar a la humanidad de la extinción.",
                 476, "Andy Weir", "Ciencia Ficción", "Del Rey", "Inglés", 2021),

                // Harari
                ("9780062316097",  "Sapiens",
                 "Un recorrido provocador por la historia de la humanidad, desde el Homo sapiens hasta el mundo globalizado actual.",
                 443, "Yuval Noah Harari", "No Ficción", "HarperCollins", "Inglés", 2011),

                // Chambers extra
                ("9781250236159",  "A Desolation Called Peace",
                 "Una flota espacial de la humanidad encuentra una señal de vida alienígena y debe decidir qué hacer con ella.",
                 359, "Becky Chambers", "Ciencia Ficción", "Tor Books", "Inglés", 2021),
            };

            var existingIsbns  = (await context.Books.Where(b => b.Isbn != null).Select(b => b.Isbn!).ToListAsync()).ToHashSet();
            var existingTitles = (await context.Books.Select(b => b.BookName).ToListAsync()).ToHashSet();

            foreach (var b in bookData)
            {
                if (existingIsbns.Contains(b.Isbn) || existingTitles.Contains(b.Title)) continue;
                if (!authors.TryGetValue(b.Author, out var aId)) continue;
                if (!genres.TryGetValue(b.Genre,   out var gId)) continue;
                eds.TryGetValue(b.Ed,      out var eId);
                langs.TryGetValue(b.Lang,  out var lId);

                context.Books.Add(new Book
                {
                    BookName      = b.Title,
                    Description   = b.Desc,
                    Pages         = b.Pages,
                    AuthorId      = aId,
                    GenreId       = gId,
                    EditorialId   = eId > 0 ? eId : null,
                    LanguageId    = lId > 0 ? lId : null,
                    Isbn          = b.Isbn,
                    PublishingDate = new DateOnly(b.Year, 1, 1),
                    Cover         = $"https://covers.openlibrary.org/b/isbn/{b.Isbn}-L.jpg"
                });
                existingIsbns.Add(b.Isbn);
                existingTitles.Add(b.Title);
            }
            await context.SaveChangesAsync();

            // ── USUARIOS ───────────────────────────────────────────────────────────
            var userData = new (string Username, string Name, string Last, string Email, string Type)[]
            {
                ("admin",       "Administrador", "LitSurf",    "admin@litsurf.com",      "Admin"),
                ("sofia_m",     "Sofía",         "Martínez",   "sofia@litsurf.com",      "User"),
                ("diego_r",     "Diego",         "Ramírez",    "diego@litsurf.com",      "User"),
                ("lucia_g",     "Lucía",         "González",   "lucia@litsurf.com",      "User"),
                ("carlos_v",    "Carlos",        "Vega",       "carlos@litsurf.com",     "User"),
                ("maria_p",     "María",         "Pérez",      "maria@litsurf.com",      "User"),
                ("ana_l",       "Ana",           "López",      "ana@litsurf.com",        "User"),
                ("pedro_m",     "Pedro",         "Morales",    "pedro@litsurf.com",      "User"),
                ("valentina_c", "Valentina",     "Castro",     "valentina@litsurf.com",  "User"),
                ("roberto_s",   "Roberto",       "Sánchez",    "roberto@litsurf.com",    "User"),
            };
            var existingEmails = (await context.Users.Select(u => u.Email).ToListAsync()).ToHashSet();
            foreach (var u in userData.Where(u => !existingEmails.Contains(u.Email)))
            {
                context.Users.Add(new User
                {
                    Username     = u.Username,
                    Name         = u.Name,
                    Lastname     = u.Last,
                    Email        = u.Email,
                    UserType     = u.Type,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("User1234!"),
                    CreatedAt    = DateTime.Now
                });
            }
            await context.SaveChangesAsync();
            var users = await context.Users.Where(u => u.UserType == "User")
                                           .ToDictionaryAsync(u => u.Username, u => u.UserId);

            // ── LIBREROS ───────────────────────────────────────────────────────────
            if (!await context.Shelves.AnyAsync())
            {
                var shelfDefs = new (string User, string[] Names)[]
                {
                    ("sofia_m",     new[]{ "Leyendo ahora", "Leídos", "Por leer", "Favoritos" }),
                    ("diego_r",     new[]{ "Mi lista", "Terminados", "Pendientes" }),
                    ("lucia_g",     new[]{ "En progreso", "Lista de deseos", "Recomendados" }),
                    ("carlos_v",    new[]{ "Leyendo", "Completados" }),
                    ("maria_p",     new[]{ "En curso", "Favoritos", "Para después" }),
                    ("ana_l",       new[]{ "Mis lecturas", "Ya leí" }),
                    ("pedro_m",     new[]{ "Lista", "Terminados" }),
                    ("valentina_c", new[]{ "Leyendo", "Leídos", "Wishlist" }),
                    ("roberto_s",   new[]{ "Por leer", "Completados" }),
                };
                foreach (var (uname, names) in shelfDefs)
                {
                    if (!users.TryGetValue(uname, out var uid)) continue;
                    foreach (var sname in names)
                        context.Shelves.Add(new Shelf { ShelfName = sname, UserId = uid, CreatedAt = DateTime.Now });
                }
                await context.SaveChangesAsync();
            }

            // ── USERBOOKS (libros en progreso) ─────────────────────────────────────
            if (!await context.UserBooks.AnyAsync())
            {
                var booksMap = await context.Books.ToDictionaryAsync(b => b.BookName, b => b.BookId);

                Book? Get(string title) => booksMap.TryGetValue(title, out var id)
                    ? new Book { BookId = id } : null;

                var entries = new (string User, string Title, string Status, int Prog, int DaysAgo)[]
                {
                    ("sofia_m",     "Klara and the Sun",         "reading",   65, 5),
                    ("sofia_m",     "Piranesi",                  "completed", 100, 15),
                    ("sofia_m",     "Pachinko",                  "completed", 100, 40),
                    ("sofia_m",     "Norwegian Wood",            "reading",   30, 2),
                    ("diego_r",     "The Way of Kings",          "reading",   45, 10),
                    ("diego_r",     "Dune",                      "completed", 100, 20),
                    ("diego_r",     "A Game of Thrones",         "reading",   70, 7),
                    ("lucia_g",     "Cien años de soledad",      "completed", 100, 30),
                    ("lucia_g",     "Ficciones",                 "reading",   55, 4),
                    ("lucia_g",     "Americanah",                "to-read",   0,  1),
                    ("carlos_v",    "Brave New World",           "completed", 100, 25),
                    ("carlos_v",    "The Martian",               "reading",   80, 3),
                    ("carlos_v",    "Project Hail Mary",         "to-read",   0,  1),
                    ("maria_p",     "Beloved",                   "completed", 100, 50),
                    ("maria_p",     "Murder on the Orient Express","reading",  40, 6),
                    ("maria_p",     "The Secret History",        "to-read",   0,  2),
                    ("ana_l",       "La casa de los espíritus",  "completed", 100, 35),
                    ("ana_l",       "Rayuela",                   "reading",   25, 8),
                    ("pedro_m",     "The Name of the Wind",      "reading",   60, 12),
                    ("pedro_m",     "Mistborn: The Final Empire","completed", 100, 45),
                    ("valentina_c", "Sapiens",                   "reading",   50, 9),
                    ("valentina_c", "Never Let Me Go",           "completed", 100, 22),
                    ("valentina_c", "The Road",                  "reading",   35, 5),
                    ("roberto_s",   "American Gods",             "reading",   75, 4),
                    ("roberto_s",   "Good Omens",                "completed", 100, 18),
                };

                var now = DateTime.Now;
                foreach (var (uname, title, status, prog, days) in entries)
                {
                    if (!users.TryGetValue(uname, out var uid)) continue;
                    if (!booksMap.TryGetValue(title, out var bid)) continue;
                    var start = now.AddDays(-days - 5);
                    var finish = status == "completed" ? now.AddDays(-days) : (DateTime?)null;
                    context.UserBooks.Add(new UserBook
                    {
                        UserId      = uid,
                        BookId      = bid,
                        Status      = status,
                        Progress    = prog,
                        StartDate   = start,
                        FinishDate  = finish,
                        LastUpdated = now.AddDays(-days)
                    });
                }
                await context.SaveChangesAsync();
            }

            // ── RESEÑAS ────────────────────────────────────────────────────────────
            if (!await context.Reviews.AnyAsync())
            {
                var booksMap = await context.Books.ToDictionaryAsync(b => b.BookName, b => b.BookId);
                var now = DateTime.Now;

                var reviews = new (string User, string Title, string RevTitle, string Comment, int Stars, int DaysAgo)[]
                {
                    ("sofia_m",     "Piranesi",
                     "Una novela que te envuelve completamente",
                     "La narrativa es única y el mundo que construye Clarke es fascinante. Imposible dejarla. La más original que he leído en años.",
                     5, 14),

                    ("sofia_m",     "Klara and the Sun",
                     "Ishiguro lo hace de nuevo",
                     "Una historia sobre la humanidad contada desde afuera. Profunda y emotiva. Klara es uno de los personajes más memorables que recuerdo.",
                     5, 3),

                    ("sofia_m",     "Pachinko",
                     "Una saga imprescindible",
                     "Leer Pachinko fue una experiencia transformadora. La historia abarca décadas con una precisión emocional asombrosa.",
                     5, 38),

                    ("diego_r",     "Dune",
                     "El rey de la ciencia ficción",
                     "Herbert construyó un universo tan denso y coherente que ninguna otra obra de SF ha logrado igualar. Épico en todos los sentidos.",
                     5, 19),

                    ("diego_r",     "The Way of Kings",
                     "Fantasía épica en su máxima expresión",
                     "Sanderson es un maestro del worldbuilding. El sistema de magia es brillante y los personajes crecen de forma orgánica.",
                     5, 9),

                    ("lucia_g",     "Cien años de soledad",
                     "El mejor libro que he leído en mi vida",
                     "García Márquez creó algo que trasciende la literatura. Macondo es tan real como cualquier ciudad del mundo.",
                     5, 28),

                    ("lucia_g",     "Ficciones",
                     "Borges es otro nivel",
                     "Cada cuento es un universo en sí mismo. La Biblioteca de Babel me hizo repensar la realidad.",
                     5, 3),

                    ("carlos_v",    "Brave New World",
                     "Distopía que se vuelve más relevante cada año",
                     "Huxley predijo el futuro con una precisión inquietante. La idea de que la opresión puede venir de la comodidad es aterradora.",
                     5, 24),

                    ("carlos_v",    "The Martian",
                     "Ciencia ficción accesible y emocionante",
                     "Weir logra que la ciencia sea emocionante y humana. Mark Watney es un personaje increíblemente carismático.",
                     4, 2),

                    ("maria_p",     "Beloved",
                     "Devastadora y hermosa a la vez",
                     "Morrison escribe con una intensidad que pocas veces he encontrado. La historia de Sethe es imposible de olvidar.",
                     5, 48),

                    ("maria_p",     "Murder on the Orient Express",
                     "Christie en su mejor momento",
                     "El giro final es uno de los más satisfactorios de la literatura de misterio. Releído varias veces y siempre sorprende.",
                     5, 5),

                    ("ana_l",       "La casa de los espíritus",
                     "Allende como heredera del realismo mágico",
                     "Una novela poderosa que combina historia política con magia familiar. Clara y Esteban son personajes inolvidables.",
                     5, 33),

                    ("ana_l",       "Rayuela",
                     "Un desafío que vale cada página",
                     "Cortázar rompe todas las convenciones narrativas de forma brillante. No es una lectura fácil, pero es profundamente recompensante.",
                     4, 7),

                    ("pedro_m",     "Mistborn: The Final Empire",
                     "Sistema de magia más original que he visto",
                     "La alomancia es un sistema de magia tan elegante y bien pensado que cambia el estándar del género. La trama además no decepciona.",
                     5, 43),

                    ("pedro_m",     "The Name of the Wind",
                     "Kvothe es un personaje fascinante",
                     "Rothfuss escribe con una prosa poética que pocos autores de fantasía pueden igualar. Esperando el tercer libro desde hace años.",
                     5, 11),

                    ("valentina_c", "Sapiens",
                     "Cambia cómo ves el mundo",
                     "Harari tiene el don de hacer accesibles ideas enormemente complejas. Imprescindible para entender de dónde venimos.",
                     5, 8),

                    ("valentina_c", "Never Let Me Go",
                     "Me partió el corazón",
                     "Ishiguro construye la tragedia con tanta delicadeza que cuando llega el golpe final no tienes defensas. Brillante y devastadora.",
                     5, 21),

                    ("roberto_s",   "Good Omens",
                     "La comedia del fin del mundo",
                     "Gaiman y Pratchett crean algo que es a la vez hilarante y profundamente humano. Aziraphale y Crowley son una pareja perfecta.",
                     5, 17),

                    ("roberto_s",   "American Gods",
                     "La América que no ves",
                     "Gaiman usa la mitología para hacer un retrato oscuro y brillante de los Estados Unidos. Shadow es un protagonista magnético.",
                     4, 3),

                    ("sofia_m",     "Norwegian Wood",
                     "Murakami y la melancolía perfecta",
                     "Una novela de una tristeza hermosa. Murakami captura la pérdida y el primer amor con una precisión que duele.",
                     4, 1),
                };

                foreach (var (uname, bookTitle, revTitle, comment, stars, daysAgo) in reviews)
                {
                    if (!users.TryGetValue(uname, out var uid)) continue;
                    if (!booksMap.TryGetValue(bookTitle, out var bid)) continue;
                    context.Reviews.Add(new Review
                    {
                        UserId      = uid,
                        BookId      = bid,
                        ReviewTitle = revTitle,
                        Comment     = comment,
                        Rating      = stars,
                        ReviewDate  = now.AddDays(-daysAgo)
                    });
                }
                await context.SaveChangesAsync();
            }

            // ── ACTIVIDADES ────────────────────────────────────────────────────────
            if (!await context.Activities.AnyAsync())
            {
                var booksMap = await context.Books.ToDictionaryAsync(b => b.BookName, b => b.BookId);
                var now = DateTime.Now;

                var acts = new (string User, string Title, string Action, int HoursAgo)[]
                {
                    ("sofia_m",     "Norwegian Wood",            "empezo",  2),
                    ("roberto_s",   "American Gods",             "agrego",  4),
                    ("carlos_v",    "The Martian",               "empezo",  6),
                    ("valentina_c", "The Road",                  "empezo",  8),
                    ("sofia_m",     "Klara and the Sun",         "resena",  10),
                    ("roberto_s",   "Good Omens",                "resena",  12),
                    ("valentina_c", "Sapiens",                   "empezo",  15),
                    ("pedro_m",     "The Name of the Wind",      "empezo",  18),
                    ("ana_l",       "Rayuela",                   "empezo",  22),
                    ("roberto_s",   "Good Omens",                "termino", 28),
                    ("valentina_c", "Never Let Me Go",           "resena",  32),
                    ("maria_p",     "Murder on the Orient Express","empezo", 36),
                    ("carlos_v",    "Brave New World",           "resena",  42),
                    ("ana_l",       "La casa de los espíritus",  "resena",  50),
                    ("lucia_g",     "Ficciones",                 "empezo",  55),
                    ("pedro_m",     "Mistborn: The Final Empire","resena",  60),
                    ("diego_r",     "A Game of Thrones",         "empezo",  70),
                    ("sofia_m",     "Pachinko",                  "resena",  72),
                    ("lucia_g",     "Cien años de soledad",      "resena",  80),
                    ("diego_r",     "Dune",                      "resena",  90),
                    ("maria_p",     "Beloved",                   "resena",  100),
                    ("sofia_m",     "Pachinko",                  "termino", 120),
                    ("diego_r",     "Dune",                      "termino", 130),
                    ("lucia_g",     "Cien años de soledad",      "termino", 140),
                    ("carlos_v",    "Brave New World",           "termino", 150),
                    ("maria_p",     "Beloved",                   "termino", 180),
                    ("ana_l",       "La casa de los espíritus",  "termino", 200),
                    ("pedro_m",     "Mistborn: The Final Empire","termino", 220),
                    ("valentina_c", "Never Let Me Go",           "termino", 240),
                    ("roberto_s",   "Good Omens",                "agrego",  260),
                };

                foreach (var (uname, bookTitle, action, hoursAgo) in acts)
                {
                    if (!users.TryGetValue(uname, out var uid)) continue;
                    if (!booksMap.TryGetValue(bookTitle, out var bid)) continue;
                    context.Activities.Add(new Activity
                    {
                        UserId     = uid,
                        BookId     = bid,
                        ActionType = action,
                        ActionDate = now.AddHours(-hoursAgo)
                    });
                }
                await context.SaveChangesAsync();
            }
        }
    }
}
