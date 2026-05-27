# LitSurf — Reporte de Proyecto
## Aplicación Web de Gestión y Comunidad de Lectura

---

## 1. Descripción General

**LitSurf** es una aplicación web de gestión y comunidad de lectura desarrollada con ASP.NET Core 8 MVC. Permite a los usuarios llevar un registro personal de sus lecturas, escribir reseñas, organizar libros en libreros personalizados y ver la actividad de la comunidad en tiempo real. El sistema incluye un módulo de administración completo para gestionar el catálogo de libros, autores, géneros y usuarios.

---

## 2. Objetivos del Proyecto

- Desarrollar una plataforma web funcional de seguimiento de lectura con autenticación de usuarios.
- Implementar un sistema de reseñas y valoraciones de libros con retroalimentación comunitaria.
- Construir un módulo de administración completo con gestión de catálogo mediante búsqueda por ISBN usando API externa.
- Desplegar la aplicación en infraestructura de nube (AWS EC2) con IIS y SQL Server.

---

## 3. Tecnologías Utilizadas

| Categoría | Tecnología | Versión |
|---|---|---|
| Framework backend | ASP.NET Core MVC | 8.0 |
| Lenguaje | C# | 12 |
| ORM | Entity Framework Core | 8.0.25 |
| Base de datos | Microsoft SQL Server | 2019+ |
| Autenticación | Sesiones HTTP + BCrypt.Net-Next | 4.1.0 |
| API externa | Open Library API | REST/JSON |
| Frontend | Razor Views (.cshtml) + CSS + JavaScript | — |
| Servidor web | IIS (Internet Information Services) | — |
| Infraestructura | AWS EC2 (Windows Server) | IaaS |
| Control de versiones | Git / GitHub | — |

---

## 4. Arquitectura del Sistema

El proyecto sigue el patrón **MVC (Model-View-Controller)** con una capa de servicios adicional:

```
ProyectoAplicacionWeb/
├── Controllers/         Lógica de negocio y enrutamiento HTTP
├── Models/
│   ├── LitSurf/         Entidades de dominio (EF Core)
│   └── DTO/             Objetos de transferencia de datos
├── Views/               Razor Views (.cshtml) por módulo
├── Services/            Capa de servicios con interfaces
├── Repositories/        Acceso a datos
├── Filters/             Filtros de autorización personalizados
├── Data/                Inicializador y seed de base de datos
└── wwwroot/             Archivos estáticos (CSS, JS, imágenes)
```

### Patrón de autorización

Se implementaron dos filtros de acción personalizados que verifican la sesión HTTP:

- **`[RequireLogin]`** — Exige que el usuario haya iniciado sesión.
- **`[RequireAdmin]`** — Exige que el usuario sea de tipo `Admin`.

La sesión almacena `UserId`, `Username` y `UserType` tras el login exitoso.

---

## 5. Modelo de Base de Datos

La base de datos **LitSurf** contiene 11 tablas relacionadas:

### Entidades principales

| Tabla | Descripción | Campos clave |
|---|---|---|
| `Book` | Catálogo de libros | BookId, BookName, ISBN, Description, Pages, Cover, PublishingDate |
| `Author` | Autores | AuthorId, AuthorName, Bio |
| `Genre` | Géneros literarios | GenreId, GenreName |
| `Language` | Idiomas | LanguageId, LangName |
| `Editorial` | Editoriales | EditorialId, EditorialName |
| `User` | Usuarios del sistema | UserId, Username, Email, UserType, PasswordHash |

### Entidades relacionales

| Tabla | Descripción |
|---|---|
| `UserBook` | Libro en progreso de un usuario — incluye Status y Progress (0-100%) |
| `Shelf` | Libreros personalizados por usuario |
| `ShelfBook` | Libros dentro de un librero |
| `Review` | Reseñas con calificación (1-5 estrellas) |
| `Activity` | Registro de acciones para el feed de comunidad |

### Diagrama de relaciones (simplificado)

```
User ─────────────── UserBook ──── Book ──── Author
 │                                  │ │        
 ├── Shelf ── ShelfBook ─────────────┘ ├── Genre
 │                                     ├── Editorial
 ├── Review ─────────────────────────── └── Language
 │
 └── Activity ── Book
```

---

## 6. Módulos y Funcionalidades

### 6.1 Autenticación y Perfil de Usuario

- Registro de nuevos usuarios con validación de email y username únicos.
- Login con hash de contraseña BCrypt (cost factor 11).
- Gestión de perfil: actualización de datos personales y cambio de contraseña.
- Cierre de sesión con limpieza de cookies de sesión.

### 6.2 Página de Inicio (Feed)

- Sección **"Leyendo actualmente"**: muestra los libros en progreso del usuario con barra de avance porcentual.
- Sección **"Actividad reciente"**: feed de la comunidad con las últimas acciones (empezó, terminó, reseñó, agregó).
- Sección **"Recomendados para ti"**: grid de libros del catálogo con botón de añadir al librero.

