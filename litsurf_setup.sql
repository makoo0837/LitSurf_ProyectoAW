-- ============================================================
--  LitSurf  -  Script completo de base de datos  (SQL Server)
--  Crea la BD, todas las tablas y puebla los datos iniciales.
--
--  Usuarios demo incluidos:
--    admin / Admin1234!
--    sofia_m, diego_r, lucia_g, carlos_v, maria_p,
--    ana_l, pedro_m, valentina_c, roberto_s  ->  User1234!
--
--  NOTA CONTRASEÑAS: Los hashes BCrypt al final del bloque de
--  [User] se generan al ejecutar la app con BD vacía (seeder).
--  Si quieres insertar usuarios manualmente sin arrancar la app,
--  ve al apartado "GENERAR HASHES" al final de este script.
-- ============================================================

USE master;
GO

IF DB_ID('LitSurf') IS NULL
    CREATE DATABASE LitSurf;
GO

USE LitSurf;
GO

-- ============================================================
--  TABLAS
-- ============================================================

IF OBJECT_ID('Activity',  'U') IS NULL
IF OBJECT_ID('ShelfBook', 'U') IS NULL
IF OBJECT_ID('UserBook',  'U') IS NULL
IF OBJECT_ID('Review',    'U') IS NULL
IF OBJECT_ID('Shelf',     'U') IS NULL
IF OBJECT_ID('Book',      'U') IS NULL
IF OBJECT_ID('Author',    'U') IS NULL
IF OBJECT_ID('Genre',     'U') IS NULL
IF OBJECT_ID('Language',  'U') IS NULL
IF OBJECT_ID('Editorial', 'U') IS NULL
IF OBJECT_ID('[User]',    'U') IS NULL
PRINT 'Creando tablas...';

-- Genre -------------------------------------------------------
IF OBJECT_ID('Genre', 'U') IS NULL
CREATE TABLE Genre (
    GenreId   INT IDENTITY(1,1) NOT NULL,
    GenreName VARCHAR(100)      NOT NULL,
    CONSTRAINT PK__Genre   PRIMARY KEY (GenreId),
    CONSTRAINT UQ__Genre__GenreName UNIQUE (GenreName)
);

-- Language ----------------------------------------------------
IF OBJECT_ID('Language', 'U') IS NULL
CREATE TABLE Language (
    LanguageId INT IDENTITY(1,1) NOT NULL,
    LangName   VARCHAR(50)       NOT NULL,
    CONSTRAINT PK__Language PRIMARY KEY (LanguageId),
    CONSTRAINT UQ__Language__LangName UNIQUE (LangName)
);

-- Editorial ---------------------------------------------------
IF OBJECT_ID('Editorial', 'U') IS NULL
CREATE TABLE Editorial (
    EditorialId   INT IDENTITY(1,1) NOT NULL,
    EditorialName VARCHAR(150)      NOT NULL,
    CONSTRAINT PK__Editorial PRIMARY KEY (EditorialId),
    CONSTRAINT UQ__Editorial__EditorialName UNIQUE (EditorialName)
);

-- Author ------------------------------------------------------
IF OBJECT_ID('Author', 'U') IS NULL
CREATE TABLE Author (
    AuthorId   INT IDENTITY(1,1) NOT NULL,
    AuthorName VARCHAR(150)      NOT NULL,
    Bio        TEXT              NULL,
    CONSTRAINT PK__Author PRIMARY KEY (AuthorId)
);

-- Book --------------------------------------------------------
IF OBJECT_ID('Book', 'U') IS NULL
CREATE TABLE Book (
    BookId          INT IDENTITY(1,1) NOT NULL,
    BookName        VARCHAR(200)      NOT NULL,
    Description     TEXT              NULL,
    Pages           INT               NULL,
    GenreId         INT               NOT NULL,
    AuthorId        INT               NOT NULL,
    EditorialId     INT               NULL,
    PublishingDate  DATE              NULL,
    Edition         VARCHAR(50)       NULL,
    LanguageId      INT               NULL,
    Cover           VARCHAR(500)      NULL,
    ISBN            VARCHAR(20)       NULL,
    CONSTRAINT PK__Book        PRIMARY KEY (BookId),
    CONSTRAINT UQ__Book__ISBN  UNIQUE (ISBN),
    CONSTRAINT FK_Book_Author    FOREIGN KEY (AuthorId)    REFERENCES Author(AuthorId),
    CONSTRAINT FK_Book_Genre     FOREIGN KEY (GenreId)     REFERENCES Genre(GenreId),
    CONSTRAINT FK_Book_Editorial FOREIGN KEY (EditorialId) REFERENCES Editorial(EditorialId),
    CONSTRAINT FK_Book_Language  FOREIGN KEY (LanguageId)  REFERENCES Language(LanguageId)
);

-- [User] ------------------------------------------------------
IF OBJECT_ID('[User]', 'U') IS NULL
CREATE TABLE [User] (
    UserId       INT IDENTITY(1,1) NOT NULL,
    Username     VARCHAR(50)       NOT NULL,
    Name         VARCHAR(100)      NOT NULL,
    Lastname     VARCHAR(100)      NOT NULL,
    Email        VARCHAR(150)      NOT NULL,
    UserType     VARCHAR(20)       NOT NULL,
    PasswordHash VARCHAR(255)      NOT NULL,
    CreatedAt    DATETIME          NOT NULL DEFAULT GETDATE(),
    CONSTRAINT PK__User         PRIMARY KEY (UserId),
    CONSTRAINT UQ__User__Username UNIQUE (Username),
    CONSTRAINT UQ__User__Email    UNIQUE (Email)
);

-- Review ------------------------------------------------------
IF OBJECT_ID('Review', 'U') IS NULL
CREATE TABLE Review (
    ReviewId    INT IDENTITY(1,1) NOT NULL,
    UserId      INT               NOT NULL,
    BookId      INT               NOT NULL,
    ReviewTitle VARCHAR(200)      NULL,
    Comment     TEXT              NULL,
    Rating      INT               NOT NULL,
    ReviewDate  DATETIME          NOT NULL DEFAULT GETDATE(),
    CONSTRAINT PK__Review    PRIMARY KEY (ReviewId),
    CONSTRAINT UQ_Review     UNIQUE (UserId, BookId),
    CONSTRAINT FK_Review_Book FOREIGN KEY (BookId) REFERENCES Book(BookId),
    CONSTRAINT FK_Review_User FOREIGN KEY (UserId) REFERENCES [User](UserId)
);

