using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Models.LitSurf;

namespace ProyectoAplicacionWeb.Controllers
{
    public class AccountController : Controller
    {
        private readonly LitSurfContext _context;

        public AccountController(LitSurfContext context)
        {
            _context = context;
        }

        // GET: /Account/Login
        public IActionResult Login(string? returnUrl = null)
        {
            // Si ya tiene sesión activa, no mostrar login
            if (HttpContext.Session.GetString("UserId") != null)
                return RedirectByRole(HttpContext.Session.GetString("UserType"));

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password, string? returnUrl = null)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "Usuario y contraseña son obligatorios.");
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                ModelState.AddModelError("", "Usuario o contraseña incorrectos.");
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            // Guardar sesión
            HttpContext.Session.SetString("UserId", user.UserId.ToString());
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("UserType", user.UserType);
            HttpContext.Session.SetString("Name", user.Name);

            TempData["Success"] = $"Bienvenido, {user.Name}!";

            // Si venía de una página protegida, regresar ahí
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            // Si entró directo al login, redirigir según rol
            return RedirectByRole(user.UserType);
        }

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home"); // regresa al inicio público
        }

        public IActionResult AccessDenied() => View();

        private IActionResult RedirectByRole(string? userType)
        {
            if (string.Equals(userType, "Admin", StringComparison.OrdinalIgnoreCase))
                return RedirectToAction("Dashboard", "Admin");

            return RedirectToAction("Index", "Home");
        }
    }
}
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using ProyectoAplicacionWeb.Models.LitSurf;

//namespace ProyectoAplicacionWeb.Controllers
//{
//    public class AccountController : Controller
//    {
//        private readonly LitSurfContext _context;

//        public AccountController(LitSurfContext context)
//        {
//            _context = context;
//        }

//        // GET: /Account/Login
//        public IActionResult Login(string? returnUrl = null)
//        {
//            // Si ya hay sesión activa, redirigir según rol
//            if (HttpContext.Session.GetString("UserId") != null)
//            {
//                return RedirectByRole(HttpContext.Session.GetString("UserType"));
//            }

//            ViewBag.ReturnUrl = returnUrl;
//            return View();
//        }

//        // POST: /Account/Login
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Login(string username, string password, string? returnUrl = null)
//        {
//            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
//            {
//                ModelState.AddModelError("", "Usuario y contraseña son obligatorios.");
//                ViewBag.ReturnUrl = returnUrl;
//                return View();
//            }

//            var user = await _context.Users
//                .FirstOrDefaultAsync(u => u.Username == username);

//            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
//            {
//                ModelState.AddModelError("", "Usuario o contraseña incorrectos.");
//                ViewBag.ReturnUrl = returnUrl;
//                return View();
//            }

//            // Guardar datos en sesión
//            HttpContext.Session.SetString("UserId", user.UserId.ToString());
//            HttpContext.Session.SetString("Username", user.Username);
//            HttpContext.Session.SetString("UserType", user.UserType);
//            HttpContext.Session.SetString("Name", user.Name);

//            TempData["Success"] = $"Bienvenido, {user.Name}!";

//            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
//                return Redirect(returnUrl);

//            return RedirectByRole(user.UserType);
//        }

//        // POST: /Account/Logout
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public IActionResult Logout()
//        {
//            HttpContext.Session.Clear();
//            return RedirectToAction("Login");
//        }

//        public IActionResult AccessDenied()
//        {
//            return View();
//        }

//        // ─── helpers ────────────────────────────────────────────────────────
//        private IActionResult RedirectByRole(string? userType)
//        {
//            if (userType?.Equals("Admin", StringComparison.OrdinalIgnoreCase) == true)
//                return RedirectToAction("Dashboard", "Admin");

//            return RedirectToAction("Index", "Home");
//        }
//    }
//}