### 6.3 Exploración y Búsqueda

- **Explorar**: catálogo completo de libros con diseño de tarjetas navegables.
- **Búsqueda**: búsqueda por título, autor, género o ISBN con resultados en tiempo real.
- **Recomendaciones**: selección de libros destacados del catálogo.
- **Detalle de libro**: sinopsis, metadatos (páginas, editorial, idioma, fecha) y reseñas de la comunidad.

### 6.4 Sistema de Libreros

- Cada usuario puede crear libreros personalizados (ej. "Leyendo ahora", "Favoritos").
- Modal selector de librero disponible globalmente en todas las páginas al añadir un libro.
- Seguimiento de progreso por libro (porcentaje 0–100%).
- Los libros se pueden mover entre libreros o eliminar.

### 6.5 Sistema de Reseñas

- Escribir reseñas con título, comentario y calificación de 1 a 5 estrellas.
- Una reseña por usuario por libro (restricción en BD y aplicación).
- Las reseñas aparecen en la página de detalle del libro con promedio de calificación.

### 6.6 Feed de Comunidad

- Vista dedicada `/Comunidad` con todas las actividades de todos los usuarios.
- Filtros por tipo de acción: Todos / Terminaron / Empezaron / Reseñas / Agregaron.
- Filtrado instantáneo client-side sin recarga de página.

### 6.7 Panel de Administración

Acceso exclusivo para usuarios de tipo `Admin`:

- **Dashboard**: resumen de estadísticas del sistema.
- **Libros**: listado con filtros (texto, género, idioma), búsqueda por ISBN con API externa, creación con autocompletado.
- **Autores, Géneros, Idiomas, Editoriales**: CRUD completo.
- **Usuarios**: gestión de cuentas de usuario.
- **Actividades**: registro histórico de actividad.

---

## 7. Integración con API Externa — Open Library

Se implementó el servicio `OpenLibraryService` para consultar datos bibliográficos por ISBN:

**Endpoint consultado:**
```
https://openlibrary.org/api/books?bibkeys=ISBN:{isbn}&format=json&jscmd=data
```

**Flujo de uso en el panel admin:**

1. El administrador ingresa un ISBN en el panel de búsqueda.
2. Se realiza una petición AJAX a `/Books/LookupIsbn?isbn=...`.
3. Se muestra una tarjeta de preview con portada, título, autor y editorial.
4. Al seleccionar "Agregar", el endpoint `/Books/GetOrCreateFromIsbn` encuentra o crea el Autor y Editorial en la base de datos y retorna sus IDs.
5. El formulario de creación se autocompleta con todos los campos disponibles.

**Datos obtenidos:** Título, Autor, Editorial, Número de páginas, URL de portada, ISBN.

---

## 8. Seguridad

| Medida | Implementación |
|---|---|
| Contraseñas | Hash BCrypt (cost 11) — nunca se almacena texto plano |
| Autorización | Filtros `[RequireLogin]` y `[RequireAdmin]` en todos los controllers |
| CSRF | Anti-forgery tokens en todos los formularios POST |
| Inyección SQL | Consultas parametrizadas a través de Entity Framework Core |
| Sesiones | `HttpContext.Session` con clave de usuario validada en cada petición |

---

## 9. Datos de Prueba (Seed Data)

La aplicación incluye un inicializador automático (`DbInitializer`) que se ejecuta al arrancar si las tablas están vacías:

| Tabla | Cantidad |
|---|---|
| Géneros | 10 |
| Idiomas | 7 |
| Editoriales | 13 |
| Autores | 30 |
| Libros | 50 (con portadas desde OpenLibrary) |
| Usuarios demo | 10 |
| Reseñas | 20 |
| Actividades | 30 |

**Credenciales de acceso demo:**

| Usuario | Contraseña | Tipo |
|---|---|---|
| admin | Admin1234! | Administrador |
| sofia_m, diego_r, lucia_g... | User1234! | Usuario |

---

## 10. Despliegue en AWS (IaaS)

### 10.1 Modelo de servicio elegido

Se utilizó **IaaS (Infrastructure as a Service)** mediante una instancia **EC2 de AWS con Windows Server**. Este modelo fue elegido porque:

- Ofrece control total sobre el sistema operativo, el servidor web y la base de datos.
- Permite instalar y configurar IIS y SQL Server según los requerimientos del proyecto.
- Es compatible con el stack tecnológico (.NET 8 + IIS + SQL Server).

| Modelo | Descripción | Uso en LitSurf |
|---|---|---|
| **IaaS** | Máquina virtual gestionada por el usuario | ✅ EC2 + IIS + SQL Server |
| PaaS | Plataforma administrada (Elastic Beanstalk) | No utilizado |
| SaaS | Software listo para usar | No aplica |

### 10.2 Infraestructura utilizada