-- Shelf -------------------------------------------------------
IF OBJECT_ID('Shelf', 'U') IS NULL
CREATE TABLE Shelf (
    ShelfId   INT IDENTITY(1,1) NOT NULL,
    ShelfName VARCHAR(100)      NOT NULL,
    UserId    INT               NOT NULL,
    CreatedAt DATETIME          NOT NULL DEFAULT GETDATE(),
    CONSTRAINT PK__Shelf     PRIMARY KEY (ShelfId),
    CONSTRAINT FK_Shelf_User FOREIGN KEY (UserId) REFERENCES [User](UserId)
);

-- Activity ----------------------------------------------------
IF OBJECT_ID('Activity', 'U') IS NULL
CREATE TABLE Activity (
    ActivityId INT IDENTITY(1,1) NOT NULL,
    UserId     INT               NOT NULL,
    BookId     INT               NOT NULL,
    ActionType VARCHAR(30)       NOT NULL,
    ActionDate DATETIME          NOT NULL DEFAULT GETDATE(),
    CONSTRAINT PK__Activity      PRIMARY KEY (ActivityId),
    CONSTRAINT FK_Activity_Book  FOREIGN KEY (BookId) REFERENCES Book(BookId),
    CONSTRAINT FK_Activity_User  FOREIGN KEY (UserId) REFERENCES [User](UserId)
);

-- ShelfBook ---------------------------------------------------
IF OBJECT_ID('ShelfBook', 'U') IS NULL
CREATE TABLE ShelfBook (
    ShelfBookId INT IDENTITY(1,1) NOT NULL,
    ShelfId     INT               NOT NULL,
    BookId      INT               NOT NULL,
    AddedDate   DATETIME          NOT NULL DEFAULT GETDATE(),
    CONSTRAINT PK__ShelfBook      PRIMARY KEY (ShelfBookId),
    CONSTRAINT UQ_ShelfBook        UNIQUE (ShelfId, BookId),
    CONSTRAINT FK_ShelfBook_Book  FOREIGN KEY (BookId)  REFERENCES Book(BookId),
    CONSTRAINT FK_ShelfBook_Shelf FOREIGN KEY (ShelfId) REFERENCES Shelf(ShelfId)
);

-- UserBook ----------------------------------------------------
IF OBJECT_ID('UserBook', 'U') IS NULL
CREATE TABLE UserBook (
    UserBookId  INT IDENTITY(1,1) NOT NULL,
    UserId      INT               NOT NULL,
    BookId      INT               NOT NULL,
    Status      VARCHAR(20)       NOT NULL,
    Progress    INT               NOT NULL DEFAULT 0,
    StartDate   DATETIME          NULL,
    FinishDate  DATETIME          NULL,
    LastUpdated DATETIME          NOT NULL DEFAULT GETDATE(),
    CONSTRAINT PK__UserBook      PRIMARY KEY (UserBookId),
    CONSTRAINT UQ_UserBook        UNIQUE (UserId, BookId),
    CONSTRAINT FK_UserBook_Book  FOREIGN KEY (BookId) REFERENCES Book(BookId),
    CONSTRAINT FK_UserBook_User  FOREIGN KEY (UserId) REFERENCES [User](UserId)
);
GO

-- ============================================================
--  DATOS  -  Géneros
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM Genre)
BEGIN
    INSERT INTO Genre (GenreName) VALUES
    ('Fantasía'),('Ciencia Ficción'),('Literatura'),('Misterio'),
    ('Historia'),('No Ficción'),('Romance'),('Thriller'),('Horror'),('Aventura');
    PRINT 'Géneros insertados.';
END
GO

-- ============================================================
--  DATOS  -  Idiomas
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM Language)
BEGIN
    INSERT INTO Language (LangName) VALUES
    ('Español'),('Inglés'),('Francés'),('Portugués'),
    ('Alemán'),('Italiano'),('Japonés');
    PRINT 'Idiomas insertados.';
END
GO

-- ============================================================
--  DATOS  -  Editoriales
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM Editorial)
BEGIN
    INSERT INTO Editorial (EditorialName) VALUES
    ('Penguin Random House'),('HarperCollins'),('Planeta'),('Anagrama'),
    ('Tor Books'),('Alfaguara'),('Seix Barral'),('Salamandra'),
    ('Simon & Schuster'),('Bloomsbury'),('Del Rey'),('Vintage'),('Orbit');
    PRINT 'Editoriales insertadas.';
END
GO

