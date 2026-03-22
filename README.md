# LitSurf

Aplicación web de seguimiento de lectura desarrollada en **ASP.NET Core 8 MVC**. Permite a los usuarios organizar sus libros en libreros personalizados, visualizar su actividad de lectura, descubrir nuevas recomendaciones y reseñar libros, todo bajo una interfaz con estética **Frutiger Aero**.

---

## Autor

**Regina Pérez**  
Curso: Diseño de Aplicaciones Web  
Unidad 1 — Avance de Proyecto
Unidad 2 - 

---

## Tecnologías utilizadas

- ASP.NET Core 8 MVC
- Razor Views (.cshtml)
- HTML5 / CSS3 / JavaScript
- Bootstrap (base)
- Google Fonts — Exo 2 y Nunito
- Vanta.js (efecto de fondo animado)

---

## Vistas implementadas

| Vista | Ruta | Descripción |
|-------|------|-------------|
| Feed principal | `/Home/Index` | Columna de libros en progreso, actividad de amigos y grid de recomendaciones |
| Mis Libros | `/Home/MisLibros` | Tabla de libros organizados por librero (Leyendo, Leidos, Por leer, Favoritos) con filtro por librero y ordenamiento |
| Recomendaciones | `/Home/Recomendaciones` | Grid de tarjetas con filtros por género (Fantasy, Sci-Fi, Literaria, Histórica, Misterio) |

> Los datos son estáticos en esta etapa. La integración con base de datos se realizará en unidades posteriores.

---

## Estructura del proyecto

```
ProyectoAplicacionWeb/
├── Controllers/
│   └── HomeController.cs
├── Views/
│   ├── Home/
│   │   ├── Index.cshtml
│   │   ├── MisLibros.cshtml
|   |   ├── Comunidad.cshtml
|   |   ├── Tendencias.cshtml
│   │   └── Recomendaciones.cshtml
|   |   
│   └── Shared/
│       ├── _Layout.cshtml
│       ├── _ViewImports.cshtml
│       └── _ViewStart.cshtml
└── wwwroot/
    └── css/
        ├── site.css
        ├── estiloIndex.css
        ├── estiloMisLibros.css
        └── estiloRecomendaciones.css
```

---

## Decisiones de diseño

**Estética Frutiger Aero**  
Se eligió el estilo visual Frutiger Aero (popular en interfaces de los 2000s) como identidad visual del proyecto. Sus características principales son los efectos de glassmorfismo, gradientes azules y aqua, botones con brillo interno y animaciones suaves.

**Paleta de colores propia**  
Se definieron 4 paletas personalizadas como variables CSS en `site.css`, permitiendo consistencia visual en todas las vistas sin depender de los colores por defecto de Bootstrap.

**Separación de estilos por vista**  
Cada vista tiene su propio archivo CSS.

**JavaScript solo para UI**  
Los scripts incluidos controlan únicamente la interfaz (filtros, tabs, ordenamiento visual) sin lógica de negocio, siguiendo la separación de responsabilidades del patrón MVC.

---

## Cómo ejecutar el proyecto

1. Clonar el repositorio:
```bash
git clone https://github.com/makoo0837/LitSurf_ProyectoAW.git
```

2. Abrir la solución en Visual Studio 2022 o Visual Studio 2026

3. Verificar que el proyecto apunta a **.NET 8**

4. Ejecutar con `Ctrl + F5` o desde el botón de Play

5. Navegar a `https://localhost:[puerto]`

---

## Estado actual

- [x] Layout principal con navbar y fondo animado
- [x] Vista Index — feed con libros en progreso y recomendaciones
- [x] Vista Mis Libros — tabla con libreros y filtros
- [x] Vista Recomendaciones
- [x] Vista Tendencias - con posibilidad de mejora
- [x] Vista Comunidad
- [ ] Vista de Perfil
- [ ] Vista de Notificaciones
- [x] Integración con base de datos
- [ ] Vistas de controladores
- [ ] Autenticación de usuarios
- [ ] CRUD de libros y libreros
- [ ] Sistema de reseñas y calificaciones