| Componente | Servicio / Software |
|---|---|
| Máquina virtual | AWS EC2 (Windows Server) |
| Servidor web | IIS (Internet Information Services) |
| Base de datos | Microsoft SQL Server (instalado en EC2) |
| Runtime | ASP.NET Core 8 Hosting Bundle |
| Acceso remoto | RDP (Remote Desktop Protocol) |

### 10.3 Pasos de publicación

**Paso 1 — Preparar el servidor EC2**

1. Instalar el **ASP.NET Core 8 Hosting Bundle** para que IIS pueda procesar la app.
2. Ejecutar `iisreset` para reiniciar IIS tras la instalación.
3. Abrir el puerto **80** (HTTP) en el Security Group de AWS EC2.

**Paso 2 — Publicar desde Visual Studio**

Configuración utilizada en el perfil de publicación:

| Parámetro | Valor |
|---|---|
| Configuration | Release |
| Framework de destino | net8.0 |
| Modo de implementación | Dependiente de marco de trabajo |
| Runtime de destino | win-x64 |
| Casillas adicionales | Ninguna marcada |

```
Clic derecho en proyecto → Publish → FolderProfile → Publish
```

**Paso 3 — Configurar la cadena de conexión**

Antes de copiar los archivos al servidor, editar `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "dbContext": "Server=localhost;Database=LitSurf;User Id=LitSurfApp;Password=****;TrustServerCertificate=True;"
  }
}
```

**Paso 4 — Copiar archivos al EC2**

Por RDP, copiar la carpeta publicada a:
```
C:\inetpub\wwwroot\LitSurf\
```

**Paso 5 — Configurar IIS**

1. Abrir IIS Manager → Sites → Add Website.
2. Apuntar el Physical Path a `C:\inetpub\wwwroot\LitSurf`.
3. Establecer el Application Pool en **.NET CLR: No Managed Code** (ASP.NET Core gestiona su propio proceso).
4. Otorgar permisos de lectura al Application Pool sobre la carpeta.

**Paso 6 — Inicialización de la base de datos**

Al acceder por primera vez a la app en el servidor, el `DbInitializer` ejecuta automáticamente:
- `EnsureCreatedAsync()`: crea todas las tablas si no existen.
- Seed data: puebla todas las tablas con los datos de prueba.

### 10.4 Diagrama de despliegue

```
[ Usuario / Navegador ]
         │  HTTP :80
         ▼
[ AWS EC2 — Windows Server ]
         │
    [ IIS + ASP.NET Core Module ]
         │
[ ProyectoAplicacionWeb.dll ]  ←  Hosting Bundle .NET 8
         │
[ SQL Server — Base de datos LitSurf ]
         │
    Tablas: Book, User, Review, Activity,
            Shelf, UserBook, ShelfBook...
```

---

## 11. Estructura de Carpetas del Proyecto

```
LitSurf_ProyectoAW/
├── ProyectoAplicacionWeb/
│   ├── Controllers/          17 controladores MVC
│   ├── Models/
│   │   ├── LitSurf/          11 entidades de dominio + DbContext
│   │   └── DTO/              12 DTOs para transferencia de datos
│   ├── Views/                75+ vistas Razor (.cshtml)
│   ├── Services/             7 servicios + 6 interfaces
│   ├── Filters/              RequireLogin, RequireAdmin
│   ├── Data/                 DbInitializer (seed automático)
│   ├── Repositories/         Repositorios de acceso a datos
│   └── wwwroot/
│       └── css/              estiloIndex, estiloComunidad,
│                             estiloAdmin, estiloProfile,
│                             estiloResenas, site.css
└── litsurf_setup.sql         Script manual de BD para servidor
```

---

## 12. Conclusiones

LitSurf es una aplicación web completa que integra las principales funcionalidades de una plataforma de lectura social. Durante su desarrollo se implementaron:

- **Arquitectura MVC en capas** con separación clara de responsabilidades.
- **Autenticación segura** mediante sesiones y hashing BCrypt sin dependencias de frameworks de identidad externos.
- **Integración con API REST externa** (Open Library) para enriquecer el catálogo de libros.
- **Diseño glassmorphism** consistente en todas las vistas con CSS personalizado.
- **Despliegue en nube IaaS** (AWS EC2) con IIS y SQL Server, demostrando el ciclo completo de publicación de una aplicación web .NET.

El modelo IaaS fue adecuado para el proyecto porque proporciona control total sobre la infraestructura, lo que facilitó la configuración personalizada de IIS, la conexión con SQL Server y la gestión directa del servidor. Para un entorno productivo de mayor escala, la migración a PaaS (AWS Elastic Beanstalk o Azure App Service) sería la siguiente evolución natural, reduciendo la carga de administración de infraestructura.

---

*Proyecto desarrollado con ASP.NET Core 8 MVC — Repositorio: github.com/makoo0837/LitSurf_ProyectoAW*