-- ============================================================
--  DATOS  -  Autores
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM Author)
BEGIN
    INSERT INTO Author (AuthorName, Bio) VALUES
    ('Kazuo Ishiguro',          'Premio Nobel de Literatura 2017.'),
    ('Ursula K. Le Guin',       'Maestra de la ciencia ficción y la fantasía.'),
    ('Brandon Sanderson',       'Autor de épica fantasía; creador del Cosmere.'),
    ('Susanna Clarke',          'Autora de Jonathan Strange & Mr Norrell.'),
    ('Becky Chambers',          'Autora de la serie Monk & Robot.'),
    ('Min Jin Lee',             'Autora de Pachinko.'),
    ('Percival Everett',        'Ganador del Pulitzer por James.'),
    ('Gabriel García Márquez',  'Premio Nobel colombiano; padre del realismo mágico.'),
    ('Isabel Allende',          'Escritora chilena; autora de La casa de los espíritus.'),
    ('Jorge Luis Borges',       'Maestro del cuento fantástico argentino.'),
    ('Mario Vargas Llosa',      'Premio Nobel peruano de Literatura 2010.'),
    ('Julio Cortázar',          'Innovador del cuento latinoamericano.'),
    ('Haruki Murakami',         'Novelista japonés de fama mundial.'),
    ('Toni Morrison',           'Premio Nobel estadounidense de Literatura 1993.'),
    ('Colson Whitehead',        'Autor de The Underground Railroad, ganador del Pulitzer.'),
    ('Zadie Smith',             'Novelista y ensayista británica.'),
    ('Chimamanda Ngozi Adichie','Escritora nigeriana; autora de Americanah.'),
    ('N.K. Jemisin',            'Primera autora en ganar el Hugo tres años consecutivos.'),
    ('Patrick Rothfuss',        'Autor de la Crónica del Asesino de Reyes.'),
    ('George R.R. Martin',      'Creador de las Crónicas de Hielo y Fuego.'),
    ('Neil Gaiman',             'Autor de fantasía y ficción especulativa.'),
    ('Agatha Christie',         'Reina del crimen; autora más vendida de la historia.'),
    ('Arthur Conan Doyle',      'Creador de Sherlock Holmes.'),
    ('Ken Follett',             'Autor de thrillers históricos de gran escala.'),
    ('Donna Tartt',             'Autora de El jilguero, ganadora del Pulitzer.'),
    ('Frank Herbert',           'Creador de la saga Dune.'),
    ('Cormac McCarthy',         'Autor de La carretera y No Country for Old Men.'),
    ('Aldous Huxley',           'Autor de Un mundo feliz.'),
    ('Andy Weir',               'Autor de The Martian y Project Hail Mary.'),
    ('Yuval Noah Harari',       'Historiador y autor de Sapiens.');
    PRINT 'Autores insertados.';
END
GO

