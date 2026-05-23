# LitSurf

Aplicación web de seguimiento de lectura desarrollada en **ASP.NET Core 8 MVC**. Permite a los usuarios organizar sus libros en libreros personalizados, visualizar su actividad de lectura, descubrir nuevas recomendaciones y reseñar libros, todo bajo una interfaz con estética **Frutiger Aero**.Los administradores disponen de un panel de control con acceso completo a todos los módulos del sistema.

---

## Autor

**R P**  
Curso: Diseño de Aplicaciones Web  
Unidad 1 — Frontend
Unidad 2 - Backend
Unidad 3 -
Unidad 4 -
---

## Tecnologías utilizadas
 
| Área | Tecnología |
|------|-----------|
| Framework | ASP.NET Core 8 MVC — Razor Views |
| ORM | Entity Framework Core 8 (Database-First) |
| Base de datos | SQL Server |
| Autenticación | ISession / DistributedMemoryCache |
| Seguridad | BCrypt.Net-Next 4.1.0 (hashing de contraseñas) |
| API externa | Open Library REST API (HttpClient tipado) |
| UI | Bootstrap, Google Fonts (Nunito, Exo 2), Vanta.js |
 
---
 
## Funcionalidades
 
### Backend
- CRUD completo para 11 entidades: Usuarios, Libros, Autores, Géneros, Editoriales, Idiomas, Reseñas, Libreros, Libros en libreros, Libros de usuarios y Actividades
- DTOs con validaciones (Required, StringLength, Range, EmailAddress, Compare) y protección contra overposting
- Autenticación con sesiones, hashing BCrypt y filtros de autorización por rol (Admin / Usuario)
- Integración con **Open Library API**: búsqueda de libros por ISBN, previsualización e importación al catálogo
- Búsqueda de libros por título, autor o género
### Frontend
- Navbar dinámico según estado de sesión y rol
- Estética **Frutiger Aero**: glassmorphism, gradientes azules, botones con brillo interno
- Vistas: Login, Dashboard de admin, Inicio, Mis Libros, Recomendaciones, Explorar, Comunidad, Acceso denegado
---
 
## Estructura del proyecto
 
```
ProyectoAplicacionWeb/
├── Controllers/          ← 14 controladores (CRUD + Account + Admin + Search)
├── Filters/
│   ├── RequireLoginAttribute.cs
│   └── RequireAdminAttribute.cs
├── Models/
│   ├── LitSurf/          ← Modelos de dominio (EF scaffolding)
│   └── DTO/              ← 11 DTOs para transferencia y validación de datos
├── Services/
│   └── OpenLibraryService.cs
├── Views/                ← Vistas Razor por controlador
├── wwwroot/css/          ← CSS por vista (estilo Frutiger Aero)
├── Program.cs
└── appsettings.json
```
 
---
 
## Cómo ejecutar
 
1. Clonar el repositorio:
```bash
git clone https://github.com/makoo0837/LitSurf_ProyectoAW.git
```
 
2. Configurar la cadena de conexión en `appsettings.json`:
```json
"ConnectionStrings": {
  "dbContext": "Data Source=TU_SERVIDOR; Initial Catalog=LitSurf; User ID=usuario; Password=contraseña; TrustServerCertificate=True"
}
```
 
3. Abrir en **Visual Studio 2022+**, verificar target **.NET 8** y ejecutar con `Ctrl + F5`
> Para acceder al panel de administración se requiere un usuario con `UserType = "Admin"` en la base de datos.
 
---
 
## Estado actual
 
- [x] Base de datos con 11 tablas — Entity Framework Core Database-First
- [x] CRUD completo para todas las entidades
- [x] Autenticación con sesiones, BCrypt y control de acceso por rol
- [x] Integración con Open Library API
- [x] Panel de administración con métricas en tiempo real
- [x] Navbar dinámico según rol y sesión
- [x] Vistas principales (Inicio, Mis Libros, Recomendaciones, Explorar, Comunidad)
- [ ] Vista de Perfil de usuario
- [ ] Vista de Notificaciones
- [ ] Vistas públicas conectadas a datos reales de la BD
