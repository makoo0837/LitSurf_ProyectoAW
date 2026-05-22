using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;
using ProyectoAplicacionWeb.Services.Interfaces;

namespace ProyectoAplicacionWeb.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;

        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: /Account/Login
        public IActionResult Login(string? returnUrl = null)
        {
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

            var user = await _userService.LoginAsync(username, password);
            if (user == null)
            {
                ModelState.AddModelError("", "Usuario o contraseña incorrectos.");
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            HttpContext.Session.SetString("UserId", user.UserId.ToString());
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("UserType", user.UserType);
            HttpContext.Session.SetString("Name", user.Name);

            TempData["Success"] = $"Bienvenido, {user.Name}!";

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectByRole(user.UserType);
        }
        // GET: /Account/Register
        public IActionResult Register()
        {
            // Si ya está logueado, redirigir
            if (HttpContext.Session.GetString("UserId") != null)
                return RedirectByRole(HttpContext.Session.GetString("UserType"));

            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(UserRegisterDTO dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            // Verificar si el email ya existe
            var emailExiste = await _userService.EmailExistsAsync(dto.Email);
            if (emailExiste)
            {
                ModelState.AddModelError(nameof(dto.Email),
                    "Este correo ya está registrado.");
                return View(dto);
            }

            // Verificar si el username ya existe
            var usernameExiste = await _userService.UsernameExistsAsync(dto.Username);
            if (usernameExiste)
            {
                ModelState.AddModelError(nameof(dto.Username),
                    "Este nombre de usuario ya está en uso.");
                return View(dto);
            }

            // Crear el usuario
            var createDto = new UserCreateDto
            {
                Username = dto.Username,
                Name = dto.Name,
                Lastname = dto.Lastname,
                Email = dto.Email,
                Birthdate = dto.Birthdate,
                UserType = "user",   // siempre usuario regular
                Password = dto.Password,
                ConfirmPassword = dto.ConfirmPassword
            };

            var (success, error) = await _userService.CreateUserAsync(createDto);

            if (!success)
            {
                ModelState.AddModelError("", error ?? "Error al crear la cuenta.");
                return View(dto);
            }

            // Auto-login después del registro
            var user = await _userService.LoginAsync(dto.Username, dto.Password);
            if (user != null)
            {
                HttpContext.Session.SetString("UserId", user.UserId.ToString());
                HttpContext.Session.SetString("Username", user.Username);
                HttpContext.Session.SetString("UserType", user.UserType);
                HttpContext.Session.SetString("Name", user.Name);
            }

            TempData["Success"] = $"¡Bienvenido a LitSurf, {dto.Name}!";
            return RedirectToAction("Index", "Home");
        }

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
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