-- ============================================================
--  DATOS  -  Libros
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM Book)
BEGIN
    -- Variables de apoyo
    DECLARE @fanId  INT = (SELECT GenreId FROM Genre WHERE GenreName = 'Fantasía');
    DECLARE @scfId  INT = (SELECT GenreId FROM Genre WHERE GenreName = 'Ciencia Ficción');
    DECLARE @litId  INT = (SELECT GenreId FROM Genre WHERE GenreName = 'Literatura');
    DECLARE @misId  INT = (SELECT GenreId FROM Genre WHERE GenreName = 'Misterio');
    DECLARE @hisId  INT = (SELECT GenreId FROM Genre WHERE GenreName = 'Historia');
    DECLARE @nofId  INT = (SELECT GenreId FROM Genre WHERE GenreName = 'No Ficción');
    DECLARE @romId  INT = (SELECT GenreId FROM Genre WHERE GenreName = 'Romance');

    DECLARE @esp    INT = (SELECT LanguageId FROM Language WHERE LangName = 'Español');
    DECLARE @eng    INT = (SELECT LanguageId FROM Language WHERE LangName = 'Inglés');

    DECLARE @pen    INT = (SELECT EditorialId FROM Editorial WHERE EditorialName = 'Penguin Random House');
    DECLARE @tor    INT = (SELECT EditorialId FROM Editorial WHERE EditorialName = 'Tor Books');
    DECLARE @alf    INT = (SELECT EditorialId FROM Editorial WHERE EditorialName = 'Alfaguara');
    DECLARE @sei    INT = (SELECT EditorialId FROM Editorial WHERE EditorialName = 'Seix Barral');
    DECLARE @ana    INT = (SELECT EditorialId FROM Editorial WHERE EditorialName = 'Anagrama');
    DECLARE @hcl    INT = (SELECT EditorialId FROM Editorial WHERE EditorialName = 'HarperCollins');
    DECLARE @sim    INT = (SELECT EditorialId FROM Editorial WHERE EditorialName = 'Simon & Schuster');
    DECLARE @blo    INT = (SELECT EditorialId FROM Editorial WHERE EditorialName = 'Bloomsbury');
    DECLARE @del    INT = (SELECT EditorialId FROM Editorial WHERE EditorialName = 'Del Rey');
    DECLARE @vin    INT = (SELECT EditorialId FROM Editorial WHERE EditorialName = 'Vintage');
    DECLARE @orb    INT = (SELECT EditorialId FROM Editorial WHERE EditorialName = 'Orbit');

    -- Author IDs
    DECLARE @ishi   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Kazuo Ishiguro');
    DECLARE @legu   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Ursula K. Le Guin');
    DECLARE @sand   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Brandon Sanderson');
    DECLARE @clar   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Susanna Clarke');
    DECLARE @cham   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Becky Chambers');
    DECLARE @minj   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Min Jin Lee');
    DECLARE @ever   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Percival Everett');
    DECLARE @garc   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Gabriel García Márquez');
    DECLARE @alle   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Isabel Allende');
    DECLARE @borg   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Jorge Luis Borges');
    DECLARE @varl   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Mario Vargas Llosa');
    DECLARE @cort   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Julio Cortázar');
    DECLARE @mura   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Haruki Murakami');
    DECLARE @morr   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Toni Morrison');
    DECLARE @whit   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Colson Whitehead');
    DECLARE @smit   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Zadie Smith');
    DECLARE @adic   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Chimamanda Ngozi Adichie');
    DECLARE @jemi   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'N.K. Jemisin');
    DECLARE @roth   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Patrick Rothfuss');
    DECLARE @mart   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'George R.R. Martin');
    DECLARE @gaim   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Neil Gaiman');
    DECLARE @chri   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Agatha Christie');
    DECLARE @doyl   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Arthur Conan Doyle');
    DECLARE @foll   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Ken Follett');
    DECLARE @tart   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Donna Tartt');
    DECLARE @herb   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Frank Herbert');
    DECLARE @mcca   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Cormac McCarthy');
    DECLARE @huxl   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Aldous Huxley');
    DECLARE @weir   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Andy Weir');
    DECLARE @hara   INT = (SELECT AuthorId FROM Author WHERE AuthorName = 'Yuval Noah Harari');

    INSERT INTO Book (BookName, Description, Pages, GenreId, AuthorId, EditorialId, LanguageId, ISBN, PublishingDate, Cover) VALUES
    ('Klara and the Sun',
     'Una inteligencia artificial observa el mundo desde la vitrina de una tienda mientras espera ser elegida.',
     307, @scfId, @ishi, @pen, @eng, '9780593318171', '2021-01-01',
     'https://covers.openlibrary.org/b/isbn/9780593318171-L.jpg'),

    ('The Dispossessed',
     'Un físico viaja entre dos mundos gemelos —uno capitalista, uno anarquista— en busca de la verdad.',
     387, @scfId, @legu, @tor, @eng, '9780060512484', '1974-01-01',
     'https://covers.openlibrary.org/b/isbn/9780060512484-L.jpg'),

    ('The Way of Kings',
     'En un mundo azotado por tormentas, un esclavo, un guerrero y una académica descubren que una guerra antigua está a punto de regresar.',
     1007, @fanId, @sand, @tor, @eng, '9780765326379', '2010-01-01',
     'https://covers.openlibrary.org/b/isbn/9780765326379-L.jpg'),

    ('Piranesi',
     'Un hombre vive en una casa con pasillos infinitos, estatuas y mareas misteriosas, sin saber quién es realmente.',
     272, @misId, @clar, @pen, @eng, '9781635575637', '2020-01-01',
     'https://covers.openlibrary.org/b/isbn/9781635575637-L.jpg'),

    ('A Psalm for the Wild-Built',
     'Un monje y un robot viajan juntos reflexionando sobre el propósito humano.',
     160, @scfId, @cham, @tor, @eng, '9781250798916', '2021-01-01',
     'https://covers.openlibrary.org/b/isbn/9781250798916-L.jpg'),

    ('Pachinko',
     'Saga épica de cuatro generaciones de una familia coreana que emigra a Japón a lo largo del siglo XX.',
     485, @litId, @minj, @pen, @eng, '9781455563807', '2017-01-01',
     'https://covers.openlibrary.org/b/isbn/9781455563807-L.jpg'),

    ('James',
     'Reimaginación radical de Huckleberry Finn narrada desde la perspectiva del esclavo Jim.',
     303, @litId, @ever, @pen, @eng, '9780385550406', '2024-01-01',
     'https://covers.openlibrary.org/b/isbn/9780385550406-L.jpg'),

    ('Cien años de soledad',
     'La saga de la familia Buendía a lo largo de cien años en el pueblo mítico de Macondo, obra cumbre del realismo mágico.',
     417, @litId, @garc, @alf, @esp, '9780060883287', '1967-01-01',
     'https://covers.openlibrary.org/b/isbn/9780060883287-L.jpg'),

    ('El amor en los tiempos del cólera',
     'Una historia de amor que dura más de cincuenta años, ambientada en el Caribe colombiano.',
     348, @romId, @garc, @alf, @esp, '9780140157239', '1985-01-01',
     'https://covers.openlibrary.org/b/isbn/9780140157239-L.jpg'),

    ('La casa de los espíritus',
     'Cuatro generaciones de la familia Trueba en Chile, narradas con magia, política y amor.',
     432, @litId, @alle, @sei, @esp, '9780553383805', '1982-01-01',
     'https://covers.openlibrary.org/b/isbn/9780553383805-L.jpg'),

    ('Ficciones',
     'Colección de cuentos que exploran laberintos, bibliotecas infinitas y mundos paralelos.',
     192, @litId, @borg, @ana, @esp, '9780802130303', '1944-01-01',
     'https://covers.openlibrary.org/b/isbn/9780802130303-L.jpg'),

    ('El Aleph',
     'Un punto del espacio que contiene todos los puntos; cuentos sobre el infinito y la identidad.',
     224, @litId, @borg, @ana, @esp, '9789500804684', '1949-01-01',
     'https://covers.openlibrary.org/b/isbn/9789500804684-L.jpg'),

    ('La ciudad y los perros',
     'La vida brutal y jerárquica en un colegio militar de Lima revela las contradicciones de la sociedad peruana.',
     384, @litId, @varl, @alf, @esp, '9786070738128', '1963-01-01',
     'https://covers.openlibrary.org/b/isbn/9786070738128-L.jpg'),

    ('Rayuela',
     'Una novela que puede leerse en varios órdenes, siguiendo a Horacio Oliveira en París y Buenos Aires.',
     560, @litId, @cort, @ana, @esp, '9788437604572', '1963-01-01',
     'https://covers.openlibrary.org/b/isbn/9788437604572-L.jpg'),

    ('Norwegian Wood',
     'Una historia de amor melancólica en el Tokio de los años 60, marcada por la pérdida y la nostalgia.',
     296, @romId, @mura, @vin, @eng, '9780375704024', '1987-01-01',
     'https://covers.openlibrary.org/b/isbn/9780375704024-L.jpg'),

    ('Kafka on the Shore',
     'Dos historias paralelas se entrelazan: un adolescente que huye de casa y un anciano que puede hablar con gatos.',
     467, @litId, @mura, @vin, @eng, '9781400079278', '2002-01-01',
     'https://covers.openlibrary.org/b/isbn/9781400079278-L.jpg'),

    ('Killing Commendatore',
     'Un retratista se instala en la montaña y descubre un cuadro oculto que abre una grieta en la realidad.',
     681, @litId, @mura, @vin, @eng, '9780525520047', '2017-01-01',
     'https://covers.openlibrary.org/b/isbn/9780525520047-L.jpg'),

    ('Beloved',
     'Una mujer esclavizada es perseguida por el fantasma de su hija muerta en el Ohio de la posguerra civil.',
     321, @litId, @morr, @vin, @eng, '9781400033416', '1987-01-01',
     'https://covers.openlibrary.org/b/isbn/9781400033416-L.jpg'),

    ('Song of Solomon',
     'Macon Dead III recorre el sur de los Estados Unidos en busca de sus raíces familiares y su propia identidad.',
     337, @litId, @morr, @vin, @eng, '9781400033423', '1977-01-01',
     'https://covers.openlibrary.org/b/isbn/9781400033423-L.jpg'),

    ('The Underground Railroad',
     'Una joven esclava huye de Georgia usando un ferrocarril subterráneo literal en una América alternativa.',
     306, @hisId, @whit, @pen, @eng, '9780385537025', '2016-01-01',
     'https://covers.openlibrary.org/b/isbn/9780385537025-L.jpg'),

    ('White Teeth',
     'Dos familias navegan la identidad, la historia y la modernidad en el Londres multicultural.',
     448, @litId, @smit, @vin, @eng, '9780375703867', '2000-01-01',
     'https://covers.openlibrary.org/b/isbn/9780375703867-L.jpg'),

    ('Americanah',
     'Una mujer nigeriana emigra a Estados Unidos y descubre la complejidad de la raza, la identidad y el amor.',
     477, @litId, @adic, @vin, @eng, '9780307455925', '2013-01-01',
     'https://covers.openlibrary.org/b/isbn/9780307455925-L.jpg'),

    ('The Fifth Season',
     'En un continente devastado por catástrofes sísmicas, quienes pueden controlar la tierra son temidos y esclavizados.',
     468, @scfId, @jemi, @orb, @eng, '9780316229296', '2015-01-01',
     'https://covers.openlibrary.org/b/isbn/9780316229296-L.jpg'),

    ('The Name of the Wind',
     'Kvothe, el mago más legendario de su tiempo, narra su propia historia en una posada al fin del mundo.',
     662, @fanId, @roth, @del, @eng, '9780756404741', '2007-01-01',
     'https://covers.openlibrary.org/b/isbn/9780756404741-L.jpg'),

    ('A Game of Thrones',
     'Las grandes casas de Poniente compiten por el Trono de Hierro en una lucha que amenaza con destruirlo todo.',
     835, @fanId, @mart, @del, @eng, '9780553573404', '1996-01-01',
     'https://covers.openlibrary.org/b/isbn/9780553573404-L.jpg'),

    ('A Storm of Swords',
     'Las guerras del Trono de Hierro alcanzan su punto de mayor brutalidad con traiciones y batallas épicas.',
     1177, @fanId, @mart, @del, @eng, '9780553579901', '2000-01-01',
     'https://covers.openlibrary.org/b/isbn/9780553579901-L.jpg'),

    ('American Gods',
     'Un ex convicto se une a un dios nórdico en un viaje por la América profunda donde los viejos dioses luchan contra los nuevos.',
     541, @fanId, @gaim, @hcl, @eng, '9780060558123', '2001-01-01',
     'https://covers.openlibrary.org/b/isbn/9780060558123-L.jpg'),

    ('Good Omens',
     'Un ángel y un demonio se alían para evitar el Apocalipsis porque ambos se han encariñado demasiado con la humanidad.',
     383, @fanId, @gaim, @hcl, @eng, '9780380789023', '1990-01-01',
     'https://covers.openlibrary.org/b/isbn/9780380789023-L.jpg'),

    ('Murder on the Orient Express',
     'Hércules Poirot queda atrapado en el Orient Express con un cadáver y doce sospechosos.',
     256, @misId, @chri, @hcl, @eng, '9780062693662', '1934-01-01',
     'https://covers.openlibrary.org/b/isbn/9780062693662-L.jpg'),

    ('And Then There Were None',
     'Diez desconocidos son invitados a una isla aislada donde comienzan a morir uno a uno.',
     264, @misId, @chri, @sim, @eng, '9780312330873', '1939-01-01',
     'https://covers.openlibrary.org/b/isbn/9780312330873-L.jpg'),

    ('The Hound of the Baskervilles',
     'Sherlock Holmes investiga la maldición que acecha a la familia Baskerville en los páramos de Devonshire.',
     248, @misId, @doyl, @pen, @eng, '9780307474278', '1902-01-01',
     'https://covers.openlibrary.org/b/isbn/9780307474278-L.jpg'),

    ('The Pillars of the Earth',
     'La construcción de una catedral en la Inglaterra medieval sirve de telón de fondo para una saga de amor, poder y fe.',
     973, @hisId, @foll, @pen, @eng, '9780451166890', '1989-01-01',
     'https://covers.openlibrary.org/b/isbn/9780451166890-L.jpg'),

    ('The Secret History',
     'Un grupo de estudiantes de clásicas en Vermont encubren un asesinato que ellos mismos cometieron.',
     559, @misId, @tart, @vin, @eng, '9781400031702', '1992-01-01',
     'https://covers.openlibrary.org/b/isbn/9781400031702-L.jpg'),

    ('The Goldfinch',
     'Un niño sobrevive a un atentado en un museo de Nueva York y se lleva consigo un pequeño cuadro que marcará su vida.',
     771, @litId, @tart, @pen, @eng, '9780316055437', '2013-01-01',
     'https://covers.openlibrary.org/b/isbn/9780316055437-L.jpg'),

    ('Dune',
     'En el desértico planeta Arrakis, único origen de la especia más valiosa del universo, Paul Atreides descubre su destino.',
     688, @scfId, @herb, @del, @eng, '9780441013593', '1965-01-01',
     'https://covers.openlibrary.org/b/isbn/9780441013593-L.jpg'),

    ('Dune Messiah',
     'Paul Atreides, convertido en emperador del universo, enfrenta las consecuencias de su propia leyenda.',
     368, @scfId, @herb, @del, @eng, '9780441013597', '1969-01-01',
     'https://covers.openlibrary.org/b/isbn/9780441013597-L.jpg'),

    ('The Road',
     'Un padre y su hijo atraviesan una América devastada por el apocalipsis, buscando sobrevivir y preservar la bondad.',
     287, @litId, @mcca, @vin, @eng, '9780307387899', '2006-01-01',
     'https://covers.openlibrary.org/b/isbn/9780307387899-L.jpg'),

    ('Brave New World',
     'Una distopía donde la humanidad ha sido condicionada para la felicidad perfecta al precio de la libertad y el arte.',
     311, @scfId, @huxl, @hcl, @eng, '9780060850524', '1932-01-01',
     'https://covers.openlibrary.org/b/isbn/9780060850524-L.jpg'),

    ('Mistborn: The Final Empire',
     'Una ladrona y un grupo de rebeldes planean derrocar al Lord Legislador inmortal usando magia que requiere ingerir metales.',
     541, @fanId, @sand, @tor, @eng, '9780765311788', '2006-01-01',
     'https://covers.openlibrary.org/b/isbn/9780765311788-L.jpg'),

    ('Words of Radiance',
     'Segundo volumen del Archivo de las Tormentas: los secretos de los Caballeros Radiantes empiezan a revelarse.',
     1087, @fanId, @sand, @tor, @eng, '9780765326362', '2014-01-01',
     'https://covers.openlibrary.org/b/isbn/9780765326362-L.jpg'),

    ('The Remains of the Day',
     'Un mayordomo inglés recorre el país y reflexiona sobre el deber, la represión emocional y los errores del pasado.',
     245, @litId, @ishi, @vin, @eng, '9780679731726', '1989-01-01',
     'https://covers.openlibrary.org/b/isbn/9780679731726-L.jpg'),

    ('Never Let Me Go',
     'Tres amigos criados en un internado idílico descubren poco a poco la verdad oscura sobre su existencia.',
     288, @scfId, @ishi, @vin, @eng, '9781400078776', '2005-01-01',
     'https://covers.openlibrary.org/b/isbn/9781400078776-L.jpg'),

    ('The Left Hand of Darkness',
     'Un enviado humano llega a un planeta donde los habitantes no tienen género fijo, y debe entender una cultura radicalmente diferente.',
     304, @scfId, @legu, @del, @eng, '9780441478125', '1969-01-01',
     'https://covers.openlibrary.org/b/isbn/9780441478125-L.jpg'),

    ('A Wizard of Earthsea',
     'Un joven mago comete un error que libera una sombra oscura en el mundo y debe perseguirla hasta los confines del mar.',
     183, @fanId, @legu, @del, @eng, '9780553383041', '1968-01-01',
     'https://covers.openlibrary.org/b/isbn/9780553383041-L.jpg'),

    ('Jonathan Strange & Mr Norrell',
     'Dos magos resucitan la magia en la Inglaterra del siglo XIX, pero sus métodos y ambiciones chocan irreconciliablemente.',
     782, @fanId, @clar, @blo, @eng, '9781582344164', '2004-01-01',
     'https://covers.openlibrary.org/b/isbn/9781582344164-L.jpg'),

    ('The Martian',
     'Un astronauta queda abandonado en Marte y debe usar la ciencia y el ingenio para sobrevivir hasta que llegue el rescate.',
     369, @scfId, @weir, @del, @eng, '9780553418026', '2011-01-01',
     'https://covers.openlibrary.org/b/isbn/9780553418026-L.jpg'),

    ('Project Hail Mary',
     'Un científico despierta solo en una nave espacial sin recordar su misión: salvar a la humanidad de la extinción.',
     476, @scfId, @weir, @del, @eng, '9780593135204', '2021-01-01',
     'https://covers.openlibrary.org/b/isbn/9780593135204-L.jpg'),

    ('Sapiens',
     'Un recorrido provocador por la historia de la humanidad, desde el Homo sapiens hasta el mundo globalizado actual.',
     443, @nofId, @hara, @hcl, @eng, '9780062316097', '2011-01-01',
     'https://covers.openlibrary.org/b/isbn/9780062316097-L.jpg'),

    ('A Desolation Called Peace',
     'Una flota espacial de la humanidad encuentra una señal de vida alienígena y debe decidir qué hacer con ella.',
     359, @scfId, @cham, @tor, @eng, '9781250236159', '2021-01-01',
     'https://covers.openlibrary.org/b/isbn/9781250236159-L.jpg');

    PRINT 'Libros insertados.';
