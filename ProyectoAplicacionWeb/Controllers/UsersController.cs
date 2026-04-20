using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;
using ProyectoAplicacionWeb.Filters;

namespace ProyectoAplicacionWeb.Controllers
{
    [RequireAdmin]
    public class UsersController : Controller
    {
        private readonly LitSurfContext _context;

        public UsersController(LitSurfContext context)
        {
            _context = context;
        }

        // GET: Users
        public async Task<IActionResult> Index()
        {
            var users = await _context.Users
                .Select(u => new UserDisplayDto
                {
                    UserId = u.UserId,
                    Username = u.Username,
                    Name = u.Name,
                    Lastname = u.Lastname,
                    Email = u.Email,
                    UserType = u.UserType,
                    CreatedAt = u.CreatedAt
                })
                .ToListAsync();

            return View(users);
        }
        // GET: Users/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(m => m.UserId == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // GET: Users/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Users/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create([Bind("UserId,Username,Name,Lastname,Birthdate,Email,UserType,PasswordHash")]User user)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);
        //        user.CreatedAt = DateTime.Now;

        //        _context.Add(user);
        //        await _context.SaveChangesAsync();
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View(user);
        //}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
            {
                ModelState.AddModelError(nameof(dto.Email), "Este correo electrónico ya está registrado");
                return View(dto);
            }

            if (await _context.Users.AnyAsync(u => u.Username == dto.Username))
            {
                ModelState.AddModelError(nameof(dto.Username), "Este nombre de usuario ya está en uso");
                return View(dto);
            }

            var user = new User
            {
                Username = dto.Username,
                Name = dto.Name,
                Lastname = dto.Lastname,
                Birthdate = dto.Birthdate,
                Email = dto.Email,
                UserType = dto.UserType,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                CreatedAt = DateTime.Now
            };

            _context.Add(user);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Usuario creado exitosamente";
            return RedirectToAction(nameof(Index));
        }
        // GET: Users/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            System.Diagnostics.Debug.WriteLine($"🔍🔍🔍 [GET Edit] INICIO - id={id}");

            if (id == null)
            {
                System.Diagnostics.Debug.WriteLine("❌ [GET Edit] id es null");
                return NotFound();
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                System.Diagnostics.Debug.WriteLine($"❌ [GET Edit] Usuario {id} NO existe");
                return NotFound();
            }

            System.Diagnostics.Debug.WriteLine($"✅ [GET Edit] Usuario encontrado: {user.Username}");

            var dto = new UserEditDTO
            {
                UserId = user.UserId,
                Username = user.Username,
                Name = user.Name,
                Lastname = user.Lastname,
                Birthdate = user.Birthdate,
                Email = user.Email,
                UserType = user.UserType  // 👈 No olvidar este campo
            };

            return View(dto);
        }
        //[HttpGet]
        //public async Task<IActionResult> Edit(int? id)
        //{
        //    if (id == null) return NotFound();

        //    var user = await _context.Users.FindAsync(id);
        //    if (user == null) return NotFound();

        //    var dto = new UserEditDTO
        //    {
        //        UserId = user.UserId,
        //        Username = user.Username,
        //        Name = user.Name,
        //        Lastname = user.Lastname,
        //        Birthdate = user.Birthdate,
        //        Email = user.Email,
        //        UserType = user.UserType
        //    };

        //    return View(dto);
        //}

        // POST: Users/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, [Bind("UserId,Username,Name,Lastname,Birthdate,Email,UserType,CreatedAt,PasswordHash")] User user)
        //{
        //    if (id != user.UserId)
        //    {
        //        return NotFound();
        //    }

        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            if (!string.IsNullOrEmpty(user.PasswordHash))
        //                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);

        //            _context.Update(user);
        //            await _context.SaveChangesAsync();
        //        }
        //        catch (DbUpdateConcurrencyException)
        //        {
        //            if (!UserExists(user.UserId))
        //                return NotFound();
        //            else
        //                throw;
        //        }
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View(user);
        //}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UserEditDTO dto)
        {
            if (id != dto.UserId) return NotFound();

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            user.Username = dto.Username;
            user.Name = dto.Name;
            user.Lastname = dto.Lastname;
            user.Birthdate = dto.Birthdate;
            user.Email = dto.Email;
            user.UserType = dto.UserType;

            if (!string.IsNullOrEmpty(dto.NewPassword))
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            }

            try
            {
                _context.Update(user);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExists(user.UserId)) return NotFound();
                throw;
            }

            TempData["Success"] = "Usuario actualizado exitosamente";
            return RedirectToAction(nameof(Index));
        }

        // GET: Users/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(m => m.UserId == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // POST: Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.UserId == id);
        }
    }
}
