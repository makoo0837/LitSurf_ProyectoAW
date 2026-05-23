using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Filters;
using ProyectoAplicacionWeb.Models.LitSurf;

namespace ProyectoAplicacionWeb.Controllers
{
    [RequireLogin]
    public class ProfileController : Controller
    {
        private readonly LitSurfContext _context;

        public ProfileController(LitSurfContext context) => _context = context;

        // GET /Profile
        public async Task<IActionResult> Index()
        {
            if (!int.TryParse(HttpContext.Session.GetString("UserId"), out int uid))
                return RedirectToAction("Login", "Account");

            var user = await _context.Users.FindAsync(uid);
            if (user == null) return NotFound();

            var userBooks    = await _context.UserBooks.Where(u => u.UserId == uid).ToListAsync();
            var reviewCount  = await _context.Reviews.CountAsync(r => r.UserId == uid);
            var shelfCount   = await _context.Shelves.CountAsync(s => s.UserId == uid);

            ViewBag.User       = user;
            ViewBag.TotalBooks = userBooks.Count;
            ViewBag.Leyendo    = userBooks.Count(u => u.Status == "Leyendo");
            ViewBag.Leidos     = userBooks.Count(u => u.Status == "Leido");
            ViewBag.PorLeer    = userBooks.Count(u => u.Status == "PorLeer");
            ViewBag.Reviews    = reviewCount;
            ViewBag.Shelves    = shelfCount;

            return View();
        }

        // POST /Profile/UpdateProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(
            string name, string lastname, string email,
            string username, DateOnly? birthdate)
        {
            if (!int.TryParse(HttpContext.Session.GetString("UserId"), out int uid))
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(lastname)
                || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(username))
            {
                TempData["Error"] = "Nombre, apellido, correo y usuario son obligatorios.";
                return RedirectToAction("Index");
            }

            var user = await _context.Users.FindAsync(uid);
            if (user == null) return NotFound();

            email    = email.Trim();
            username = username.Trim();

            if (!string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase))
            {
                bool emailTaken = await _context.Users
                    .AnyAsync(u => u.UserId != uid && u.Email == email);
                if (emailTaken)
                {
                    TempData["Error"] = "Ese correo ya está en uso por otro usuario.";
                    return RedirectToAction("Index");
                }
            }

            if (!string.Equals(user.Username, username, StringComparison.OrdinalIgnoreCase))
            {
                bool usernameTaken = await _context.Users
                    .AnyAsync(u => u.UserId != uid && u.Username == username);
                if (usernameTaken)
                {
                    TempData["Error"] = "Ese nombre de usuario ya está en uso.";
                    return RedirectToAction("Index");
                }
            }

            user.Name      = name.Trim();
            user.Lastname  = lastname.Trim();
            user.Email     = email;
            user.Username  = username;
            user.Birthdate = birthdate;

            await _context.SaveChangesAsync();

            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("Name",     user.Name);

            TempData["Success"] = "Perfil actualizado correctamente.";
            return RedirectToAction("Index");
        }

        // POST /Profile/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(
            string currentPassword, string newPassword, string confirmPassword)
        {
            if (!int.TryParse(HttpContext.Session.GetString("UserId"), out int uid))
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
            {
                TempData["Error"] = "La nueva contraseña debe tener al menos 6 caracteres.";
                return RedirectToAction("Index");
            }

            if (newPassword != confirmPassword)
            {
                TempData["Error"] = "La nueva contraseña y su confirmación no coinciden.";
                return RedirectToAction("Index");
            }

            var user = await _context.Users.FindAsync(uid);
            if (user == null) return NotFound();

            if (!BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
            {
                TempData["Error"] = "La contraseña actual es incorrecta.";
                return RedirectToAction("Index");
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Contraseña actualizada.";
            return RedirectToAction("Index");
        }
    }
}