END
GO

-- ============================================================
--  DATOS  -  Usuarios
--
--  *** IMPORTANTE ***
--  Los hashes de contraseña son BCrypt (cost 11).
--  La app los genera automáticamente al arrancar con BD vacía.
--
--  Si prefieres insertarlos aquí, reemplaza cada valor
--  'GENERAR_HASH_...' con el hash real.
--  Ver sección "CÓMO GENERAR LOS HASHES" al final del script.
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM [User])
BEGIN
    INSERT INTO [User] (Username, Name, Lastname, Email, UserType, PasswordHash, CreatedAt) VALUES
    ('admin',       'Administrador', 'LitSurf',   'admin@litsurf.com',     'Admin', 'GENERAR_HASH_Admin1234!', GETDATE()),
    ('sofia_m',     'Sofía',      'Martínez',  'sofia@litsurf.com',      'User',  'GENERAR_HASH_User1234!',  GETDATE()),
    ('diego_r',     'Diego',      'Ramírez',   'diego@litsurf.com',      'User',  'GENERAR_HASH_User1234!',  GETDATE()),
    ('lucia_g',     'Lucía',      'González',  'lucia@litsurf.com',      'User',  'GENERAR_HASH_User1234!',  GETDATE()),
    ('carlos_v',    'Carlos',     'Vega',      'carlos@litsurf.com',     'User',  'GENERAR_HASH_User1234!',  GETDATE()),
    ('maria_p',     'María',      'Pérez',     'maria@litsurf.com',      'User',  'GENERAR_HASH_User1234!',  GETDATE()),
    ('ana_l',       'Ana',        'López',     'ana@litsurf.com',        'User',  'GENERAR_HASH_User1234!',  GETDATE()),
    ('pedro_m',     'Pedro',      'Morales',   'pedro@litsurf.com',      'User',  'GENERAR_HASH_User1234!',  GETDATE()),
    ('valentina_c', 'Valentina',  'Castro',    'valentina@litsurf.com',  'User',  'GENERAR_HASH_User1234!',  GETDATE()),
    ('roberto_s',   'Roberto',    'Sánchez',   'roberto@litsurf.com',    'User',  'GENERAR_HASH_User1234!',  GETDATE());

    PRINT 'Usuarios insertados (contraseñas pendientes de hash — ver nota).';
END
GO

-- ============================================================
--  DATOS  -  Libreros por usuario
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM Shelf)
BEGIN
    INSERT INTO Shelf (ShelfName, UserId, CreatedAt)
    SELECT s.ShelfName, u.UserId, GETDATE()
    FROM (VALUES
        ('sofia_m',     'Leyendo ahora'),
        ('sofia_m',     'Leídos'),
        ('sofia_m',     'Por leer'),
        ('sofia_m',     'Favoritos'),
        ('diego_r',     'Mi lista'),
        ('diego_r',     'Terminados'),
        ('diego_r',     'Pendientes'),
        ('lucia_g',     'En progreso'),
        ('lucia_g',     'Lista de deseos'),
        ('carlos_v',    'Leyendo'),
        ('carlos_v',    'Completados'),
        ('maria_p',     'En curso'),
        ('maria_p',     'Favoritos'),
        ('ana_l',       'Mis lecturas'),
        ('ana_l',       'Ya leí'),
        ('pedro_m',     'Lista'),
        ('pedro_m',     'Terminados'),
        ('valentina_c', 'Leyendo'),
        ('valentina_c', 'Leídos'),
        ('valentina_c', 'Wishlist'),
        ('roberto_s',   'Por leer'),
        ('roberto_s',   'Completados')
    ) AS s(Username, ShelfName)
    JOIN [User] u ON u.Username = s.Username;

    PRINT 'Libreros insertados.';
END
GO

-- ============================================================
--  DATOS  -  UserBooks (libros en progreso)
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM UserBook)
BEGIN
    INSERT INTO UserBook (UserId, BookId, Status, Progress, StartDate, FinishDate, LastUpdated)
    SELECT u.UserId, b.BookId, ub.Status, ub.Progress,
           DATEADD(DAY, -(ub.DaysAgo+5), GETDATE()),
           CASE WHEN ub.Status = 'completed' THEN DATEADD(DAY, -ub.DaysAgo, GETDATE()) ELSE NULL END,
           DATEADD(DAY, -ub.DaysAgo, GETDATE())
    FROM (VALUES
        ('sofia_m',     'Klara and the Sun',           'reading',   65,  5),
        ('sofia_m',     'Piranesi',                    'completed', 100, 15),
        ('sofia_m',     'Pachinko',                    'completed', 100, 40),
        ('sofia_m',     'Norwegian Wood',              'reading',   30,  2),
        ('diego_r',     'The Way of Kings',            'reading',   45,  10),
        ('diego_r',     'Dune',                        'completed', 100, 20),
        ('diego_r',     'A Game of Thrones',           'reading',   70,  7),
        ('lucia_g',     'Cien años de soledad',        'completed', 100, 30),
        ('lucia_g',     'Ficciones',                   'reading',   55,  4),
        ('carlos_v',    'Brave New World',             'completed', 100, 25),
        ('carlos_v',    'The Martian',                 'reading',   80,  3),
        ('maria_p',     'Beloved',                     'completed', 100, 50),
        ('maria_p',     'Murder on the Orient Express','reading',   40,  6),
        ('ana_l',       'La casa de los espíritus',    'completed', 100, 35),
        ('ana_l',       'Rayuela',                     'reading',   25,  8),
        ('pedro_m',     'The Name of the Wind',        'reading',   60,  12),
        ('pedro_m',     'Mistborn: The Final Empire',  'completed', 100, 45),
        ('valentina_c', 'Sapiens',                     'reading',   50,  9),
        ('valentina_c', 'Never Let Me Go',             'completed', 100, 22),
        ('valentina_c', 'The Road',                    'reading',   35,  5),
        ('roberto_s',   'American Gods',               'reading',   75,  4),
        ('roberto_s',   'Good Omens',                  'completed', 100, 18)
    ) AS ub(Username, BookName, Status, Progress, DaysAgo)
    JOIN [User] u ON u.Username = ub.Username
    JOIN Book   b ON b.BookName  = ub.BookName;

    PRINT 'UserBooks insertados.';
END
GO

-- ============================================================
--  DATOS  -  Reseñas
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM Review)
BEGIN
    INSERT INTO Review (UserId, BookId, ReviewTitle, Comment, Rating, ReviewDate)
    SELECT u.UserId, b.BookId, r.ReviewTitle, r.Comment, r.Rating,
           DATEADD(DAY, -r.DaysAgo, GETDATE())
    FROM (VALUES
        ('sofia_m',     'Piranesi',
         'Una novela que te envuelve completamente',
         'La narrativa es única y el mundo que construye Clarke es fascinante. Imposible dejarla.', 5, 14),
        ('sofia_m',     'Klara and the Sun',
         'Ishiguro lo hace de nuevo',
         'Una historia sobre la humanidad contada desde afuera. Profunda y emotiva.', 5, 3),
        ('sofia_m',     'Pachinko',
         'Una saga imprescindible',
         'Leer Pachinko fue una experiencia transformadora. La historia abarca décadas con una precisión emocional asombrosa.', 5, 38),
        ('diego_r',     'Dune',
         'El rey de la ciencia ficción',
         'Herbert construyó un universo tan denso y coherente que ninguna otra obra de SF ha logrado igualar.', 5, 19),
        ('diego_r',     'The Way of Kings',
         'Fantasía épica en su máxima expresión',
         'Sanderson es un maestro del worldbuilding. El sistema de magia es brillante.', 5, 9),
        ('lucia_g',     'Cien años de soledad',
         'El mejor libro que he leído en mi vida',
         'García Márquez creó algo que trasciende la literatura. Macondo es tan real como cualquier ciudad del mundo.', 5, 28),
        ('lucia_g',     'Ficciones',
         'Borges es otro nivel',
         'Cada cuento es un universo en sí mismo. La Biblioteca de Babel me hizo repensar la realidad.', 5, 3),
        ('carlos_v',    'Brave New World',
         'Distopía que se vuelve más relevante cada año',
         'Huxley predijo el futuro con una precisión inquietante.', 5, 24),
        ('carlos_v',    'The Martian',
         'Ciencia ficción accesible y emocionante',
         'Weir logra que la ciencia sea emocionante y humana. Mark Watney es un personaje increíblemente carismático.', 4, 2),
        ('maria_p',     'Beloved',
         'Devastadora y hermosa a la vez',
         'Morrison escribe con una intensidad que pocas veces he encontrado. La historia de Sethe es imposible de olvidar.', 5, 48),
        ('maria_p',     'Murder on the Orient Express',
         'Christie en su mejor momento',
         'El giro final es uno de los más satisfactorios de la literatura de misterio.', 5, 5),
        ('ana_l',       'La casa de los espíritus',
         'Allende como heredera del realismo mágico',
         'Una novela poderosa que combina historia política con magia familiar.', 5, 33),
        ('ana_l',       'Rayuela',
         'Un desafío que vale cada página',
         'Cortázar rompe todas las convenciones narrativas de forma brillante.', 4, 7),
        ('pedro_m',     'Mistborn: The Final Empire',
         'Sistema de magia más original que he visto',
         'La alomancia es un sistema de magia tan elegante y bien pensado que cambia el estándar del género.', 5, 43),
        ('pedro_m',     'The Name of the Wind',
         'Kvothe es un personaje fascinante',
         'Rothfuss escribe con una prosa poética que pocos autores de fantasía pueden igualar.', 5, 11),
        ('valentina_c', 'Sapiens',
         'Cambia cómo ves el mundo',
         'Harari tiene el don de hacer accesibles ideas enormemente complejas.', 5, 8),
        ('valentina_c', 'Never Let Me Go',
         'Me partió el corazón',
         'Ishiguro construye la tragedia con tanta delicadeza que cuando llega el golpe final no tienes defensas.', 5, 21),
        ('roberto_s',   'Good Omens',
         'La comedia del fin del mundo',
         'Gaiman y Pratchett crean algo que es a la vez hilarante y profundamente humano.', 5, 17),
        ('roberto_s',   'American Gods',
         'La América que no ves',
         'Gaiman usa la mitología para hacer un retrato oscuro y brillante de los Estados Unidos.', 4, 3),
        ('sofia_m',     'Norwegian Wood',
         'Murakami y la melancolía perfecta',
         'Una novela de una tristeza hermosa. Murakami captura la pérdida y el primer amor con una precisión que duele.', 4, 1)
    ) AS r(Username, BookName, ReviewTitle, Comment, Rating, DaysAgo)
    JOIN [User] u ON u.Username = r.Username
    JOIN Book   b ON b.BookName  = r.BookName;

    PRINT 'Reseñas insertadas.';
END
GO

-- ============================================================
--  DATOS  -  Actividades (feed de comunidad)
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM Activity)
BEGIN
    INSERT INTO Activity (UserId, BookId, ActionType, ActionDate)
    SELECT u.UserId, b.BookId, a.ActionType, DATEADD(HOUR, -a.HoursAgo, GETDATE())
    FROM (VALUES
        ('sofia_m',     'Norwegian Wood',             'empezo',  2),
        ('roberto_s',   'American Gods',              'agrego',  4),
        ('carlos_v',    'The Martian',                'empezo',  6),
        ('valentina_c', 'The Road',                   'empezo',  8),
        ('sofia_m',     'Klara and the Sun',          'resena',  10),
        ('roberto_s',   'Good Omens',                 'resena',  12),
        ('valentina_c', 'Sapiens',                    'empezo',  15),
        ('pedro_m',     'The Name of the Wind',       'empezo',  18),
        ('ana_l',       'Rayuela',                    'empezo',  22),
        ('roberto_s',   'Good Omens',                 'termino', 28),
        ('valentina_c', 'Never Let Me Go',            'resena',  32),
        ('maria_p',     'Murder on the Orient Express','empezo', 36),
        ('carlos_v',    'Brave New World',            'resena',  42),
        ('ana_l',       'La casa de los espíritus',   'resena',  50),
        ('lucia_g',     'Ficciones',                  'empezo',  55),
        ('pedro_m',     'Mistborn: The Final Empire', 'resena',  60),
        ('diego_r',     'A Game of Thrones',          'empezo',  70),
        ('sofia_m',     'Pachinko',                   'resena',  72),
        ('lucia_g',     'Cien años de soledad',       'resena',  80),
        ('diego_r',     'Dune',                       'resena',  90),
        ('maria_p',     'Beloved',                    'resena',  100),
        ('sofia_m',     'Pachinko',                   'termino', 120),
        ('diego_r',     'Dune',                       'termino', 130),
        ('lucia_g',     'Cien años de soledad',       'termino', 140),
        ('carlos_v',    'Brave New World',            'termino', 150),
        ('maria_p',     'Beloved',                    'termino', 180),
        ('ana_l',       'La casa de los espíritus',   'termino', 200),
        ('pedro_m',     'Mistborn: The Final Empire', 'termino', 220),
        ('valentina_c', 'Never Let Me Go',            'termino', 240),
        ('roberto_s',   'Good Omens',                 'agrego',  260)
    ) AS a(Username, BookName, ActionType, HoursAgo)
    JOIN [User] u ON u.Username = a.Username
    JOIN Book   b ON b.BookName  = a.BookName;

    PRINT 'Actividades insertadas.';
END
GO

PRINT '=== LitSurf: base de datos lista ===';
GO

-- ============================================================
--  CÓMO GENERAR LOS HASHES DE CONTRASEÑA
--  (necesario para que los usuarios puedan iniciar sesión)
-- ============================================================
--
--  OPCIÓN A — Dejar que la app lo haga (recomendada):
--    1. Ejecuta este script SIN el bloque INSERT de [User]
--       (coméntalo o bórralo).
--    2. Despliega la app apuntando a esta BD.
--    3. Al arrancar, el seeder detecta [User] vacío y crea
--       los usuarios con hashes BCrypt correctos.
--
--  OPCIÓN B — Generar hashes en PowerShell (Windows):
--    Descarga BCrypt.Net-Next desde NuGet, luego:
--
--      $dll = "C:\ruta\BCrypt.Net-Next.dll"
--      Add-Type -Path $dll
--      [BCrypt.Net.BCrypt]::HashPassword("User1234!")
--      [BCrypt.Net.BCrypt]::HashPassword("Admin1234!")
--
--    Copia los resultados y reemplaza los valores
--    'GENERAR_HASH_...' en el INSERT de [User].
--
--  OPCIÓN C — Generador online (solo para entornos de desarrollo):
--    https://bcrypt-generator.com  (cost rounds: 11)
-- ============================================================
